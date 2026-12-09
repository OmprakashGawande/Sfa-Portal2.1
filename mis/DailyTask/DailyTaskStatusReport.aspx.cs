using System;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class mis_DailyTask_DailyTaskStatusReport : System.Web.UI.Page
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

                DateTime now = DateTime.Now;
                DateTime firstDayOfMonth = new DateTime(now.Year, now.Month, 1);
                txtFromDate.Text = firstDayOfMonth.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                txtToDate.Text = now.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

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

                LoadSummary();
            }
        }
        catch (Exception ex)
        {
            ErrorMsg(ex);
        }
    }

    private void LoadSummary()
    {
        try
        {
            lblMsg.Text = string.Empty;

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

            if ((toDate - fromDate).TotalDays > 365)
            {
                WarningMsg("Please select a date range within 366 days.");
                return;
            }

            ds = objdb.ByProcedure("USP_TaskAllocationEntry",
                new string[] { "Flag", "FromDate", "ToDate" },
                new string[] {
                    "13",
                    fromDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
                    toDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)
                }, "ds");

            gvSummary.DataSource = null;
            gvSummary.DataBind();

            if (IsNullDataSet(ds))
            {
                DataTable dt = ds.Tables[0];
                gvSummary.DataSource = dt;
                gvSummary.DataBind();

                if (gvSummary.Rows.Count > 0)
                {
                    gvSummary.HeaderRow.TableSection = TableRowSection.TableHeader;
                    gvSummary.UseAccessibleHeader = true;
                }

                int totalDays = dt.Rows.Count;
                int eligibleEmp = dt.Rows[0]["TotalEmployees"] != DBNull.Value ? Convert.ToInt32(dt.Rows[0]["TotalEmployees"]) : 0;
                long totalFilled = 0;
                long totalNotFilled = 0;

                foreach (DataRow row in dt.Rows)
                {
                    if (row["FilledEmployees"] != DBNull.Value)
                        totalFilled += Convert.ToInt64(row["FilledEmployees"]);
                    if (row["NotFilledEmployees"] != DBNull.Value)
                        totalNotFilled += Convert.ToInt64(row["NotFilledEmployees"]);
                }

                lblRecordCount.Text = totalDays.ToString();
                lblTotalDays.Text = totalDays.ToString();
                lblEligibleEmployees.Text = eligibleEmp.ToString();
                lblTotalFilledCount.Text = totalFilled.ToString();
                lblTotalNotFilledCount.Text = totalNotFilled.ToString();
            }
            else
            {
                lblRecordCount.Text = "0";
                lblTotalDays.Text = "0";
                lblEligibleEmployees.Text = "0";
                lblTotalFilledCount.Text = "0";
                lblTotalNotFilledCount.Text = "0";
            }
        }
        catch (Exception ex)
        {
            ErrorMsg(ex);
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        LoadSummary();
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        DateTime now = DateTime.Now;
        DateTime firstDayOfMonth = new DateTime(now.Year, now.Month, 1);
        txtFromDate.Text = firstDayOfMonth.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
        txtToDate.Text = now.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
        lblMsg.Text = string.Empty;
        LoadSummary();
    }

    protected void gvSummary_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "ViewDetail")
            {
                string[] parts = Convert.ToString(e.CommandArgument).Split('|');
                if (parts.Length < 2) return;

                string dateIso = parts[0];
                string fillStatus = parts[1]; // "0" = All, "1" = Filled, "2" = Not Filled
                string displayDate = parts.Length >= 3 ? parts[2] : dateIso;

                LoadDetailModal(dateIso, fillStatus, displayDate);
            }
        }
        catch (Exception ex)
        {
            ErrorMsg(ex);
        }
    }

    private void LoadDetailModal(string dateIso, string fillStatus, string displayDate)
    {
        DataSet dsDetail = objdb.ByProcedure("USP_TaskAllocationEntry",
            new string[] { "Flag", "FromDate", "FillStatus" },
            new string[] { "14", dateIso, fillStatus }, "ds");

        ConfigureDetailColumns(fillStatus);

        gvDetail.DataSource = null;
        gvDetail.DataBind();

        int rowCount = 0;
        if (IsNullDataSet(dsDetail))
        {
            DataTable dtDetail = dsDetail.Tables[0];
            rowCount = dtDetail.Rows.Count;
            gvDetail.DataSource = dtDetail;
            gvDetail.DataBind();

            if (gvDetail.Rows.Count > 0)
            {
                gvDetail.HeaderRow.TableSection = TableRowSection.TableHeader;
                gvDetail.UseAccessibleHeader = true;
            }
        }

        string statusLabel = fillStatus == "1"
            ? "Task Filled Employees"
            : (fillStatus == "2" ? "Task Not Filled Employees" : "All Eligible Employees");

        lblModalTitle.Text = string.Format("{0} - {1}", statusLabel, displayDate);
        lblModalSubtitle.Text = string.Format("{0} record(s) found (Admin & Project Managers excluded)", rowCount);
        hfModalExcelTitle.Value = string.Format("{0} - {1}", statusLabel, displayDate);

        ScriptManager.RegisterStartupScript(this, this.GetType(), "OpenDetailModal", "showDetailModal();", true);
    }

    private void ConfigureDetailColumns(string fillStatus)
    {
        // Column indices in gvDetail:
        // 0: S.No, 1: EmpCode, 2: EmployeeName, 3: Designation, 4: MobileNo,
        // 5: ProjectName, 6: StartTime, 7: EndTime, 8: WorkingHours, 9: Priority,
        // 10: Allocated, 11: TicketType, 12: AllocatedProject, 13: AllocatedTask,
        // 14: Status, 15: Remark
        bool isFilled = (fillStatus == "1");
        bool isNotFilled = (fillStatus == "2");
        bool isAll = (!isFilled && !isNotFilled);

        gvDetail.Columns[4].Visible = !isFilled;       // Mobile No (Total / Not Filled)
        gvDetail.Columns[5].Visible = !isNotFilled;    // Project Name (Total / Filled)
        gvDetail.Columns[6].Visible = isFilled;        // Start Time (Filled only)
        gvDetail.Columns[7].Visible = isFilled;        // End Time (Filled only)
        gvDetail.Columns[8].Visible = !isNotFilled;    // Working Hours (Total / Filled)
        gvDetail.Columns[9].Visible = isFilled;        // Priority (Filled only)
        gvDetail.Columns[10].Visible = isFilled;       // Allocated By (Filled only)
        gvDetail.Columns[11].Visible = isFilled;       // Ticket Type (Filled only)
        gvDetail.Columns[12].Visible = isNotFilled;    // Allocated Project (Not Filled only)
        gvDetail.Columns[13].Visible = isNotFilled;    // Allocated Task (Not Filled only)
        gvDetail.Columns[14].Visible = true;           // Status (All modes)
        gvDetail.Columns[15].Visible = !isNotFilled;   // Activity / Remark (Total / Filled)
    }

    protected void gvSummary_PreRender(object sender, EventArgs e)
    {
        if (gvSummary.Rows.Count > 0 && gvSummary.HeaderRow != null)
        {
            gvSummary.UseAccessibleHeader = true;
            gvSummary.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
    }

    protected void gvDetail_PreRender(object sender, EventArgs e)
    {
        if (gvDetail.Rows.Count > 0 && gvDetail.HeaderRow != null)
        {
            gvDetail.UseAccessibleHeader = true;
            gvDetail.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
    }

    protected string GetProgressBarClass(object percentObj)
    {
        double pct = 0;
        if (percentObj != null) double.TryParse(percentObj.ToString(), out pct);

        if (pct >= 80) return "progress-bar bg-success";
        if (pct >= 40) return "progress-bar bg-warning";
        return "progress-bar bg-danger";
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

    protected string GetHoursBadge(object workingHours)
    {
        string hrs = workingHours != null ? workingHours.ToString().Trim() : "";
        if (string.IsNullOrEmpty(hrs) || hrs == "-" || hrs.Equals("NA", StringComparison.OrdinalIgnoreCase))
        {
            return "<span class='badge bg-light text-muted border text-nowrap'>-</span>";
        }
        string formatted = FormatMinutesToHHMM(ParseWorkingMinutes(hrs));
        return string.Format("<span class='badge bg-light-success text-success font-weight-bold text-nowrap'>{0} Hrs</span>", formatted);
    }

    protected string GetDetailStatusBadge(object statusObj)
    {
        string s = statusObj != null ? statusObj.ToString().Trim() : "";
        if (s.Equals("Filled", StringComparison.OrdinalIgnoreCase) || s.Equals("Complete", StringComparison.OrdinalIgnoreCase))
        {
            return string.Format("<span class='badge-status-filled'><i class='fa fa-check-circle me-1'></i>{0}</span>", s);
        }
        if (s.Equals("Partially Complete", StringComparison.OrdinalIgnoreCase))
        {
            return string.Format("<span class='badge-status-partial'><i class='fa fa-adjust me-1'></i>{0}</span>", s);
        }
        if (s.Equals("Not Filled", StringComparison.OrdinalIgnoreCase) || s.Equals("Pending", StringComparison.OrdinalIgnoreCase))
        {
            return string.Format("<span class='badge-status-notfilled'><i class='fa fa-times-circle me-1'></i>{0}</span>", s);
        }
        return string.Format("<span class='badge bg-secondary text-nowrap'>{0}</span>", s);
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

    private string WarningMsg(string msg)
    {
        lblMsg.Text = objdb.Alert("fa-warning", "alert-warning", "Warning! ", msg);
        return lblMsg.Text;
    }
}
