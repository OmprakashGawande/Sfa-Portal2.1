using ClosedXML.Excel;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Services;
using System.Web.UI;

public partial class mis_Dashboard_Home : System.Web.UI.Page
{
    protected string CurrentEmpName = "";
    protected string CurrentUserName = "";
    protected string CurrentDesignation = "";
    protected string CurrentOffice = "";
    protected string CurrentRoleLevel = "EMPLOYEE";
    protected bool CurrentIsAdmin = false;
    protected bool CurrentIsPureAdmin = false;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Emp_ID"] == null)
        {
            Response.Redirect("~/mis/Login.aspx");
            return;
        }

        CurrentEmpName = Convert.ToString(Session["Emp_Name"] ?? "User");
        CurrentUserName = Convert.ToString(Session["UserName"] ?? "");
        CurrentDesignation = Convert.ToString(Session["Designation_Name"] ?? "");
        CurrentOffice = Convert.ToString(Session["Office_Name"] ?? "");
        CurrentRoleLevel = GetRoleLevel();
        CurrentIsAdmin = (CurrentRoleLevel == "ADMIN" || CurrentRoleLevel == "MANAGER");
        CurrentIsPureAdmin = (CurrentRoleLevel == "ADMIN");

        if (Convert.ToString(Session["Office_ID"]) == "2" && Convert.ToString(Session["Role_ID"]) != "2")
        {
            bool hasAdminReport = false;
            System.Data.DataTable dtForms = Session["AccessForm"] as System.Data.DataTable;
            if (dtForms != null)
            {
                foreach (DataRow fr in dtForms.Rows)
                {
                    if (Convert.ToString(fr["Form_Path"]).IndexOf("FactoryTaskReport.aspx", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        hasAdminReport = true;
                        break;
                    }
                }
            }
            if (!hasAdminReport)
            {
                Response.Redirect("~/mis/DailyTask/FactoryTaskEntry.aspx");
                return;
            }
        }
    }

    private static string GetRoleLevel()
    {
        if (HttpContext.Current == null || HttpContext.Current.Session == null)
            return "EMPLOYEE";

        if (HttpContext.Current.Items["DashRoleLevel"] is string)
            return (string)HttpContext.Current.Items["DashRoleLevel"];

        string roleLevel = "EMPLOYEE";
        int empId = GetCurrentEmpId();

        try
        {
            if (empId > 0)
            {
                APIProcedure objdb = new APIProcedure();
                DataSet dsRole = objdb.ByProcedure(
                    "Usp_GetDashboardAnalytics",
                    new string[] { "Flag", "Emp_ID" },
                    new string[] { "6", empId.ToString() },
                    "dataset"
                );
                if (dsRole != null && dsRole.Tables.Count > 0 && dsRole.Tables[0].Rows.Count > 0)
                {
                    if (dsRole.Tables[0].Columns.Contains("RoleLevel"))
                    {
                        roleLevel = Convert.ToString(dsRole.Tables[0].Rows[0]["RoleLevel"] ?? "EMPLOYEE");
                        HttpContext.Current.Items["DashRoleLevel"] = roleLevel;
                        return roleLevel;
                    }
                    else if (dsRole.Tables[0].Columns.Contains("IsAdminOrManager"))
                    {
                        int flagVal = Convert.ToInt32(dsRole.Tables[0].Rows[0]["IsAdminOrManager"]);
                        if (flagVal == 1)
                        {
                            string u = Convert.ToString(HttpContext.Current.Session["UserName"] ?? "").Trim();
                            string r = Convert.ToString(HttpContext.Current.Session["Role_ID"] ?? "").Trim();
                            string d = Convert.ToString(HttpContext.Current.Session["Designation_ID"] ?? "").Trim();
                            roleLevel = (u.Equals("E0001", StringComparison.OrdinalIgnoreCase) || r == "2" || d == "1") ? "ADMIN" : "MANAGER";
                            HttpContext.Current.Items["DashRoleLevel"] = roleLevel;
                            return roleLevel;
                        }
                    }
                }
            }
        }
        catch
        {
            // Fallback to session values if Flag 6 is not yet updated in DB
        }

        string userName = Convert.ToString(HttpContext.Current.Session["UserName"] ?? "").Trim();
        string roleId = Convert.ToString(HttpContext.Current.Session["Role_ID"] ?? "").Trim();
        string designationId = Convert.ToString(HttpContext.Current.Session["Designation_ID"] ?? "").Trim();
        string designationName = Convert.ToString(HttpContext.Current.Session["Designation_Name"] ?? "").Trim();

        if (userName.Equals("E0001", StringComparison.OrdinalIgnoreCase)
            || roleId == "2"
            || designationId == "1"
            || designationName.Equals("Admin", StringComparison.OrdinalIgnoreCase))
        {
            roleLevel = "ADMIN";
        }
        else
        {
            var managerRoles = new HashSet<string> { "60", "61", "71", "81", "82", "86" };
            if (managerRoles.Contains(roleId))
                roleLevel = "MANAGER";
        }

        HttpContext.Current.Items["DashRoleLevel"] = roleLevel;
        return roleLevel;
    }

