using System;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class mis_DailyTask_FactoryTaskEntry : System.Web.UI.Page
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
                ViewState["Emp_ID"] = Convert.ToString(Session["Emp_ID"]);
                ViewState["Office_ID"] = Convert.ToString(Session["Office_ID"] ?? "2");

                lblEmployeeBadge.Text = Convert.ToString(Session["Emp_Name"] ?? "Staff");
                lblOfficeBadge.Text = Convert.ToString(Session["Office_Name"] ?? "Industrial Unit");

                txtTaskDate.Text = DateTime.Now.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                txtStartTime.Text = "09:30 AM";
                txtEndTime.Text = "05:30 PM";
                txtWorkingHours.Text = "8.00 Hrs";

                LoadSavedTasks();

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

    private bool IsNullDataSet(DataSet dsCheck)
    {
        return dsCheck != null && dsCheck.Tables.Count > 0 && dsCheck.Tables[0].Rows.Count > 0;
    }

    private void ErrorMsg(Exception ex)
    {
        lblMsg.Text = objdb.Alert("fa-ban", "alert-danger", "Sorry! : Error ", ex.Message);
    }

    private void SuccessMsg(string msg)
    {
        lblMsg.Text = objdb.Alert("fa-check", "alert-success", "Success!", msg);
    }

    private void WarningMsg(string msg)
    {
        lblMsg.Text = objdb.Alert("fa-warning", "alert-warning", "Warning!", msg);
    }

    private bool TryParseTaskDate(out DateTime parsedDate)
    {
        string raw = Convert.ToString(txtTaskDate.Text).Trim();
        string[] formats = new string[] { "dd/MM/yyyy", "d/M/yyyy", "dd-MM-yyyy", "d-M-yyyy" };
        if (DateTime.TryParseExact(raw, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDate)
            || DateTime.TryParseExact(raw, formats, cult, DateTimeStyles.None, out parsedDate))
        {
            if (parsedDate.Date > DateTime.Today)
            {
                return false;
            }
            return true;
        }
        parsedDate = DateTime.Today;
        return false;
    }

    private void LoadSavedTasks()
    {
        try
        {
            DateTime selectedDate;
            if (!TryParseTaskDate(out selectedDate))
            {
                selectedDate = DateTime.Today;
                txtTaskDate.Text = selectedDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
            }

            lblSelectedDateHeading.Text = selectedDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

            string empId = Convert.ToString(ViewState["Emp_ID"]);
            ds = objdb.ByProcedure("USP_FactoryTaskEntry",
                new string[] { "Flag", "EmpId", "TaskDate" },
                new string[] { "2", empId, selectedDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) },
                "ds");

            if (IsNullDataSet(ds))
            {
                DataTable dt = ds.Tables[0];
                gvFactoryTasks.DataSource = dt;
                gvFactoryTasks.DataBind();

                lblTaskCount.Text = dt.Rows.Count.ToString();
                decimal totalHrs = 0;
                foreach (DataRow row in dt.Rows)
                {
                    decimal h;
                    if (decimal.TryParse(Convert.ToString(row["WorkingHours"]), out h))
                    {
                        totalHrs += h;
                    }
                }
                lblTotalHours.Text = totalHrs.ToString("0.00", CultureInfo.InvariantCulture);
            }
            else
            {
                gvFactoryTasks.DataSource = null;
                gvFactoryTasks.DataBind();
                lblTaskCount.Text = "0";
                lblTotalHours.Text = "0.00";
            }
        }
        catch (Exception ex)
        {
            ErrorMsg(ex);
        }
    }

    protected void txtTaskDate_TextChanged(object sender, EventArgs e)
    {
        lblMsg.Text = string.Empty;
        DateTime dt;
        if (!TryParseTaskDate(out dt))
        {
            txtTaskDate.Text = DateTime.Now.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
            WarningMsg("Future date is not allowed. Showing today's date.");
        }
        else
        {
            txtTaskDate.Text = dt.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
        }
        LoadSavedTasks();
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            lblMsg.Text = string.Empty;

            DateTime taskDate;
            if (!TryParseTaskDate(out taskDate))
            {
                WarningMsg("Please select a valid Task Date (today or previous date).");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtTaskTitle.Text))
            {
                WarningMsg("Please enter Task Title / Work Name.");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtStartTime.Text))
            {
                WarningMsg("Please select Start Time.");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtEndTime.Text))
            {
                WarningMsg("Please select End Time.");
                return;
            }
            if (string.IsNullOrEmpty(ddlTaskStatus.SelectedValue) || ddlTaskStatus.SelectedValue == "0")
            {
                WarningMsg("Please select Task Status.");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtTaskRemark.Text))
            {
                WarningMsg("Please enter Task Details / Remark.");
                return;
            }

            string startCombined = taskDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) + " " + txtStartTime.Text.Trim();
            string endCombined = taskDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) + " " + txtEndTime.Text.Trim();

            DateTime startDt, endDt;
            string[] dtFormats = new string[] { "dd/MM/yyyy hh:mm tt", "dd/MM/yyyy h:mm tt", "dd/MM/yyyy HH:mm" };
            if (!DateTime.TryParseExact(startCombined, dtFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out startDt)
                || !DateTime.TryParseExact(endCombined, dtFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out endDt))
            {
                WarningMsg("Invalid Start Time or End Time format.");
                return;
            }

            if (endDt <= startDt)
            {
                WarningMsg("End Time must be greater than Start Time.");
                return;
            }

            double workingHours = Math.Round((endDt - startDt).TotalHours, 2);
            if (workingHours > 16.00)
            {
                WarningMsg("Working hours cannot exceed 16.00 hours in a single entry.");
                return;
            }

            string empId = Convert.ToString(ViewState["Emp_ID"]);
            string officeId = Convert.ToString(ViewState["Office_ID"] ?? "2");
            string remarkHtml = txtTaskRemark.Text.Trim().Replace(Environment.NewLine, "<br />");

            if (ViewState["EditTaskId"] != null)
            {
                string editTaskId = Convert.ToString(ViewState["EditTaskId"]);
                ds = objdb.ByProcedure("USP_FactoryTaskEntry",
                    new string[]
                    {
                        "Flag", "TaskId", "EmpId", "TaskDate", "TaskTitle", "ShiftOrArea",
                        "StartTime", "EndTime", "WorkingHours", "TaskStatus", "TaskRemark", "CreatedBy"
                    },
                    new string[]
                    {
                        "3", editTaskId, empId,
                        taskDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                        txtTaskTitle.Text.Trim(),
                        ddlShiftOrArea.SelectedValue,
                        txtStartTime.Text.Trim(),
                        txtEndTime.Text.Trim(),
                        workingHours.ToString("0.00", CultureInfo.InvariantCulture),
                        ddlTaskStatus.SelectedValue,
                        remarkHtml,
                        empId
                    }, "ds");

                if (IsNullDataSet(ds) && Convert.ToString(ds.Tables[0].Rows[0]["Stat"]).Equals("Ok"))
                {
                    ResetFormFields(keepDate: true);
                    LoadSavedTasks();
                    string okMsg = "Daily work entry updated successfully!";
                    SuccessMsg(okMsg);
                    ShowModal(okMsg);
                }
                else
                {
                    string err = IsNullDataSet(ds) ? Convert.ToString(ds.Tables[0].Rows[0]["Msg"]) : "Failed to update task.";
                    WarningMsg(err);
                }
            }
            else
            {
                ds = objdb.ByProcedure("USP_FactoryTaskEntry",
                    new string[]
                    {
                        "Flag", "EmpId", "OfficeId", "TaskDate", "TaskTitle", "ShiftOrArea",
                        "StartTime", "EndTime", "WorkingHours", "TaskStatus", "TaskRemark",
                        "CreatedBy", "CreatedByIp"
                    },
                    new string[]
                    {
                        "1", empId, officeId,
                        taskDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                        txtTaskTitle.Text.Trim(),
                        ddlShiftOrArea.SelectedValue,
                        txtStartTime.Text.Trim(),
                        txtEndTime.Text.Trim(),
                        workingHours.ToString("0.00", CultureInfo.InvariantCulture),
                        ddlTaskStatus.SelectedValue,
                        remarkHtml,
                        empId,
                        objdb.GetLocalIPAddress()
                    }, "ds");

                if (IsNullDataSet(ds) && Convert.ToString(ds.Tables[0].Rows[0]["Stat"]).Equals("Ok"))
                {
                    ResetFormFields(keepDate: true);
                    LoadSavedTasks();
                    string okMsg = "Daily task saved successfully!";
                    SuccessMsg(okMsg);
                    ShowModal(okMsg);
                }
                else
                {
                    string err = IsNullDataSet(ds) ? Convert.ToString(ds.Tables[0].Rows[0]["Msg"]) : "Failed to save task.";
                    WarningMsg(err);
                }
            }
        }
        catch (Exception ex)
        {
            ErrorMsg(ex);
        }
    }

    private void ShowModal(string message)
    {
        string safeJs = System.Web.HttpUtility.JavaScriptStringEncode(message);
        ScriptManager.RegisterStartupScript(this, this.GetType(), "showFactorySavePopup",
            "setTimeout(function(){ showSuccessPopup('" + safeJs + "'); }, 150);", true);
    }

    private void ResetFormFields(bool keepDate)
    {
        ViewState["EditTaskId"] = null;
        btnSave.Text = "Save Task";
        btnSave.CssClass = "btn btn-success px-4";
        btnCancelEdit.Visible = false;

        if (!keepDate)
        {
            txtTaskDate.Text = DateTime.Now.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
        }
        txtTaskTitle.Text = string.Empty;
        ddlShiftOrArea.SelectedIndex = 0;
        txtStartTime.Text = "09:30 AM";
        txtEndTime.Text = "05:30 PM";
        txtWorkingHours.Text = "8.00 Hrs";
        ddlTaskStatus.SelectedIndex = 0;
        txtTaskRemark.Text = string.Empty;
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        lblMsg.Text = string.Empty;
        ResetFormFields(keepDate: false);
        LoadSavedTasks();
    }

    protected void btnCancelEdit_Click(object sender, EventArgs e)
    {
        lblMsg.Text = string.Empty;
        ResetFormFields(keepDate: true);
    }

    protected void gvFactoryTasks_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            lblMsg.Text = string.Empty;
            string taskId = Convert.ToString(e.CommandArgument);
            string empId = Convert.ToString(ViewState["Emp_ID"]);

            if (e.CommandName == "EditTask")
            {
                DataSet dsOne = objdb.ByProcedure("USP_FactoryTaskEntry",
                    new string[] { "Flag", "TaskId" },
                    new string[] { "5", taskId }, "ds");

                if (IsNullDataSet(dsOne))
                {
                    DataRow r = dsOne.Tables[0].Rows[0];
                    ViewState["EditTaskId"] = taskId;

                    txtTaskDate.Text = Convert.ToString(r["TaskDate"]);
                    txtTaskTitle.Text = Convert.ToString(r["TaskTitle"]);

                    string shift = Convert.ToString(r["ShiftOrArea"]);
                    if (ddlShiftOrArea.Items.FindByValue(shift) != null)
                    {
                        ddlShiftOrArea.ClearSelection();
                        ddlShiftOrArea.SelectedValue = shift;
                    }

                    txtStartTime.Text = Convert.ToString(r["StartTime"]);
                    txtEndTime.Text = Convert.ToString(r["EndTime"]);
                    txtWorkingHours.Text = Convert.ToString(r["WorkingHours"]) + " Hrs";

                    string status = Convert.ToString(r["TaskStatus"]);
                    if (ddlTaskStatus.Items.FindByValue(status) != null)
                    {
                        ddlTaskStatus.ClearSelection();
                        ddlTaskStatus.SelectedValue = status;
                    }

                    txtTaskRemark.Text = Convert.ToString(r["TaskRemark"]).Replace("<br />", Environment.NewLine).Replace("<br/>", Environment.NewLine);

                    btnSave.Text = "Update Task";
                    btnSave.CssClass = "btn btn-warning px-4 text-dark fw-semibold";
                    btnCancelEdit.Visible = true;

                    LoadSavedTasks();
                }
            }
            else if (e.CommandName == "DeleteTask")
            {
                DataSet dsDel = objdb.ByProcedure("USP_FactoryTaskEntry",
                    new string[] { "Flag", "TaskId", "EmpId", "CreatedBy" },
                    new string[] { "4", taskId, empId, empId }, "ds");

                if (IsNullDataSet(dsDel) && Convert.ToString(dsDel.Tables[0].Rows[0]["Stat"]).Equals("Ok"))
                {
                    ResetFormFields(keepDate: true);
                    LoadSavedTasks();
                    SuccessMsg("Task deleted successfully.");
                }
                else
                {
                    string err = IsNullDataSet(dsDel) ? Convert.ToString(dsDel.Tables[0].Rows[0]["Msg"]) : "Delete failed.";
                    WarningMsg(err);
                }
            }
        }
        catch (Exception ex)
        {
            ErrorMsg(ex);
        }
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
        return string.Format("<span class='badge bg-secondary'>{0}</span>", s);
    }
}
