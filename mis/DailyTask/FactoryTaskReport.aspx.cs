using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class mis_DailyTask_FactoryTaskReport : System.Web.UI.Page
{
    APIProcedure objdb = new APIProcedure();
    CultureInfo cult = new CultureInfo("gu-IN", true);

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["Emp_ID"] == null)
            {
                Response.Redirect("~/mis/Login.aspx");
                return;
            }

            if (!HasReportAccess())
            {
                Response.Redirect("~/mis/DailyTask/FactoryTaskEntry.aspx");
                return;
            }

            if (!IsPostBack)
            {
                ViewState["Emp_ID"] = Convert.ToString(Session["Emp_ID"]);

                DateTime now = DateTime.Now;
                DateTime firstDay = new DateTime(now.Year, now.Month, 1);
                txtFromDate.Text = firstDay.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                txtToDate.Text = now.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

                FillEmployees();
                ToggleStatusVisibility();
                LoadReport();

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
            }
        }
        catch (Exception ex)
        {
            ErrorMsg(ex);
        }
    }

    private bool HasReportAccess()
    {
        string officeId = Convert.ToString(Session["Office_ID"] ?? "1");
        DataTable dtAccessForm = Session["AccessForm"] as DataTable;
        if (dtAccessForm != null)
        {
            foreach (DataRow row in dtAccessForm.Rows)
            {
                if (Convert.ToString(row["Form_Path"]).IndexOf("FactoryTaskReport.aspx", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return true;
                }
            }
        }
        if (officeId == "2")
        {
            return false;
        }
        return Convert.ToString(Session["Role_ID"]) == "2";
    }

    private bool IsNullDataSet(DataSet dsCheck)
    {
        return dsCheck != null && dsCheck.Tables.Count > 0 && dsCheck.Tables[0].Rows.Count > 0;
    }

    private void ErrorMsg(Exception ex)
    {
        lblMsg.Text = objdb.Alert("fa-ban", "alert-danger", "Sorry! : Error ", ex.Message);
    }

    private void WarningMsg(string msg)
    {
        lblMsg.Text = objdb.Alert("fa-warning", "alert-warning", "Warning!", msg);
    }

    private void FillEmployees()
    {
        try
        {
            ddlEmployee.Items.Clear();
            DataSet dsEmp = objdb.ByProcedure("USP_FactoryTaskEntry",
                new string[] { "Flag", "OfficeId" },
                new string[] { "6", "2" }, "ds");

            if (IsNullDataSet(dsEmp))
            {
                ddlEmployee.DataTextField = "Employee_Name";
                ddlEmployee.DataValueField = "Employee_Id";
                ddlEmployee.DataSource = dsEmp.Tables[0];
                ddlEmployee.DataBind();
            }
            ddlEmployee.Items.Insert(0, new ListItem("All Employees", "0"));
        }
        catch (Exception ex)
        {
            ErrorMsg(ex);
        }
    }

    private void ToggleStatusVisibility()
    {
        divStatusFilter.Visible = (ddlFillStatus.SelectedValue != "2");
    }

    protected void ddlFillStatus_SelectedIndexChanged(object sender, EventArgs e)
    {
        ToggleStatusVisibility();
        LoadReport();
    }

    private void LoadReport()
    {
        try
        {
            lblMsg.Text = string.Empty;

            DateTime fromDt, toDt;
            string[] formats = new string[] { "dd/MM/yyyy", "d/M/yyyy", "dd-MM-yyyy", "d-M-yyyy" };
            bool fromOk = DateTime.TryParseExact(txtFromDate.Text.Trim(), formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out fromDt)
                || DateTime.TryParseExact(txtFromDate.Text.Trim(), formats, cult, DateTimeStyles.None, out fromDt);
            bool toOk = DateTime.TryParseExact(txtToDate.Text.Trim(), formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out toDt)
                || DateTime.TryParseExact(txtToDate.Text.Trim(), formats, cult, DateTimeStyles.None, out toDt);

            if (!fromOk || !toOk)
            {
                WarningMsg("Please enter valid From Date and To Date in DD/MM/YYYY format.");
                return;
            }
            if (fromDt > toDt)
            {
                WarningMsg("From Date cannot be greater than To Date.");
                return;
            }

            string empFilter = string.IsNullOrEmpty(ddlEmployee.SelectedValue) ? "0" : ddlEmployee.SelectedValue;
            string fillMode = string.IsNullOrEmpty(ddlFillStatus.SelectedValue) ? "1" : ddlFillStatus.SelectedValue;
            string statusFilter = (fillMode == "2" || string.IsNullOrEmpty(ddlTaskStatus.SelectedValue)) ? "0" : ddlTaskStatus.SelectedValue;

            DataSet dsRpt = objdb.ByProcedure("USP_FactoryTaskEntry",
                new string[] { "Flag", "OfficeId", "FromDate", "ToDate", "EmpId", "TaskStatus", "FillStatus" },
                new string[]
                {
                    "7",
                    "2",
                    fromDt.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
                    toDt.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
                    empFilter,
                    statusFilter,
                    fillMode
                }, "ds");

            if (IsNullDataSet(dsRpt))
            {
                DataTable dt = dsRpt.Tables[0];
                gvFactoryReport.DataSource = dt;
                gvFactoryReport.DataBind();

                if (gvFactoryReport.HeaderRow != null)
                {
                    gvFactoryReport.HeaderRow.TableSection = TableRowSection.TableHeader;
                    gvFactoryReport.UseAccessibleHeader = true;
                }

                lblTotalRecords.Text = dt.Rows.Count.ToString();
                HashSet<string> empSet = new HashSet<string>();
                decimal totalHours = 0;
                int completeCount = 0;
                int pendingCount = 0;

                foreach (DataRow r in dt.Rows)
                {
                    empSet.Add(Convert.ToString(r["EmpId"]));
                    decimal hrs;
                    if (decimal.TryParse(Convert.ToString(r["WorkingHours"]), out hrs))
                    {
                        totalHours += hrs;
                    }
                    string st = Convert.ToString(r["TaskStatus"]).Trim();
                    if (st.Equals("Complete", StringComparison.OrdinalIgnoreCase))
                        completeCount++;
                    else if (st.Equals("Pending", StringComparison.OrdinalIgnoreCase) || st.Equals("Not Filled", StringComparison.OrdinalIgnoreCase))
                        pendingCount++;
                }

                lblEmployeeCount.Text = empSet.Count.ToString();
                lblTotalHours.Text = totalHours.ToString("0.00", CultureInfo.InvariantCulture) + " Hrs";
                lblCompleteCount.Text = completeCount.ToString();
                lblPendingCount.Text = pendingCount.ToString();
            }
            else
            {
                gvFactoryReport.DataSource = null;
                gvFactoryReport.DataBind();
                lblTotalRecords.Text = "0";
                lblEmployeeCount.Text = "0";
                lblTotalHours.Text = "0.00 Hrs";
                lblCompleteCount.Text = "0";
                lblPendingCount.Text = "0";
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
        txtFromDate.Text = new DateTime(now.Year, now.Month, 1).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
        txtToDate.Text = now.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
        ddlEmployee.SelectedIndex = 0;
        ddlFillStatus.SelectedIndex = 0;
        ddlTaskStatus.SelectedIndex = 0;
        ToggleStatusVisibility();
        LoadReport();
    }

    protected string GetStatusBadge(object statusObj)
    {
        string s = statusObj != null ? statusObj.ToString().Trim() : "";
        if (s.Equals("Complete", StringComparison.OrdinalIgnoreCase))
            return "<span class='badge-status-complete'><i class='fa fa-check-circle me-1'></i>Complete</span>";
        if (s.Equals("Partially Complete", StringComparison.OrdinalIgnoreCase))
            return "<span class='badge-status-partial'><i class='fa fa-adjust me-1'></i>Partially Complete</span>";
        if (s.Equals("Pending", StringComparison.OrdinalIgnoreCase))
            return "<span class='badge-status-pending'><i class='fa fa-clock-o me-1'></i>Pending</span>";
        if (s.Equals("Not Filled", StringComparison.OrdinalIgnoreCase))
            return "<span class='badge-status-notfilled'><i class='fa fa-times-circle me-1'></i>Not Filled</span>";
        return string.Format("<span class='badge bg-secondary'>{0}</span>", s);
    }
}