    private static bool IsAdminSession()
    {
        string level = GetRoleLevel();
        return level == "ADMIN" || level == "MANAGER";
    }

    private static int GetCurrentEmpId()
    {
        int empId = 0;
        if (HttpContext.Current != null && HttpContext.Current.Session != null)
        {
            int.TryParse(Convert.ToString(HttpContext.Current.Session["Emp_ID"] ?? "0"), out empId);
        }
        return empId;
    }

    private static List<Dictionary<string, object>> ToRows(DataTable dt, int maxRows = 0, int maxTextLen = 700)
    {
        var list = new List<Dictionary<string, object>>();
        if (dt == null) return list;

        int count = 0;
        foreach (DataRow row in dt.Rows)
        {
            if (maxRows > 0 && count >= maxRows) break;
            var dict = new Dictionary<string, object>();
            foreach (DataColumn col in dt.Columns)
            {
                object val = row[col] == DBNull.Value ? null : row[col];
                if (maxRows > 0 && val is string && ((string)val).Length > maxTextLen)
                {
                    val = ((string)val).Substring(0, maxTextLen) + "...";
                }
                dict[col.ColumnName] = val;
            }
            list.Add(dict);
            count++;
        }
        return list;
    }

    [WebMethod(EnableSession = true)]
    public static string GetDashboardData(string fromDate, string toDate, int projectId, int filterEmpId, bool includeFilters)
    {
        try
        {
            if (HttpContext.Current.Session["Emp_ID"] == null)
            {
                return JsonConvert.SerializeObject(new { ok = false, error = "SESSION_EXPIRED", message = "Session expired. Please login again." });
            }

            int empId = GetCurrentEmpId();
            string roleLevel = GetRoleLevel();
            bool isAdmin = (roleLevel == "ADMIN" || roleLevel == "MANAGER");
            bool isPureAdmin = (roleLevel == "ADMIN");
            string isAdminBit = isAdmin ? "1" : "0";
            int effectiveFilterEmp = isAdmin ? filterEmpId : empId;

            APIProcedure objdb = new APIProcedure();

            DataSet dsKpi = objdb.ByProcedure(
                "Usp_GetDashboardAnalytics",
                new string[] { "Flag", "Emp_ID", "IsAdmin", "FromDate", "ToDate", "ProjectId", "FilterEmpId" },
                new string[] { "1", empId.ToString(), isAdminBit, fromDate ?? "", toDate ?? "", projectId.ToString(), effectiveFilterEmp.ToString() },
                "dataset"
            );

            DataSet dsCharts = objdb.ByProcedure(
                "Usp_GetDashboardAnalytics",
                new string[] { "Flag", "Emp_ID", "IsAdmin", "FromDate", "ToDate", "ProjectId", "FilterEmpId" },
                new string[] { "2", empId.ToString(), isAdminBit, fromDate ?? "", toDate ?? "", projectId.ToString(), effectiveFilterEmp.ToString() },
                "dataset"
            );

            DataSet dsTables = objdb.ByProcedure(
                "Usp_GetDashboardAnalytics",
                new string[] { "Flag", "Emp_ID", "IsAdmin", "FromDate", "ToDate", "ProjectId", "FilterEmpId" },
                new string[] { "3", empId.ToString(), isAdminBit, fromDate ?? "", toDate ?? "", projectId.ToString(), effectiveFilterEmp.ToString() },
                "dataset"
            );

            DataTable dtProjectsFilter = null;
            DataTable dtEmployeesFilter = null;
            if (includeFilters)
            {
                DataSet dsFilters = objdb.ByProcedure(
                    "Usp_GetDashboardAnalytics",
                    new string[] { "Flag", "Emp_ID", "IsAdmin" },
                    new string[] { "5", empId.ToString(), isAdminBit },
                    "dataset"
                );
                if (dsFilters != null && dsFilters.Tables.Count > 0)
                    dtProjectsFilter = dsFilters.Tables[0];
                if (dsFilters != null && dsFilters.Tables.Count > 1)
                    dtEmployeesFilter = dsFilters.Tables[1];
            }

            var payload = new
            {
                ok = true,
                isAdmin = isAdmin,
                isPureAdmin = isPureAdmin,
                roleLevel = roleLevel,
                kpi = (dsKpi != null && dsKpi.Tables.Count > 0) ? ToRows(dsKpi.Tables[0]) : new List<Dictionary<string, object>>(),
                trend = (dsCharts != null && dsCharts.Tables.Count > 0) ? ToRows(dsCharts.Tables[0]) : new List<Dictionary<string, object>>(),
                priority = (dsCharts != null && dsCharts.Tables.Count > 1) ? ToRows(dsCharts.Tables[1]) : new List<Dictionary<string, object>>(),
                pipeline = (dsCharts != null && dsCharts.Tables.Count > 2) ? ToRows(dsCharts.Tables[2]) : new List<Dictionary<string, object>>(),
                department = (dsCharts != null && dsCharts.Tables.Count > 3) ? ToRows(dsCharts.Tables[3]) : new List<Dictionary<string, object>>(),
                topProjects = (dsTables != null && dsTables.Tables.Count > 0) ? ToRows(dsTables.Tables[0]) : new List<Dictionary<string, object>>(),
                mainTable = (dsTables != null && dsTables.Tables.Count > 1) ? ToRows(dsTables.Tables[1]) : new List<Dictionary<string, object>>(),
                projectsFilter = ToRows(dtProjectsFilter),
                employeesFilter = ToRows(dtEmployeesFilter)
            };

            return JsonConvert.SerializeObject(payload);
        }
        catch (Exception ex)
        {
            string msg = ex.Message ?? "Error loading dashboard data.";
            bool procMissing = msg.IndexOf("Could not find stored procedure", StringComparison.OrdinalIgnoreCase) >= 0;
            return JsonConvert.SerializeObject(new
            {
                ok = false,
                error = procMissing ? "PROC_MISSING" : "SERVER_ERROR",
                message = msg
            });
        }
    }

