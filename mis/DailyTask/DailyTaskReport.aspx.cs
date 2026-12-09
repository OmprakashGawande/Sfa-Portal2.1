using System;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class mis_DailyTask_DailyTaskReport : System.Web.UI.Page
{
    APIProcedure objdb = new APIProcedure();
    CultureInfo cult = new CultureInfo("gu-IN", true);
    DataSet ds = new DataSet();

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["Emp_ID"] == null)
            {
                Response.Redirect("~/mis/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                ViewState["Emp_ID"] = Session["Emp_ID"].ToString();

                // Set default dates: 1st of current month to today
                DateTime now = DateTime.Now;
                DateTime firstDayOfMonth = new DateTime(now.Year, now.Month, 1);
                txtFromDate.Text = firstDayOfMonth.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                txtToDate.Text = now.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

                CheckUserRole();
                FillPriority();
                FillProjects();

                // Generate Breadcrumb
                try
                {
                    string currentPath = Request.Url.AbsolutePath.Substring(Request.Url.AbsolutePath.LastIndexOf("/") + 1);
                    MainMaster master = this.Master as MainMaster;
                    if (master != null)
                    {
                        master.GenerateBreadcrumb(currentPath);
                    }
                }
                catch { }

                // Load initial report
                LoadReport();
            }
        }
        catch (Exception ex)
        {
            ErrorMsg(ex);
        }
    }

    private void CheckUserRole()
    {
        try
        {
            string currentEmpId = Convert.ToString(ViewState["Emp_ID"]);
            bool isAdminOrManager = false;

            // Query Flag 7 to check if user has Admin or Project Manager role
            DataSet dsRole = objdb.ByProcedure("USP_TaskAllocationEntry",
                new string[] { "Flag", "EmpId" },
                new string[] { "7", currentEmpId }, "ds");

            if (IsNullDataSet(dsRole))
            {
                int count = Convert.ToInt32(dsRole.Tables[0].Rows[0]["IsAdminOrManager"]);
                isAdminOrManager = (count > 0);
            }

            ViewState["IsAdminOrManager"] = isAdminOrManager;

            if (isAdminOrManager)
            {
                divEmployeeFilter.Visible = true;
                lblRoleBadge.Text = "Role: Administrator / Manager View";
                lblRoleBadge.CssClass = "badge bg-primary text-white px-3 py-2 fs-6";
                FillEmployees();
            }
            else
            {
                // Non-admin / regular employee can only view their own records
                divEmployeeFilter.Visible = false;
                lblRoleBadge.Text = "Role: My Daily Tasks View";
                lblRoleBadge.CssClass = "badge bg-info text-white px-3 py-2 fs-6";
            }
        }
        catch (Exception ex)
        {
            ErrorMsg(ex);
        }
    }

    private void FillEmployees()
    {
        try
        {
            ddlEmployee.Items.Clear();
            string currentEmpId = Convert.ToString(ViewState["Emp_ID"]);
            DataSet dsEmp = objdb.ByProcedure("USP_TaskAllocationEntry",
                new string[] { "Flag", "EmpId" },
                new string[] { "12", currentEmpId }, "ds");

            if (IsNullDataSet(dsEmp))
            {
                ddlEmployee.DataTextField = "Employee_Name";
                ddlEmployee.DataValueField = "Employee_Id";
                ddlEmployee.DataSource = dsEmp.Tables[0];
                ddlEmployee.DataBind();
            }

            // Safeguard: ensure currently logged-in manager/user is always selectable in the Employee dropdown
            int loggedInId;
            if (int.TryParse(currentEmpId, out loggedInId) && loggedInId > 0 && ddlEmployee.Items.FindByValue(currentEmpId) == null)
            {
                DataSet dsSelf = objdb.ByDataSet("SELECT Emp_ID, Emp_Name FROM tblHREmployee WHERE Emp_ID = " + loggedInId + " AND Emp_IsActive = 1");
                if (IsNullDataSet(dsSelf))
                {
                    string selfName = Convert.ToString(dsSelf.Tables[0].Rows[0]["Emp_Name"]);
                    if (!string.IsNullOrWhiteSpace(selfName))
                    {
                        ddlEmployee.Items.Add(new ListItem(selfName, currentEmpId));
                    }
                }
            }

            ddlEmployee.Items.Insert(0, new ListItem("All Employees", "0"));
        }
        catch (Exception ex)
        {
            ErrorMsg(ex);
        }
    }

    private void FillPriority()
    {
        try
        {
            ddlPriority.Items.Clear();
            DataSet dsPriority = objdb.ByProcedure("USP_TaskAllocation",
                new string[] { "Flag" },
                new string[] { "7" }, "ds");

            if (IsNullDataSet(dsPriority))
            {
                ddlPriority.DataTextField = "PriorityType";
                ddlPriority.DataValueField = "PriorityTypeId";
                ddlPriority.DataSource = dsPriority.Tables[0];
                ddlPriority.DataBind();
            }
            ddlPriority.Items.Insert(0, new ListItem("All Priorities", "0"));
        }
        catch
        {
            ddlPriority.Items.Clear();
            ddlPriority.Items.Insert(0, new ListItem("All Priorities", "0"));
        }
    }

    private void FillProjects()
    {
        try
        {
            ddlProject.Items.Clear();
            DataSet dsProject = objdb.ByProcedure("USP_TaskAllocation",
                new string[] { "Flag" },
                new string[] { "2" }, "ds");

            if (IsNullDataSet(dsProject))
            {
                ddlProject.DataTextField = "Project_Name";
                ddlProject.DataValueField = "Project_Id";
                ddlProject.DataSource = dsProject.Tables[0];
                ddlProject.DataBind();
            }
            ddlProject.Items.Insert(0, new ListItem("All Projects", "0"));
        }
        catch
        {
            ddlProject.Items.Clear();
            ddlProject.Items.Insert(0, new ListItem("All Projects", "0"));
        }
    }

    private void LoadReport()
    {
        try
        {
            lblMsg.Text = string.Empty;

            // 1. Validate Dates
            if (string.IsNullOrWhiteSpace(txtFromDate.Text))
            {
                WarningMsg("Please select From Date.");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtToDate.Text))
            {
                WarningMsg("Please select To Date.");
                return;
            }

            DateTime fromDate, toDate;
            string[] formats = new string[] { "dd/MM/yyyy", "d/M/yyyy", "dd-MM-yyyy", "d-M-yyyy" };

            bool fromParsed = DateTime.TryParseExact(txtFromDate.Text.Trim(), formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out fromDate) ||
                              DateTime.TryParse(txtFromDate.Text.Trim(), cult, DateTimeStyles.None, out fromDate);

            bool toParsed = DateTime.TryParseExact(txtToDate.Text.Trim(), formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out toDate) ||
                            DateTime.TryParse(txtToDate.Text.Trim(), cult, DateTimeStyles.None, out toDate);

            if (!fromParsed || !toParsed)
            {
                WarningMsg("Invalid Date format. Please enter date as DD/MM/YYYY.");
                return;
            }

            if (fromDate > toDate)
            {
                WarningMsg("From Date cannot be greater than To Date.");
                return;
            }

            // 2. Determine Scope (Admin vs Employee Security Enforcement)
            bool isAdminOrManager = ViewState["IsAdminOrManager"] != null && Convert.ToBoolean(ViewState["IsAdminOrManager"]);
            string currentEmpId = Convert.ToString(ViewState["Emp_ID"]);
            string empIdToQuery = null;

            if (isAdminOrManager)
            {
                if (ddlEmployee.SelectedValue != "0" && !string.IsNullOrEmpty(ddlEmployee.SelectedValue))
                {
                    empIdToQuery = ddlEmployee.SelectedValue;
                }
            }
            else
            {
                // Strict Server-Side Security: Force logged-in employee ID
                empIdToQuery = currentEmpId;
            }

            string priorityIdToQuery = (ddlPriority.SelectedValue != "0" && !string.IsNullOrEmpty(ddlPriority.SelectedValue))
                ? ddlPriority.SelectedValue
                : null;

            string projectIdToQuery = (ddlProject.SelectedValue != "0" && !string.IsNullOrEmpty(ddlProject.SelectedValue))
                ? ddlProject.SelectedValue
                : "0";

            string fillStatusToQuery = !string.IsNullOrEmpty(ddlFilledStatus.SelectedValue)
                ? ddlFilledStatus.SelectedValue
                : "1";

            hfExcelHeader.Value = (fillStatusToQuery == "2")
                ? "Daily Task Report - Not Filled"
                : "Daily Task Report - Filled";

            // 3. Query via USP_TaskAllocationEntry Flag 4
            ds = objdb.ByProcedure("USP_TaskAllocationEntry",
                new string[] { "Flag", "EmpId", "ProjectId", "PriorityId", "FromDate", "ToDate", "FillStatus" },
                new string[] { 
                    "4", 
                    empIdToQuery, 
                    projectIdToQuery,
                    priorityIdToQuery, 
                    fromDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture), 
                    toDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
                    fillStatusToQuery
                }, "ds");

            gvReport.DataSource = null;
            gvReport.DataBind();

            if (IsNullDataSet(ds))
            {
                DataTable dt = ds.Tables[0];
                gvReport.DataSource = dt;
                gvReport.DataBind();

                if (gvReport.Rows.Count > 0)
                {
                    gvReport.HeaderRow.TableSection = TableRowSection.TableHeader;
                    gvReport.UseAccessibleHeader = true;
                }

                lblRecordCount.Text = dt.Rows.Count.ToString();
                int totalMinutes = 0;
                foreach (DataRow row in dt.Rows)
                {
                    if (row["WorkingHours"] != DBNull.Value && !string.IsNullOrWhiteSpace(row["WorkingHours"].ToString()))
                    {
                        totalMinutes += ParseWorkingMinutes(row["WorkingHours"]);
                    }
                }
                lblTotalHours.Text = FormatMinutesToHHMM(totalMinutes);
            }
            else
            {
                lblRecordCount.Text = "0";
                lblTotalHours.Text = "00:00";
            }
        }
        catch (Exception ex)
        {
            ErrorMsg(ex);
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        LoadReport();
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        DateTime now = DateTime.Now;
        DateTime firstDayOfMonth = new DateTime(now.Year, now.Month, 1);
        txtFromDate.Text = firstDayOfMonth.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
        txtToDate.Text = now.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

        if (ddlEmployee.Items.Count > 0)
        {
            ddlEmployee.SelectedIndex = 0;
        }
        if (ddlPriority.Items.Count > 0)
        {
            ddlPriority.SelectedIndex = 0;
        }
        if (ddlProject.Items.Count > 0)
        {
            ddlProject.SelectedIndex = 0;
        }
        if (ddlFilledStatus.Items.Count > 0)
        {
            ddlFilledStatus.SelectedValue = "1";
        }

        lblMsg.Text = string.Empty;
        LoadReport();
    }

    protected void gvReport_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            DataRowView drv = e.Row.DataItem as DataRowView;
            if (drv != null)
            {
                string priority = Convert.ToString(drv["Priority"]).ToLower();
                string priorityId = drv.Row.Table.Columns.Contains("PriorityId") ? Convert.ToString(drv["PriorityId"]) : "";

                // High Priority Complete Row Red
                if (priority.Contains("high") || priority.Contains("critical") || priorityId == "1")
                {
                    e.Row.CssClass = (e.Row.CssClass + " row-high-priority").Trim();
                }
            }
        }
    }

    protected string GetPriorityBadge(object priority, object priorityId)
    {
        string p = priority != null ? priority.ToString().Trim() : "";
        string pid = priorityId != null ? priorityId.ToString().Trim() : "";
        string pLower = p.ToLower();

        if (pLower.Contains("high") || pLower.Contains("critical") || pid == "1")
            return string.Format("<span class='badge-priority-high text-nowrap'><i class='fa fa-bolt me-1'></i>{0}</span>", p);
        if (pLower.Contains("medium") || pLower.Contains("normal") || pid == "2")
            return string.Format("<span class='badge-priority-medium text-nowrap'>{0}</span>", p);
        if (pLower.Contains("low") || pid == "3")
            return string.Format("<span class='badge-priority-low text-nowrap'>{0}</span>", p);
        if (pLower.Contains("spot") || pid == "4")
            return string.Format("<span class='badge-priority-spot text-nowrap'><i class='fa fa-crosshairs me-1'></i>{0}</span>", p);

        return string.Format("<span class='badge-priority-default text-nowrap'>{0}</span>", p);
    }

    protected string GetTicketTypeClass(object ticketType)
    {
        string t = ticketType != null ? ticketType.ToString() : "";
        if (t.Contains("Support") && !t.Contains("Production"))
            return "badge-ticket-a";
        if (t.Contains("Ongoing") || t.Contains("On going"))
            return "badge-ticket-b";
        if (t.Contains("Enhancement"))
            return "badge-ticket-c";
        if (t.Contains("Production Support"))
            return "badge-ticket-d";
        if (t.Contains("Production Development"))
            return "badge-ticket-e";
        if (t.Contains("CR Activity"))
            return "badge-ticket-f";
        return "bg-secondary";
    }

    protected string GetStatusBadge(object taskStatus)
    {
        string s = taskStatus != null ? taskStatus.ToString().Trim() : "";
        if (s.Equals("Complete", StringComparison.OrdinalIgnoreCase))
        {
            return "<span class='badge-status-complete text-nowrap'><i class='fa fa-check-circle me-1'></i>Complete</span>";
        }
        else if (s.Equals("Partially Complete", StringComparison.OrdinalIgnoreCase))
        {
            return "<span class='badge-status-partial text-nowrap'><i class='fa fa-adjust me-1'></i>Partially Complete</span>";
        }
        else if (s.Equals("Pending", StringComparison.OrdinalIgnoreCase))
        {
            return "<span class='badge-status-pending text-nowrap'><i class='fa fa-clock-o me-1'></i>Pending</span>";
        }
        else if (s.Equals("Not Filled", StringComparison.OrdinalIgnoreCase))
        {
            return "<span class='badge-status-pending text-nowrap'><i class='fa fa-times-circle me-1'></i>Not Filled</span>";
        }
        else
        {
            return string.Format("<span class='badge bg-secondary text-nowrap'>{0}</span>", s);
        }
    }

    private int ParseWorkingMinutes(object workingHours)
    {
        string hrs = workingHours != null ? workingHours.ToString() : "";
        hrs = System.Text.RegularExpressions.Regex.Replace(hrs, "hrs", "", System.Text.RegularExpressions.RegexOptions.IgnoreCase).Trim();
        if (string.IsNullOrEmpty(hrs) || hrs == "-" || hrs.Equals("NA", StringComparison.OrdinalIgnoreCase))
        {
            return 0;
        }

        if (hrs.Contains(":"))
        {
            string[] parts = hrs.Split(':');
            int h = 0, m = 0;
            int.TryParse(parts[0].Trim(), out h);
            if (parts.Length > 1)
            {
                int.TryParse(parts[1].Trim(), out m);
            }
            return Math.Max(0, (h * 60) + m);
        }

        double decHours = 0;
        if (double.TryParse(hrs, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decHours))
        {
            return Math.Max(0, (int)Math.Round(decHours * 60.0, MidpointRounding.AwayFromZero));
        }
        return 0;
    }

    private string FormatMinutesToHHMM(int totalMinutes)
    {
        if (totalMinutes < 0) totalMinutes = 0;
        int hrs = totalMinutes / 60;
        int mins = totalMinutes % 60;
        return string.Format("{0:00}:{1:00}", hrs, mins);
    }

    protected string GetWorkingHoursBadge(object workingHours)
    {
        string hrs = workingHours != null ? workingHours.ToString().Trim() : "";
        if (string.IsNullOrEmpty(hrs) || hrs == "-" || hrs.Equals("NA", StringComparison.OrdinalIgnoreCase))
        {
            return "<span class='badge bg-light text-muted border text-nowrap'>-</span>";
        }
        string formatted = FormatMinutesToHHMM(ParseWorkingMinutes(hrs));
        return string.Format("<span class='badge bg-light-success text-success font-weight-bold fs-6 text-nowrap'>{0} Hrs</span>", formatted);
    }

    protected string GetQABadge(object qaName)
    {
        string qa = qaName != null ? qaName.ToString().Trim() : "";
        if (string.IsNullOrEmpty(qa) || qa.Equals("NA", StringComparison.OrdinalIgnoreCase) || qa.Equals("0"))
        {
            return "<span class='badge bg-light text-muted border px-2 py-1 text-nowrap'>NA</span>";
        }
        return string.Format("<span class='badge bg-info text-white px-2 py-1 text-nowrap'><i class='fa fa-user-check me-1'></i>{0}</span>", qa);
    }

    protected void gvReport_PreRender(object sender, EventArgs e)
    {
        if (gvReport.Rows.Count > 0 && gvReport.HeaderRow != null)
        {
            gvReport.UseAccessibleHeader = true;
            gvReport.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
    }

    private bool IsNullDataSet(DataSet ds)
    {
        return ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0;
    }

    private string ErrorMsg(Exception ex)
    {
        lblMsg.Text = objdb.Alert("fa-ban", "alert-danger", "Sorry! : Error ", ex.Message.ToString());
        return lblMsg.Text;
    }

    private string SuccessMsg(string msg)
    {
        lblMsg.Text = objdb.Alert("fa-check", "alert-success", "Success!", msg);
        return lblMsg.Text;
    }

    private string WarningMsg(string msg)
    {
        lblMsg.Text = objdb.Alert("fa-warning", "alert-warning", "Warning! ", msg);
        return lblMsg.Text;
    }
}
