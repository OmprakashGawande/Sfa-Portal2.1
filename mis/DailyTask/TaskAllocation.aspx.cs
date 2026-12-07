using System;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class mis_DailyTask_TaskAllocation : System.Web.UI.Page
{
    APIProcedure objdb = new APIProcedure();
    CultureInfo cult = new CultureInfo("gu-IN", true);
    DataSet ds = new DataSet();
    private string taskAllocationId
    {
        get { return Convert.ToString(ViewState["TaskAllocationId"] ?? string.Empty); }
        set { ViewState["TaskAllocationId"] = value ?? string.Empty; }
    }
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
                Initials();
            }
        }
        catch (Exception)
        {
            Response.Redirect("~/mis/Login.aspx");
        }
    }

    private DataSet USP_TaskAllocation(string[] columns, string[] values)
    {
        ds = objdb.ByProcedure("USP_TaskAllocation", columns, values, "ds");
        return ds;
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
        lblMsg.Text = objdb.Alert("fa-check", "alert-success", "Thank You!", msg);
        return lblMsg.Text;
    }
    private string WarningMsg(string msg)
    {
        lblMsg.Text = objdb.Alert("fa-warning", "alert-warning", "Warning!", "Info :" + msg);
        return lblMsg.Text;
    }

    private void Clear()
    {
        ddlEmployee.ClearSelection();
        ddlProject.ClearSelection();
        ddlPriorityType.ClearSelection();
        ddlQA.ClearSelection();
        txtAllocationDate.Text = string.Empty;
        txtAllocationTime.Text = string.Empty;
        txtTaskName.Text = string.Empty;
        txtTaskDescription.Text = string.Empty;
        FillGridTakDetails();
        FillGridAlreadyAllocatedTask();
        btnSave.Text = "Save";
        chkQualityCheck.Checked = false;
    }

    private void Initials()
    {
        try
        {
            ViewState["Emp_ID"] = Session["Emp_ID"].ToString();

            FillEmployee();
            FillProject();
            FillGridTakDetails();
            FillPriorityType();
            FillQA();

            txtAllocationDate.Attributes.Add("readonly", "readonly");
            dvAllocatedRequirements.Visible = false;

            //fill breadcrumb.

            string currentPath = Request.Url.AbsolutePath.Substring(Request.Url.AbsolutePath.LastIndexOf("/") + 1);
            ((MainMaster)this.Master).GenerateBreadcrumb(currentPath);
        }
        catch (Exception ex)
        {
            ErrorMsg(ex);
        }
    }

    private void FillEmployee()
    {
        try
        {
            ddlEmployee.Items.Clear();

            string empId = ViewState["Emp_ID"].ToString();
            ds = USP_TaskAllocation(new string[] { "Flag", "EmpId" }, new string[] { "1", empId });
            if (IsNullDataSet(ds))
            {
                ddlEmployee.DataTextField = "Employee_Name";
                ddlEmployee.DataValueField = "Employee_Id";
                ddlEmployee.DataSource = ds.Tables[0];
                ddlEmployee.DataBind();
            }
            ddlEmployee.Items.Insert(0, new ListItem("Select", "0"));
        }
        catch (Exception ex)
        {
            ErrorMsg(ex);
        }
    }

    private void FillProject()
    {
        try
        {
            ddlProject.Items.Clear();
            ds = USP_TaskAllocation(new string[] { "Flag" }, new string[] { "2" });
            if (IsNullDataSet(ds))
            {
                ddlProject.DataTextField = "Project_Name";
                ddlProject.DataValueField = "Project_Id";
                ddlProject.DataSource = ds.Tables[0];
                ddlProject.DataBind();
            }
            ddlProject.Items.Insert(0, new ListItem("Select", "0"));
        }
        catch (Exception ex)
        {
            ErrorMsg(ex);
        }
    }

    private void FillPriorityType()
    {
        try
        {
            ddlPriorityType.Items.Clear();
            ds = USP_TaskAllocation(new string[] { "Flag" }, new string[] { "7" });
            if (IsNullDataSet(ds))
            {
                ddlPriorityType.DataTextField = "PriorityType";
                ddlPriorityType.DataValueField = "PriorityTypeId";
                ddlPriorityType.DataSource = ds.Tables[0];
                ddlPriorityType.DataBind();
            }
            ddlPriorityType.Items.Insert(0, new ListItem("Select", "0"));
        }
        catch (Exception ex)
        {
            ErrorMsg(ex);
        }
    }

    private void FillQA()
    {
        try
        {
            ddlQA.Items.Clear();
            ds = USP_TaskAllocation(new string[] { "Flag" }, new string[] { "8" });
            if (IsNullDataSet(ds))
            {
                ddlQA.DataTextField = "Emp_Name";
                ddlQA.DataValueField = "Emp_ID";
                ddlQA.DataSource = ds.Tables[0];
                ddlQA.DataBind();
            }
            ddlQA.Items.Insert(0, new ListItem("Select", "0"));
        }
        catch (Exception ex)
        {
            ErrorMsg(ex);
        }
    }

    private void FillGridTakDetails()
    {
        try
        {
            gvTaskDetails.DataSource = null;
            gvTaskDetails.DataBind();

            ds = USP_TaskAllocation(new string[] { "Flag", "EmployeeId" }, new string[] { "4", Convert.ToString(ViewState["Emp_ID"]) });
            if (IsNullDataSet(ds))
            {
                gvTaskDetails.DataSource = ds.Tables[0];
                gvTaskDetails.DataBind();
                Datatable();
            }
        }
        catch (Exception ex)
        {
            ErrorMsg(ex);
        }
    }

    private void FillGridAlreadyAllocatedTask()
    {
        try
        {
            dvAllocatedRequirements.Visible = false;
            gvAllocatedRequirements.DataSource = null;
            gvAllocatedRequirements.DataBind();
            string allocationDate = !string.IsNullOrWhiteSpace(txtAllocationDate.Text) ? Convert.ToDateTime(txtAllocationDate.Text, cult).ToString("yyyy/MM/dd") : DateTime.Now.ToString("yyyy/MM/dd");

            ds = USP_TaskAllocation(new string[] { "Flag", "CreatedBy", "EmployeeId", "AllocationDate" }, new string[] { "9", Convert.ToString(ViewState["Emp_ID"]), ddlEmployee.SelectedValue, allocationDate });
            if (IsNullDataSet(ds))
            {
                lblEmployeeName.Text = ddlEmployee.SelectedItem.Text;
                dvAllocatedRequirements.Visible = true;
                gvAllocatedRequirements.DataSource = ds.Tables[0];
                gvAllocatedRequirements.DataBind();
            }
        }
        catch (Exception ex)
        {
            ErrorMsg(ex);
        }
    }
    //protected void btnSave_Click(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        // =======================
    //        // 🚫 PAGE BLOCK CONDITION
    //        // =======================
    //        DateTime now = DateTime.Now;
    //        DateTime blockDate = new DateTime(2025, 12, 02);       // 02/12/2025
    //        DateTime blockCutoff = new DateTime(2025, 12, 02, 19, 0, 0); // 7:00 PM

    //        // If current date is 02/12/2025 AND time is after 7 PM

    //            //            {
    //            if (now.Date == blockDate.Date && now > blockCutoff)
    //            {
    //                WarningMsg("The page is closed after 02/12/2025 7:00 PM.");
    //                return;   // stop everything
    //            }
    //        // =======================



    //        if (Page.IsValid)
    //        {
    //            lblMsg.Text = string.Empty;
    //            string ErrorMsg = string.Empty;

    //            if (ddlEmployee.SelectedValue == "0") { ErrorMsg += "Please Select Employee Name.\\n"; }
    //            if (ddlProject.SelectedValue == "0") { ErrorMsg += "Please Select Project Name.\\n"; }
    //            if (ddlPriorityType.SelectedValue == "0") { ErrorMsg += "Please Select Priority.\\n"; }
    //            if (txtAllocationDate.Text == "") { ErrorMsg += "Please Select Allocation Date.\\n"; }
    //            if (txtAllocationTime.Text == "") { ErrorMsg += "Please Select Allocation Time.\\n"; }
    //            if (txtTaskName.Text == "") { ErrorMsg += "Please Enter Task Name.\\n"; }
    //            if (txtTaskDescription.Text == "") { ErrorMsg += "Please Enter Task Description.\\n"; }

    //            if (!string.IsNullOrEmpty(ErrorMsg))
    //            {
    //                ScriptManager.RegisterClientScriptBlock(Page, Page.GetType(),
    //                    "alertMessage", "alert(' \\n " + ErrorMsg + "')", true);
    //                return;
    //            }

    //            DateTime allocationDate = DateTime.ParseExact(txtAllocationDate.Text, "dd/MM/yyyy", cult);
    //            string allocationTime = txtAllocationTime.Text.Trim();

    //            string combinedDateTime = string.Format("{0:yyyy-MM-dd} {1}", allocationDate, allocationTime);
    //            DateTime allocationDateTime;
    //            if (!DateTime.TryParse(combinedDateTime, out allocationDateTime))
    //            {
    //                WarningMsg("Invalid Allocation Date or Time format.");
    //                return;
    //            }


    //            string flag = string.Empty;
    //            if (btnSave.Text.Equals("Save"))
    //            {
    //                taskAllocationId = string.Empty;
    //                flag = "3";
    //            }
    //            else if (btnSave.Text.Equals("Update"))
    //            {
    //                flag = "6";
    //            }

    //            if (string.IsNullOrEmpty(flag))
    //            {
    //                WarningMsg("Something went wrong, Please try after sometime.");
    //                return;
    //            }


    //            ds = USP_TaskAllocation(
    //                  new string[]
    //                  {
    //                  "Flag",
    //                  "AllocationId",
    //                  "EmployeeId",
    //                  "ProjectId",
    //                  "AllocationDate",
    //                  "AllocationTime",
    //                  "TaskName",
    //                  "TaskDescription",
    //                  "CreatedBy",
    //                  "CreatedByIp",
    //                  "PriorityTypeId",
    //                  "EmployeeId_QA"
    //                  },
    //                  new string[]
    //                  {
    //                  flag,
    //                  taskAllocationId,
    //                  ddlEmployee.SelectedValue,
    //                  ddlProject.SelectedValue,
    //                  allocationDate.ToString("yyyy/MM/dd"),
    //                  txtAllocationTime.Text,
    //                  txtTaskName.Text,
    //                  txtTaskDescription.Text.Trim().Replace(Environment.NewLine, "<br />"),
    //                  Convert.ToString(ViewState["Emp_ID"]),
    //                  objdb.GetLocalIPAddress(),
    //                  ddlPriorityType.SelectedValue,
    //                  ddlQA.SelectedValue
    //                  });

    //            if (IsNullDataSet(ds))
    //            {
    //                if (Convert.ToString(ds.Tables[0].Rows[0]["Stat"]).Equals("Ok"))
    //                {
    //                    SuccessMsg(Convert.ToString(ds.Tables[0].Rows[0]["Msg"]));
    //                    Clear();
    //                }
    //                else
    //                {
    //                    WarningMsg(Convert.ToString(ds.Tables[0].Rows[0]["Msg"]));
    //                }
    //            }
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        ErrorMsg(ex);
    //    }
    //}


    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            if (Page.IsValid)
            {
                lblMsg.Text = string.Empty;
                string ErrorMsg = string.Empty;

                if (ddlEmployee.SelectedValue == "0") { ErrorMsg += "Please Select Employee Name.\\n"; }
                if (ddlProject.SelectedValue == "0") { ErrorMsg += "Please Select Project Name.\\n"; }
                if (ddlPriorityType.SelectedValue == "0") { ErrorMsg += "Please Select Priority.\\n"; }
                if (txtAllocationDate.Text == "") { ErrorMsg += "Please Select Allocation Date.\\n"; }
                if (txtAllocationTime.Text == "") { ErrorMsg += "Please Select Allocation Time.\\n"; }
                if (txtTaskName.Text == "") { ErrorMsg += "Please Enter Task Name.\\n"; }
                if (txtTaskDescription.Text == "") { ErrorMsg += "Please Enter Task Description.\\n"; }

                if (!string.IsNullOrEmpty(ErrorMsg))
                {
                    ScriptManager.RegisterClientScriptBlock(Page, Page.GetType(), "alertMessage", "alert(' \\n " + ErrorMsg + "')", true);
                    return;
                }

                DateTime allocationDate = DateTime.ParseExact(txtAllocationDate.Text, "dd/MM/yyyy", cult);
                string allocationTime = txtAllocationTime.Text.Trim();

                string combinedDateTime = string.Format("{0:yyyy-MM-dd} {1}", allocationDate, allocationTime);
                DateTime allocationDateTime;
                if (!DateTime.TryParse(combinedDateTime, out allocationDateTime))
                {
                    WarningMsg("Invalid Allocation Date or Time format.");
                    return;
                }

                if (allocationDate.Date < DateTime.Today)
                {
                    WarningMsg("Past dates are not allowed for Task Allocation. Please select today or a future date.");
                    return;
                }

                TimeSpan parsedDuration;
                if (!TimeSpan.TryParse(allocationTime, out parsedDuration))
                {
                    WarningMsg("Invalid Requirement Duration format. Please select duration in HH:MM format.");
                    return;
                }

                int newTaskMinutes = (int)Math.Round(parsedDuration.TotalMinutes);
                if (newTaskMinutes <= 0 || newTaskMinutes > 480)
                {
                    WarningMsg("Requirement Duration must be between 00:06 and 08:00 hours.");
                    return;
                }

                //if (allocationDate.DayOfWeek == DayOfWeek.Saturday || allocationDate.DayOfWeek == DayOfWeek.Sunday)
                //{
                //    WarningMsg("Task allocation is not allowed on weekends (Saturday / Sunday).");
                //    return;
                //}



                string flag = string.Empty;
                if (btnSave.Text.Equals("Save"))
                {
                    taskAllocationId = string.Empty;
                    flag = "3";
                    DateTime now = DateTime.Now;


                    //DateTime today12PM = new DateTime(now.Year, now.Month, now.Day, 12, 0, 0);

                    // if (allocationDate.Date == now.Date && now > today12PM)
                    //{
                    //    WarningMsg("Task allocation is allowed only till 12:00 PM for the current date.");
                    //    return;
                    //}
                    
                }
                else if (btnSave.Text.Equals("Update"))
                {
                    flag = "6";
                }

                if (string.IsNullOrEmpty(flag))
                {
                    WarningMsg("Something went wrong, Please try after sometime.");
                    return;
                }

                // Enforce strict 8-hour (480 minutes) daily total allocation cap across all tasks for this employee & date
                int empIdInt;
                if (int.TryParse(ddlEmployee.SelectedValue, out empIdInt) && empIdInt > 0)
                {
                    long excludeAllocId = 0;
                    if (flag == "6")
                    {
                        long.TryParse(taskAllocationId, out excludeAllocId);
                    }

                    string limitCheckSql = string.Format(
                        "SELECT ISNULL(SUM(DATEDIFF(MINUTE, '00:00:00', AllocationTime)), 0) AS TotalAllocatedMinutes " +
                        "FROM TrnTaskAllocation WHERE EmployeeId = {0} AND AllocationDate = '{1}' AND IsActive = 1{2}",
                        empIdInt,
                        allocationDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                        excludeAllocId > 0 ? (" AND AllocationId <> " + excludeAllocId) : string.Empty);

                    DataSet dsLimitCheck = objdb.ByDataSet(limitCheckSql);
                    if (IsNullDataSet(dsLimitCheck))
                    {
                        int alreadyAllocatedMinutes = Convert.ToInt32(dsLimitCheck.Tables[0].Rows[0]["TotalAllocatedMinutes"]);
                        if ((alreadyAllocatedMinutes + newTaskMinutes) > 480)
                        {
                            int allocHrs = alreadyAllocatedMinutes / 60;
                            int allocMins = alreadyAllocatedMinutes % 60;
                            int remMinutes = Math.Max(0, 480 - alreadyAllocatedMinutes);
                            int remHrs = remMinutes / 60;
                            int remMins = remMinutes % 60;
                            WarningMsg(string.Format(
                                "Total allocation for {0:dd/MM/yyyy} exceeds 8 hours (08:00). Already assigned: {1:00}:{2:00} hours. Remaining limit: {3:00}:{4:00} hours.",
                                allocationDate, allocHrs, allocMins, remHrs, remMins));
                            return;
                        }
                    }
                }

                ds = USP_TaskAllocation(
                      new string[]
                      {
                      "Flag",
                      "AllocationId",
                      "EmployeeId",
                      "ProjectId",
                      "AllocationDate",
                      "AllocationTime",
                      "TaskName",
                      "TaskDescription",
                      "CreatedBy",
                      "CreatedByIp",
                      "PriorityTypeId",
                      "EmployeeId_QA"
                      },
                      new string[]
                      {
                      flag,
                      taskAllocationId,
                      ddlEmployee.SelectedValue,
                      ddlProject.SelectedValue,
                      allocationDate.ToString("yyyy/MM/dd"),
                      txtAllocationTime.Text,
                      txtTaskName.Text,
                      txtTaskDescription.Text.Trim().Replace(Environment.NewLine, "<br />"),
                      Convert.ToString(ViewState["Emp_ID"]),
                      objdb.GetLocalIPAddress(),
                      ddlPriorityType.SelectedValue,
                      ddlQA.SelectedValue
                      });

                if (IsNullDataSet(ds))
                {
                    if (Convert.ToString(ds.Tables[0].Rows[0]["Stat"]).Equals("Ok"))
                    {
                        SuccessMsg(Convert.ToString(ds.Tables[0].Rows[0]["Msg"]));
                        Clear();
                    }
                    else
                    {
                        WarningMsg(Convert.ToString(ds.Tables[0].Rows[0]["Msg"]));
                    }
                }
            }
        }
        catch (Exception ex)
        {
            ErrorMsg(ex);
        }
    }


    protected void gvTaskDetails_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            lblMsg.Text = string.Empty;
            GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
            taskAllocationId = e.CommandArgument.ToString();

            if (e.CommandName == "RecordDelete")
            {
                DataSet ds = new DataSet();
                ds = USP_TaskAllocation(new string[] { "Flag", "EmployeeId", "AllocationId" }, new string[] { "5", Convert.ToString(ViewState["Emp_ID"]), taskAllocationId });
                if (IsNullDataSet(ds))
                {
                    if (Convert.ToString(ds.Tables[0].Rows[0]["Stat"]).Equals("Ok"))
                    {
                        SuccessMsg(Convert.ToString(ds.Tables[0].Rows[0]["Msg"]));
                        Clear();
                    }
                    else
                    {
                        WarningMsg(Convert.ToString(ds.Tables[0].Rows[0]["Msg"]));
                    }
                }
            }
            else if (e.CommandName == "RecordEdit")
            {
                Label lblEmp_ID = (Label)row.FindControl("lblEmp_ID");
                Label lblProject_ID = (Label)row.FindControl("lblProject_ID");
                Label lblAllocationDate = (Label)row.FindControl("lblAllocationDate");
                Label lblTaskDuration = (Label)row.FindControl("lblAllocationTime");
                Label lblTaskName = (Label)row.FindControl("lblTaskName");
                Label lblTaskDescription = (Label)row.FindControl("lblTaskDescription");
                Label lblPriorityTypeId = (Label)row.FindControl("lblPriorityTypeId");
                Label lblEmployeeId_QA = (Label)row.FindControl("lblEmployeeId_QA");

                if (lblEmp_ID != null && ddlEmployee.Items.FindByValue(lblEmp_ID.Text) != null)
                {
                    ddlEmployee.ClearSelection();
                    ddlEmployee.Items.FindByValue(lblEmp_ID.Text).Selected = true;
                }
                if (lblProject_ID != null && ddlProject.Items.FindByValue(lblProject_ID.Text) != null)
                {
                    ddlProject.ClearSelection();
                    ddlProject.Items.FindByValue(lblProject_ID.Text).Selected = true;
                }
                if (lblPriorityTypeId != null && ddlPriorityType.Items.FindByValue(lblPriorityTypeId.Text) != null)
                {
                    ddlPriorityType.ClearSelection();
                    ddlPriorityType.Items.FindByValue(lblPriorityTypeId.Text).Selected = true;
                }
                if (lblEmployeeId_QA != null && ddlQA.Items.FindByValue(lblEmployeeId_QA.Text) != null)
                {
                    ddlQA.ClearSelection();
                    ddlQA.Items.FindByValue(lblEmployeeId_QA.Text).Selected = true;
                }
                if (lblAllocationDate != null)
                    txtAllocationDate.Text = lblAllocationDate.Text;

                if (lblTaskDuration != null)
                    txtAllocationTime.Text = lblTaskDuration.Text;

                if (lblTaskName != null)
                    txtTaskName.Text = lblTaskName.Text;

                if (lblTaskDescription != null)
                    txtTaskDescription.Text = lblTaskDescription.Text.Replace("<br />", Environment.NewLine);


                Datatable();
                btnSave.Text = "Update";
            }
        }
        catch (Exception ex)
        {
            ErrorMsg(ex);
        }

    }

    protected void ddlEmployee_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddlProject.ClearSelection();
        ddlPriorityType.ClearSelection();
        ddlQA.ClearSelection();
        txtAllocationDate.Text = string.Empty;
        txtAllocationTime.Text = string.Empty;
        txtTaskName.Text = string.Empty;
        txtTaskDescription.Text = string.Empty;
        taskAllocationId = string.Empty;
        btnSave.Text = "Save";
        FillGridAlreadyAllocatedTask();
        lblMsg.Text = string.Empty;
        Datatable();
    }

    protected void Datatable()
    {
        if (gvTaskDetails.Rows.Count > 0)
        {
            gvTaskDetails.HeaderRow.TableSection = TableRowSection.TableHeader;
            gvTaskDetails.UseAccessibleHeader = true;
        }
    }
}