    [WebMethod(EnableSession = true)]
    public static string GetDrillDownData(string fromDate, string toDate, int projectId, int filterEmpId, string drillType, string drillKey)
    {
        try
        {
            if (HttpContext.Current.Session["Emp_ID"] == null)
            {
                return JsonConvert.SerializeObject(new { ok = false, error = "SESSION_EXPIRED", message = "Session expired." });
            }

            int empId = GetCurrentEmpId();
            string roleLevel = GetRoleLevel();
            bool isAdmin = (roleLevel == "ADMIN" || roleLevel == "MANAGER");
            bool isPureAdmin = (roleLevel == "ADMIN");
            string isAdminBit = isAdmin ? "1" : "0";
            int effectiveFilterEmp = isAdmin ? filterEmpId : empId;

            if (!isPureAdmin && string.Equals(drillType, "EMPLOYEES", StringComparison.OrdinalIgnoreCase))
            {
                return JsonConvert.SerializeObject(new { ok = false, error = "FORBIDDEN", message = "Access denied." });
            }

            APIProcedure objdb = new APIProcedure();
            DataSet ds = objdb.ByProcedure(
                "Usp_GetDashboardAnalytics",
                new string[] { "Flag", "Emp_ID", "IsAdmin", "FromDate", "ToDate", "ProjectId", "FilterEmpId", "DrillType", "DrillKey" },
                new string[] { "4", empId.ToString(), isAdminBit, fromDate ?? "", toDate ?? "", projectId.ToString(), effectiveFilterEmp.ToString(), drillType ?? "", drillKey ?? "" },
                "dataset"
            );

            DataTable dt = (ds != null && ds.Tables.Count > 0) ? ds.Tables[0] : new DataTable();
            return JsonConvert.SerializeObject(new { ok = true, isAdmin = isAdmin, totalCount = dt.Rows.Count, rows = ToRows(dt) });
        }
        catch (Exception ex)
        {
            return JsonConvert.SerializeObject(new { ok = false, error = "SERVER_ERROR", message = ex.Message });
        }
    }

    protected void btnServerExportExcel_Click(object sender, EventArgs e)
    {
        if (Session["Emp_ID"] == null)
        {
            Response.Redirect("~/mis/Login.aspx");
            return;
        }

        int empId = GetCurrentEmpId();
        string roleLevel = GetRoleLevel();
        bool isAdmin = (roleLevel == "ADMIN" || roleLevel == "MANAGER");
        bool isPureAdmin = (roleLevel == "ADMIN");
        string isAdminBit = isAdmin ? "1" : "0";

        string fromDate = Convert.ToString(hfExpFromDate.Value ?? "").Trim();
        string toDate = Convert.ToString(hfExpToDate.Value ?? "").Trim();
        int projectId = 0;
        int.TryParse(Convert.ToString(hfExpProjectId.Value ?? "0"), out projectId);
        int filterEmpId = 0;
        if (isAdmin)
            int.TryParse(Convert.ToString(hfExpEmpId.Value ?? "0"), out filterEmpId);
        else
            filterEmpId = empId;

        APIProcedure objdb = new APIProcedure();

        DataSet dsKpi = objdb.ByProcedure(
            "Usp_GetDashboardAnalytics",
            new string[] { "Flag", "Emp_ID", "IsAdmin", "FromDate", "ToDate", "ProjectId", "FilterEmpId" },
            new string[] { "1", empId.ToString(), isAdminBit, fromDate, toDate, projectId.ToString(), filterEmpId.ToString() },
            "dataset"
        );
        DataSet dsCharts = objdb.ByProcedure(
            "Usp_GetDashboardAnalytics",
            new string[] { "Flag", "Emp_ID", "IsAdmin", "FromDate", "ToDate", "ProjectId", "FilterEmpId" },
            new string[] { "2", empId.ToString(), isAdminBit, fromDate, toDate, projectId.ToString(), filterEmpId.ToString() },
            "dataset"
        );
        DataSet dsTables = objdb.ByProcedure(
            "Usp_GetDashboardAnalytics",
            new string[] { "Flag", "Emp_ID", "IsAdmin", "FromDate", "ToDate", "ProjectId", "FilterEmpId" },
            new string[] { "3", empId.ToString(), isAdminBit, fromDate, toDate, projectId.ToString(), filterEmpId.ToString() },
            "dataset"
        );
        DataSet dsAllTasks = objdb.ByProcedure(
            "Usp_GetDashboardAnalytics",
            new string[] { "Flag", "Emp_ID", "IsAdmin", "FromDate", "ToDate", "ProjectId", "FilterEmpId", "DrillType", "DrillKey" },
            new string[] { "4", empId.ToString(), isAdminBit, fromDate, toDate, projectId.ToString(), filterEmpId.ToString(), "STATUS", "ALL" },
            "dataset"
        );

        using (var wb = new XLWorkbook())
        {
            // 1. KPI Summary Sheet
            DataTable dtSummary = BuildSummaryTable(dsKpi, dsCharts, isAdmin, isPureAdmin, fromDate, toDate);
            AddStyledSheet(wb, isAdmin ? "KPI Summary" : "My KPI Summary", dtSummary, null);

            if (isAdmin)
            {
                if (dsTables != null && dsTables.Tables.Count > 1)
                    AddStyledSheet(wb, "Employee Summary", dsTables.Tables[1], new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "Emp_ID" });
                if (dsTables != null && dsTables.Tables.Count > 0)
                    AddStyledSheet(wb, "Project Breakdown", dsTables.Tables[0], new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "ProjectId" });
                if (dsCharts != null && dsCharts.Tables.Count > 3)
                    AddStyledSheet(wb, "Department Performance", dsCharts.Tables[3], new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "Department_ID" });
                if (dsCharts != null && dsCharts.Tables.Count > 0)
                    AddStyledSheet(wb, "Daily Trend", dsCharts.Tables[0], new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DateKey" });
                if (dsAllTasks != null && dsAllTasks.Tables.Count > 0)
                    AddStyledSheet(wb, "All Task Details", dsAllTasks.Tables[0], new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "AllocationId" });

                DataSet dsDefaulters = objdb.ByProcedure(
                    "Usp_GetDashboardAnalytics",
                    new string[] { "Flag", "Emp_ID", "IsAdmin", "FromDate", "ToDate", "ProjectId", "FilterEmpId", "DrillType", "DrillKey" },
                    new string[] { "4", empId.ToString(), isAdminBit, fromDate, toDate, projectId.ToString(), filterEmpId.ToString(), "DEFAULTERS", "TODAY" },
                    "dataset"
                );
                if (dsDefaulters != null && dsDefaulters.Tables.Count > 0)
                    AddStyledSheet(wb, "Not Filled Today", dsDefaulters.Tables[0], new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "Emp_ID" });

                DataSet dsNotAlloc = objdb.ByProcedure(
                    "Usp_GetDashboardAnalytics",
                    new string[] { "Flag", "Emp_ID", "IsAdmin", "FromDate", "ToDate", "ProjectId", "FilterEmpId", "DrillType", "DrillKey" },
                    new string[] { "4", empId.ToString(), isAdminBit, fromDate, toDate, projectId.ToString(), filterEmpId.ToString(), "NOT_ALLOCATED", "TODAY" },
                    "dataset"
                );
                if (dsNotAlloc != null && dsNotAlloc.Tables.Count > 0)
                    AddStyledSheet(wb, "Not Allocated Today", dsNotAlloc.Tables[0], new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "Emp_ID" });
            }
            else
            {
                if (dsTables != null && dsTables.Tables.Count > 0)
                    AddStyledSheet(wb, "My Projects", dsTables.Tables[0], new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "ProjectId" });
                if (dsCharts != null && dsCharts.Tables.Count > 0)
                    AddStyledSheet(wb, "My Daily Trend", dsCharts.Tables[0], new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DateKey" });
                if (dsTables != null && dsTables.Tables.Count > 1)
                    AddStyledSheet(wb, "My Task Details", dsTables.Tables[1], new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "AllocationId", "TastStatusId" });

                DataSet dsNotAlloc = objdb.ByProcedure(
                    "Usp_GetDashboardAnalytics",
                    new string[] { "Flag", "Emp_ID", "IsAdmin", "FromDate", "ToDate", "ProjectId", "FilterEmpId", "DrillType", "DrillKey" },
                    new string[] { "4", empId.ToString(), isAdminBit, fromDate, toDate, projectId.ToString(), filterEmpId.ToString(), "NOT_ALLOCATED", "RANGE" },
                    "dataset"
                );
                if (dsNotAlloc != null && dsNotAlloc.Tables.Count > 0)
                    AddStyledSheet(wb, "Not Allocated Days", dsNotAlloc.Tables[0], null);
            }

            DataSet dsLeaves = objdb.ByProcedure(
                "Usp_GetDashboardAnalytics",
                new string[] { "Flag", "Emp_ID", "IsAdmin", "FromDate", "ToDate", "ProjectId", "FilterEmpId", "DrillType", "DrillKey" },
                new string[] { "4", empId.ToString(), isAdminBit, fromDate, toDate, projectId.ToString(), filterEmpId.ToString(), "LEAVES", "YEAR" },
                "dataset"
            );
            if (dsLeaves != null && dsLeaves.Tables.Count > 0)
                AddStyledSheet(wb, "Leaves (In Range)", dsLeaves.Tables[0], null);

            string fileName = "SFA_Dashboard_" + (isAdmin ? "Admin_" : (Convert.ToString(Session["UserName"] ?? "User") + "_")) + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".xlsx";
            Response.Clear();
            Response.Buffer = true;
            Response.Charset = "";
            Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            Response.AddHeader("content-disposition", "attachment;filename=" + fileName);
            using (var ms = new MemoryStream())
            {
                wb.SaveAs(ms);
                ms.WriteTo(Response.OutputStream);
                Response.Flush();
                Response.End();
            }
        }
    }

    private DataTable BuildSummaryTable(DataSet dsKpi, DataSet dsCharts, bool isAdmin, bool isPureAdmin, string fromDate, string toDate)
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("Metric", typeof(string));
        dt.Columns.Add("Value", typeof(string));

        dt.Rows.Add("Generated By", Convert.ToString(Session["Emp_Name"] ?? "") + " (" + Convert.ToString(Session["UserName"] ?? "") + ")");
        dt.Rows.Add("Role View", isPureAdmin ? "Admin (All Employees)" : (isAdmin ? "Manager (Team View)" : "Employee Self View"));
        dt.Rows.Add("Date Range", (string.IsNullOrEmpty(fromDate) ? "-" : fromDate) + " to " + (string.IsNullOrEmpty(toDate) ? "-" : toDate));
        dt.Rows.Add("Exported On", DateTime.Now.ToString("dd MMM yyyy hh:mm tt"));

        if (dsKpi != null && dsKpi.Tables.Count > 0 && dsKpi.Tables[0].Rows.Count > 0)
        {
            DataRow k = dsKpi.Tables[0].Rows[0];
            if (isPureAdmin)
            {
                dt.Rows.Add("Active Employees", Convert.ToString(k["TotalEmployees"]));
            }
            if (isAdmin)
            {
                dt.Rows.Add("Active Projects (Total)", Convert.ToString(k["TotalActiveProjects"]));
            }
            dt.Rows.Add("Total Allocated Tasks", Convert.ToString(k["TotalAllocated"]));
            dt.Rows.Add("Completed Tasks", Convert.ToString(k["CompletedCount"]));
            dt.Rows.Add("Partially Complete (Active)", Convert.ToString(k["PartialCount"]));
            dt.Rows.Add("Partial -> Done (History)", Convert.ToString(k["PartialToCompleteCount"]));
            dt.Rows.Add("Pending Tasks", Convert.ToString(k["PendingCount"]));
            dt.Rows.Add("Not Filled Tasks (In Range)", Convert.ToString(k["NotFilledCount"]));
            dt.Rows.Add(isAdmin ? "Not Filled Today (Employees)" : "Today's Filled Entries", Convert.ToString(k["TodayFillingMetric"]));
            dt.Rows.Add(isAdmin ? "Not Allocated Today (Employees)" : "Not Allocated Working Days", Convert.ToString(k["NotAllocatedMetric"]));
            dt.Rows.Add("QA Reviewed Tasks", Convert.ToString(k["QAReviewedCount"]));
            dt.Rows.Add("QA Pass / Total Test Cases", Convert.ToString(k["PassTestCases"]) + " / " + Convert.ToString(k["TotalTestCases"]));
            if (k.Table.Columns.Contains("TotalLeavesYear"))
            {
                decimal clTaken = 0m, clTakenYr = 0m;
                decimal.TryParse(Convert.ToString(k["CasualLeavesTaken"]), out clTaken);
                if (k.Table.Columns.Contains("CasualLeavesTakenYear"))
                    decimal.TryParse(Convert.ToString(k["CasualLeavesTakenYear"]), out clTakenYr);
                else
                    clTakenYr = clTaken;
                dt.Rows.Add("Leave Days (In Range)", Convert.ToString(k["TotalLeavesYear"]) + " (CL: " + clTaken.ToString("0.#") + ", LWP: " + Convert.ToString(k["LWPLeavesTaken"]) + ")");
                dt.Rows.Add("Casual Leave Remaining (12/Yr)", Math.Max(0m, 12m - clTakenYr).ToString("0.#"));
            }
        }

        if (dsCharts != null && dsCharts.Tables.Count > 2 && dsCharts.Tables[2].Rows.Count > 0)
        {
            DataRow p = dsCharts.Tables[2].Rows[0];
            dt.Rows.Add("Pipeline - Allocated", Convert.ToString(p["Allocated"]));
            dt.Rows.Add("Pipeline - Filled", Convert.ToString(p["Filled"]));
            dt.Rows.Add("Pipeline - Forwarded to QA", Convert.ToString(p["FwdToQA"]));
            dt.Rows.Add("Pipeline - QA Reviewed", Convert.ToString(p["QAReviewed"]));
            dt.Rows.Add("Pipeline - PM Reviewed", Convert.ToString(p["PMReviewed"]));
            dt.Rows.Add("Pipeline - Final Approved", Convert.ToString(p["FinalApproved"]));
        }

        return dt;
    }

    private static void AddStyledSheet(XLWorkbook wb, string sheetName, DataTable source, HashSet<string> dropCols)
    {
        string safeName = sheetName.Length > 31 ? sheetName.Substring(0, 31) : sheetName;
        var ws = wb.Worksheets.Add(safeName);

        var cols = new List<DataColumn>();
        foreach (DataColumn c in source.Columns)
        {
            if (dropCols != null && dropCols.Contains(c.ColumnName)) continue;
            cols.Add(c);
        }

        if (cols.Count == 0)
        {
            ws.Cell(1, 1).Value = "No columns available";
            return;
        }

        for (int cIdx = 0; cIdx < cols.Count; cIdx++)
        {
            var cell = ws.Cell(1, cIdx + 1);
            cell.Value = cols[cIdx].ColumnName;
            cell.Style.Font.Bold = true;
            cell.Style.Font.FontColor = XLColor.White;
            cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#0D6B63");
            cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        }
        ws.Row(1).Height = 24;

        for (int rIdx = 0; rIdx < source.Rows.Count; rIdx++)
        {
            DataRow dr = source.Rows[rIdx];
            for (int cIdx = 0; cIdx < cols.Count; cIdx++)
            {
                object raw = dr[cols[cIdx]];
                string text = raw == DBNull.Value || raw == null ? "" : Convert.ToString(raw);
                if (text.IndexOf("<br", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    text = Regex.Replace(text, @"<br\s*/?>", Environment.NewLine, RegexOptions.IgnoreCase);
                }

                var cell = ws.Cell(rIdx + 2, cIdx + 1);
                double numVal;
                if (raw != DBNull.Value && (raw is int || raw is long || raw is decimal || raw is double) && double.TryParse(text, out numVal))
                {
                    cell.Value = numVal;
                }
                else
                {
                    cell.Value = text;
                }
                cell.Style.Alignment.WrapText = true;
                cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Top;
                cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                cell.Style.Border.OutsideBorderColor = XLColor.FromHtml("#E2E8F0");
                if (rIdx % 2 == 1)
                {
                    cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#F8FAFC");
                }
            }
        }

        if (source.Rows.Count == 0)
        {
            ws.Cell(2, 1).Value = "No records found for selected filters.";
        }

        ws.SheetView.FreezeRows(1);
        for (int cIdx = 1; cIdx <= cols.Count; cIdx++)
        {
            ws.Column(cIdx).AdjustToContents();
            if (ws.Column(cIdx).Width > 55) ws.Column(cIdx).Width = 55;
            if (ws.Column(cIdx).Width < 12) ws.Column(cIdx).Width = 12;
        }
    }
}
