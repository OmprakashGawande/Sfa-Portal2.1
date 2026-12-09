using System;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class mis_DailyTask_TaskAllocationEntry : System.Web.UI.Page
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

                txtStartDate.Text = DateTime.Now.ToString("dd/MM/yyyy", cult);
                txtEndDate.Text = DateTime.Now.ToString("dd/MM/yyyy", cult);
                txtStartTime.Text = "09:30 AM";
                txtEndTime.Text = "05:30 PM";
                txtWorkingHours.Text = "08:00 Hrs";

                FillProject();
                FillRequirementPoint(false);
                FillPriority();
                FillAllocated(false);
                InitializeTasksTable();
                LoadSavedHistory();

                // Breadcrumb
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

    private DataSet USP_TaskAllocation(string[] columns, string[] values)
    {
        ds = objdb.ByProcedure("USP_TaskAllocation", columns, values, "ds");
        return ds;
    }

    private DataSet USP_TaskAllocationEntry(string[] columns, string[] values)
    {
        ds = objdb.ByProcedure("USP_TaskAllocationEntry", columns, values, "ds");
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
        lblMsg.Text = objdb.Alert("fa-check", "alert-success", "Success!", msg);
        return lblMsg.Text;
    }

    private string WarningMsg(string msg)
    {
        lblMsg.Text = objdb.Alert("fa-warning", "alert-warning", "Warning! ", msg);
        return lblMsg.Text;
    }

    private bool IsOnSpotSelected()
    {
        string prioText = ddlPriority.SelectedItem != null ? ddlPriority.SelectedItem.Text.Trim() : "";
        string prioVal = ddlPriority.SelectedValue;
        return (prioVal == "4" || prioText.IndexOf("On-Spot", StringComparison.OrdinalIgnoreCase) >= 0);
    }

    private void FillProject(bool isOnSpot = false)
    {
        try
        {
            ddlProject.Items.Clear();
            string currentEmpId = Convert.ToString(ViewState["Emp_ID"]);

            // Get projects
            DataSet dsProj = null;
            if (isOnSpot)
            {
                // When 'On-Spot Allotment' is selected, show ALL active projects
                dsProj = USP_TaskAllocation(new string[] { "Flag" }, new string[] { "2" });
            }
            else
            {
                // Get projects having at least one unfilled allocated task for this employee
                if (!string.IsNullOrEmpty(currentEmpId))
                {
                    dsProj = USP_TaskAllocationEntry(new string[] { "Flag", "EmpId", "CreatedBy" }, new string[] { "8", currentEmpId, currentEmpId });
                }
            }

            // Exclude a regular project ONLY when ALL of its unfilled requirement points are already staged
            if (!isOnSpot && ViewState["EditTaskEntryId"] == null && IsNullDataSet(dsProj))
            {
                DataTable dtStaged = ViewState["TasksTable"] as DataTable;
                if (dtStaged != null && dtStaged.Rows.Count > 0)
                {
                    System.Collections.Generic.HashSet<string> stagedAllocIds = new System.Collections.Generic.HashSet<string>();
                    foreach (DataRow sRow in dtStaged.Rows)
                    {
                        string allocId = dtStaged.Columns.Contains("AllocationId") ? Convert.ToString(sRow["AllocationId"]).Trim() : "0";
                        if (!string.IsNullOrEmpty(allocId) && allocId != "0")
                        {
                            stagedAllocIds.Add(allocId);
                        }
                    }

                    DataSet dsAllReq = USP_TaskAllocationEntry(new string[] { "Flag", "EmpId", "CreatedBy", "ProjectId" }, new string[] { "15", currentEmpId, currentEmpId, "0" });
                    System.Collections.Generic.Dictionary<string, int> remainingByProject = new System.Collections.Generic.Dictionary<string, int>();
                    if (IsNullDataSet(dsAllReq))
                    {
                        DataSet dsWithProj = objdb.ByDataSet(
                            "SELECT ta.AllocationId, ta.ProjectId FROM TrnTaskAllocation ta WHERE ta.EmployeeId = " + Convert.ToInt32(currentEmpId) +
                            " AND ta.IsActive = 1 AND (CAST(ta.AllocationDate AS DATE) = CAST(GETDATE() AS DATE) OR CAST(ta.CreatedOn AS DATE) = CAST(GETDATE() AS DATE))");
                        System.Collections.Generic.Dictionary<string, string> allocToProj = new System.Collections.Generic.Dictionary<string, string>();
                        if (IsNullDataSet(dsWithProj))
                        {
                            foreach (DataRow apRow in dsWithProj.Tables[0].Rows)
                            {
                                allocToProj[Convert.ToString(apRow["AllocationId"])] = Convert.ToString(apRow["ProjectId"]);
                            }
                        }

                        foreach (DataRow reqRow in dsAllReq.Tables[0].Rows)
                        {
                            string aId = Convert.ToString(reqRow["AllocationId"]).Trim();
                            if (!stagedAllocIds.Contains(aId) && allocToProj.ContainsKey(aId))
                            {
                                string pKey = allocToProj[aId];
                                if (!remainingByProject.ContainsKey(pKey)) remainingByProject[pKey] = 0;
                                remainingByProject[pKey]++;
                            }
                        }
                    }

                    for (int i = dsProj.Tables[0].Rows.Count - 1; i >= 0; i--)
                    {
                        string pId = dsProj.Tables[0].Rows[i]["Project_Id"].ToString();
                        int remCount = remainingByProject.ContainsKey(pId) ? remainingByProject[pId] : 0;
                        if (remCount <= 0)
                        {
                            dsProj.Tables[0].Rows.RemoveAt(i);
                        }
                    }
                }
            }

            if (IsNullDataSet(dsProj))
            {
                ddlProject.DataTextField = "Project_Name";
                ddlProject.DataValueField = "Project_Id";
                ddlProject.DataSource = dsProj.Tables[0];
                ddlProject.DataBind();
                ddlProject.Items.Insert(0, new ListItem("Select Project", "0"));

                // If not on-spot and only 1 project is allocated, auto-select it
                if (!isOnSpot && dsProj.Tables[0].Rows.Count == 1)
                {
                    ddlProject.SelectedIndex = 1;
                }
                else
                {
                    ddlProject.SelectedIndex = 0;
                }
            }
            else
            {
                ddlProject.Items.Insert(0, new ListItem("No Project Allocated", "0"));
            }
        }
        catch (Exception ex)
        {
            ErrorMsg(ex);
        }
    }

    private void FillRequirementPoint(bool isOnSpot = false, string forceIncludeAllocId = null, string forceIncludeText = null)
    {
        try
        {
            ddlRequirementPoint.Items.Clear();
            reqPointStar.Visible = !isOnSpot;

            string currentEmpId = Convert.ToString(ViewState["Emp_ID"]);
            string selectedProjId = ddlProject.SelectedValue;
            System.Collections.Generic.Dictionary<string, string> reqNameMap = new System.Collections.Generic.Dictionary<string, string>();

            if (isOnSpot)
            {
                // Not mandatory for On-Spot tasks; still allow optional selection if any exist
                ddlRequirementPoint.Items.Insert(0, new ListItem("Optional (On-Spot)", "0"));
                if (!string.IsNullOrEmpty(selectedProjId) && selectedProjId != "0" && !string.IsNullOrEmpty(currentEmpId))
                {
                    DataSet dsReqOpt = USP_TaskAllocationEntry(new string[] { "Flag", "EmpId", "CreatedBy", "ProjectId" }, new string[] { "15", currentEmpId, currentEmpId, selectedProjId });
                    if (IsNullDataSet(dsReqOpt))
                    {
                        foreach (DataRow r in dsReqOpt.Tables[0].Rows)
                        {
                            string aId = Convert.ToString(r["AllocationId"]);
                            string reqName = Convert.ToString(r["RequirementPoint"]);
                            string disp = Convert.ToString(r["DisplayText"]);
                            reqNameMap[aId] = reqName;
                            ddlRequirementPoint.Items.Add(new ListItem(disp, aId));
                        }
                    }
                }
                ViewState["ReqPointNames"] = reqNameMap;
                return;
            }

            if (string.IsNullOrEmpty(selectedProjId) || selectedProjId == "0" || string.IsNullOrEmpty(currentEmpId))
            {
                ddlRequirementPoint.Items.Insert(0, new ListItem("Select Requirement Point", "0"));
                ViewState["ReqPointNames"] = reqNameMap;
                return;
            }

            DataSet dsReq = USP_TaskAllocationEntry(new string[] { "Flag", "EmpId", "CreatedBy", "ProjectId" }, new string[] { "15", currentEmpId, currentEmpId, selectedProjId });

            System.Collections.Generic.HashSet<string> stagedAllocIds = new System.Collections.Generic.HashSet<string>();
            if (ViewState["EditTaskEntryId"] == null)
            {
                DataTable dtStaged = ViewState["TasksTable"] as DataTable;
                if (dtStaged != null && dtStaged.Rows.Count > 0 && dtStaged.Columns.Contains("AllocationId"))
                {
                    foreach (DataRow sRow in dtStaged.Rows)
                    {
                        string sa = Convert.ToString(sRow["AllocationId"]).Trim();
                        if (!string.IsNullOrEmpty(sa) && sa != "0")
                        {
                            stagedAllocIds.Add(sa);
                        }
                    }
                }
            }

            int addedCount = 0;
            if (IsNullDataSet(dsReq))
            {
                foreach (DataRow r in dsReq.Tables[0].Rows)
                {
                    string aId = Convert.ToString(r["AllocationId"]).Trim();
                    if (stagedAllocIds.Contains(aId) && aId != forceIncludeAllocId)
                    {
                        continue;
                    }
                    string reqName = Convert.ToString(r["RequirementPoint"]);
                    string disp = Convert.ToString(r["DisplayText"]);
                    reqNameMap[aId] = reqName;
                    ddlRequirementPoint.Items.Add(new ListItem(disp, aId));
                    addedCount++;
                }
            }

            if (!string.IsNullOrEmpty(forceIncludeAllocId) && forceIncludeAllocId != "0" && ddlRequirementPoint.Items.FindByValue(forceIncludeAllocId) == null)
            {
                string fText = !string.IsNullOrWhiteSpace(forceIncludeText) ? forceIncludeText : ("Requirement #" + forceIncludeAllocId);
                reqNameMap[forceIncludeAllocId] = fText;
                ddlRequirementPoint.Items.Add(new ListItem(fText, forceIncludeAllocId));
                addedCount++;
            }

            ViewState["ReqPointNames"] = reqNameMap;

            if (addedCount > 0)
            {
                ddlRequirementPoint.Items.Insert(0, new ListItem("Select Requirement Point", "0"));
                if (addedCount == 1)
                {
                    ddlRequirementPoint.SelectedIndex = 1;
                }
                else
                {
                    ddlRequirementPoint.SelectedIndex = 0;
                }
            }
            else
            {
                ddlRequirementPoint.Items.Insert(0, new ListItem("No Requirement Point Allocated", "0"));
            }
        }
        catch (Exception ex)
        {
            ErrorMsg(ex);
        }
    }

    protected void ddlProject_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            bool isOnSpot = IsOnSpotSelected();
            FillRequirementPoint(isOnSpot);
            FillAllocated(isOnSpot);
        }
        catch (Exception ex)
        {
            ErrorMsg(ex);
        }
    }

    protected void ddlRequirementPoint_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            bool isOnSpot = IsOnSpotSelected();
            FillAllocated(isOnSpot);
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
            ds = USP_TaskAllocation(new string[] { "Flag" }, new string[] { "7" });
            if (IsNullDataSet(ds))
            {
                ddlPriority.Items.Clear();
                ddlPriority.DataTextField = "PriorityType";
                ddlPriority.DataValueField = "PriorityTypeId";
                ddlPriority.DataSource = ds.Tables[0];
                ddlPriority.DataBind();
                ddlPriority.Items.Insert(0, new ListItem("Select Priority", "0"));
            }
        }
        catch
        {
            // Keep default items if DB fetch fails
        }
    }

    private void FillAllocated(bool isOnSpot = false)
    {
        try
        {
            ddlAllocated.Items.Clear();
            string currentEmpId = Convert.ToString(ViewState["Emp_ID"]);

            DataSet dsAlloc = null;
            if (isOnSpot)
            {
                // User Requirement: When 'On-Spot Allotment' is selected, show ALL Project Managers!
                dsAlloc = USP_TaskAllocationEntry(new string[] { "Flag" }, new string[] { "6" });
            }
            else
            {
                // PMs from unfilled tasks allocated to employee for current date
                string selectedProjId = ddlProject.SelectedValue;
                string selectedAllocId = ddlRequirementPoint.SelectedValue;
                if (!string.IsNullOrEmpty(selectedAllocId) && selectedAllocId != "0" && !string.IsNullOrEmpty(selectedProjId) && selectedProjId != "0")
                {
                    dsAlloc = USP_TaskAllocationEntry(new string[] { "Flag", "EmpId", "CreatedBy", "ProjectId", "AllocationId" }, new string[] { "5", currentEmpId, currentEmpId, selectedProjId, selectedAllocId });
                }
                else if (!string.IsNullOrEmpty(selectedProjId) && selectedProjId != "0")
                {
                    dsAlloc = USP_TaskAllocationEntry(new string[] { "Flag", "EmpId", "CreatedBy", "ProjectId" }, new string[] { "5", currentEmpId, currentEmpId, selectedProjId });
                }
                else
                {
                    dsAlloc = USP_TaskAllocationEntry(new string[] { "Flag", "EmpId", "CreatedBy" }, new string[] { "5", currentEmpId, currentEmpId });
                }
            }

            // If not on spot, exclude managers if no projects remain in ddlProject
            if (!isOnSpot && IsNullDataSet(dsAlloc))
            {
                bool hasAvailableProjects = false;
                foreach (ListItem item in ddlProject.Items)
                {
                    if (item.Value != "0")
                    {
                        hasAvailableProjects = true;
                        break;
                    }
                }
                if (!hasAvailableProjects)
                {
                    dsAlloc.Tables[0].Rows.Clear();
                }
            }

            if (IsNullDataSet(dsAlloc))
            {
                ddlAllocated.DataTextField = "Emp_Name";
                ddlAllocated.DataValueField = "Emp_ID";
                ddlAllocated.DataSource = dsAlloc.Tables[0];
                ddlAllocated.DataBind();
                ddlAllocated.Items.Insert(0, new ListItem("Select Assignee", "0"));

                // If not on-spot and exactly 1 manager available, auto-select
                if (!isOnSpot && dsAlloc.Tables[0].Rows.Count == 1)
                {
                    ddlAllocated.SelectedIndex = 1;
                }
                else
                {
                    ddlAllocated.SelectedIndex = 0;
                }
            }
            else
            {
                ddlAllocated.Items.Insert(0, new ListItem("No Project Manager Assigned", "0"));
            }
        }
        catch (Exception ex)
        {
            ErrorMsg(ex);
        }
    }

    protected void ddlPriority_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string selectedPriorityText = ddlPriority.SelectedItem != null ? ddlPriority.SelectedItem.Text.Trim() : "";
            string selectedPriorityVal = ddlPriority.SelectedValue;

            bool isOnSpot = (selectedPriorityVal == "4" || selectedPriorityText.IndexOf("On-Spot", StringComparison.OrdinalIgnoreCase) >= 0);
            bool isHigh = (selectedPriorityVal == "1" || selectedPriorityText.IndexOf("High", StringComparison.OrdinalIgnoreCase) >= 0);

            string prevProj = ddlProject.SelectedValue;
            FillProject(isOnSpot);
            if (!string.IsNullOrEmpty(prevProj) && ddlProject.Items.FindByValue(prevProj) != null)
            {
                ddlProject.SelectedValue = prevProj;
            }

            string prevReq = ddlRequirementPoint.SelectedValue;
            FillRequirementPoint(isOnSpot);
            if (!string.IsNullOrEmpty(prevReq) && ddlRequirementPoint.Items.FindByValue(prevReq) != null)
            {
                ddlRequirementPoint.SelectedValue = prevReq;
            }

            string prevAllocated = ddlAllocated.SelectedValue;
            FillAllocated(isOnSpot);
            if (!string.IsNullOrEmpty(prevAllocated) && ddlAllocated.Items.FindByValue(prevAllocated) != null)
            {
                ddlAllocated.SelectedValue = prevAllocated;
            }

            // High priority text red formatting
            if (isHigh)
            {
                txtRemark.Attributes["style"] = "color: #dc3545 !important; font-weight: 600 !important; border-color: #dc3545 !important;";
                if (!txtRemark.CssClass.Contains("text-high-priority"))
                {
                    txtRemark.CssClass = (txtRemark.CssClass + " text-high-priority").Trim();
                }
            }
            else
            {
                txtRemark.Attributes.Remove("style");
                txtRemark.CssClass = txtRemark.CssClass.Replace("text-high-priority", "").Trim();
            }

            ScriptManager.RegisterStartupScript(this, this.GetType(), "UpdateColor", "if(typeof updateActivityColor === 'function'){ updateActivityColor(); }", true);
        }
        catch (Exception ex)
        {
            ErrorMsg(ex);
        }
    }

    private void InitializeTasksTable()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("Id", typeof(int));
        dt.Columns.Add("ProjectId", typeof(string));
        dt.Columns.Add("ProjectName", typeof(string));
        dt.Columns.Add("AllocationId", typeof(string));
        dt.Columns.Add("RequirementPoint", typeof(string));
        dt.Columns.Add("StartDate", typeof(string));
        dt.Columns.Add("StartTime", typeof(string));
        dt.Columns.Add("Allocated", typeof(string));
        dt.Columns.Add("PriorityId", typeof(string));
        dt.Columns.Add("Priority", typeof(string));
        dt.Columns.Add("TicketType", typeof(string));
        dt.Columns.Add("EndDate", typeof(string));
        dt.Columns.Add("EndTime", typeof(string));
        dt.Columns.Add("WorkingHours", typeof(string));
        dt.Columns.Add("TaskStatus", typeof(string));
        dt.Columns.Add("Remark", typeof(string));
        dt.Columns.Add("IsSameDay", typeof(bool));

        ViewState["TasksTable"] = dt;
        BindStagedGrid();
    }

    private void BindStagedGrid()
    {
        DataTable dt = ViewState["TasksTable"] as DataTable;
        gvAddedTasks.DataSource = dt;
        gvAddedTasks.DataBind();

        if (dt != null)
        {
            lblAddedCount.Text = dt.Rows.Count.ToString();
            int totalMinutes = 0;
            foreach (DataRow row in dt.Rows)
            {
                totalMinutes += ParseWorkingMinutes(row["WorkingHours"]);
            }
            lblTotalStagedHours.Text = FormatMinutesToHHMM(totalMinutes);
        }
        else
        {
            lblAddedCount.Text = "0";
            lblTotalStagedHours.Text = "00:00";
        }
    }

    private void LoadSavedHistory()
    {
        try
        {
            gvSavedHistory.DataSource = null;
            gvSavedHistory.DataBind();
            pnlSavedHistory.Visible = false;

            string currentEmpId = Convert.ToString(ViewState["Emp_ID"]);
            string todayStr = DateTime.Now.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

            DataSet dsHistory = USP_TaskAllocationEntry(
                new string[] { "Flag", "CreatedBy", "FromDate" },
                new string[] { "2", currentEmpId, todayStr }
            );

            DataTable dtFiltered = null;
            if (IsNullDataSet(dsHistory))
            {
                DataTable dtSource = dsHistory.Tables[0];
                dtFiltered = dtSource.Clone();

                DateTime today = DateTime.Today;
                foreach (DataRow row in dtSource.Rows)
                {
                    bool isToday = false;
                    DateTime dtCreated, dtStart;

                    if (row.Table.Columns.Contains("CreatedOn") && row["CreatedOn"] != DBNull.Value && DateTime.TryParse(row["CreatedOn"].ToString(), out dtCreated))
                    {
                        if (dtCreated.Date == today) isToday = true;
                    }

                    if (!isToday && row.Table.Columns.Contains("StartDate") && row["StartDate"] != DBNull.Value)
                    {
                        string sDate = row["StartDate"].ToString().Trim();
                        string[] formats = new string[] { "dd/MM/yyyy", "dd-MM-yyyy", "yyyy-MM-dd", "d/M/yyyy", "d-M-yyyy" };
                        if (DateTime.TryParseExact(sDate, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out dtStart) ||
                            DateTime.TryParse(sDate, CultureInfo.InvariantCulture, DateTimeStyles.None, out dtStart))
                        {
                            if (dtStart.Date == today) isToday = true;
                        }
                    }

                    if (isToday)
                    {
                        dtFiltered.ImportRow(row);
                    }
                }
            }

            if (dtFiltered != null && dtFiltered.Rows.Count > 0)
            {
                pnlSavedHistory.Visible = true;
                gvSavedHistory.DataSource = dtFiltered;
                gvSavedHistory.DataBind();

                if (gvSavedHistory.Rows.Count > 0)
                {
                    gvSavedHistory.HeaderRow.TableSection = TableRowSection.TableHeader;
                    gvSavedHistory.UseAccessibleHeader = true;
                }
            }
            else
            {
                pnlSavedHistory.Visible = false;
                gvSavedHistory.DataSource = null;
                gvSavedHistory.DataBind();
            }
        }
        catch
        {
            // Table/proc may not be created yet in DB
        }
    }

    protected void btnAddRow_Click(object sender, EventArgs e)
    {
        try
        {
            lblMsg.Text = string.Empty;

            bool curIsOnSpot = IsOnSpotSelected();

            // 1. Validation for Required Fields
            if (ddlProject.SelectedValue == "0" || string.IsNullOrEmpty(ddlProject.SelectedValue))
            {
                WarningMsg("Please select Project Name.");
                return;
            }
            if (!curIsOnSpot && (string.IsNullOrEmpty(ddlRequirementPoint.SelectedValue) || ddlRequirementPoint.SelectedValue == "0"))
            {
                WarningMsg("Please select Requirement Point (or choose On-Spot Allotment priority if task was not allocated).");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtStartDate.Text))
            {
                WarningMsg("Please select Start Date.");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtStartTime.Text))
            {
                WarningMsg("Please select Start Time.");
                return;
            }
            if (ddlAllocated.SelectedValue == "0" || string.IsNullOrEmpty(ddlAllocated.SelectedValue))
            {
                WarningMsg("Please select Allocated / Assignee (Project Manager).");
                return;
            }
            if (ddlPriority.SelectedValue == "0" || string.IsNullOrEmpty(ddlPriority.SelectedValue))
            {
                WarningMsg("Please select Priority.");
                return;
            }
            if (ddlTicketType.SelectedValue == "0" || string.IsNullOrEmpty(ddlTicketType.SelectedValue))
            {
                WarningMsg("Please select Ticket Type.");
                return;
            }
            if (ddlStatus.SelectedValue == "0" || string.IsNullOrEmpty(ddlStatus.SelectedValue))
            {
                WarningMsg("Please select Status (Complete, Partially Complete, or Pending).");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtRemark.Text))
            {
                WarningMsg("Please enter Remark / Task Details.");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtEndDate.Text))
            {
                WarningMsg("Please select End Date.");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtEndTime.Text))
            {
                WarningMsg("Please select End Time.");
                return;
            }

            // 2. Parse Dates and Times
            DateTime startDateTime, endDateTime;
            string startCombined = txtStartDate.Text.Trim() + " " + txtStartTime.Text.Trim();
            string endCombined = txtEndDate.Text.Trim() + " " + txtEndTime.Text.Trim();

            string[] formats = new string[] { 
                "dd/MM/yyyy hh:mm tt", "d/M/yyyy hh:mm tt", "dd/MM/yyyy h:mm tt", "d/M/yyyy h:mm tt",
                "dd/MM/yyyy hh:mm:ss tt", "d/M/yyyy hh:mm:ss tt",
                "dd/MM/yyyy HH:mm", "d/M/yyyy HH:mm", "dd/MM/yyyy H:mm", "d/M/yyyy H:mm"
            };

            bool startParsed = DateTime.TryParseExact(startCombined, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out startDateTime) ||
                               DateTime.TryParse(startCombined, CultureInfo.InvariantCulture, DateTimeStyles.None, out startDateTime) ||
                               DateTime.TryParse(startCombined, cult, DateTimeStyles.None, out startDateTime);

            bool endParsed = DateTime.TryParseExact(endCombined, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out endDateTime) ||
                             DateTime.TryParse(endCombined, CultureInfo.InvariantCulture, DateTimeStyles.None, out endDateTime) ||
                             DateTime.TryParse(endCombined, cult, DateTimeStyles.None, out endDateTime);

            if (!startParsed || !endParsed)
            {
                WarningMsg("Invalid Date or Time format. Please select valid dates and times.");
                return;
            }

            DateTime todayDate = DateTime.Now.Date;
            if (startDateTime.Date > todayDate || endDateTime.Date > todayDate)
            {
                WarningMsg(string.Format("Future date task entry is not allowed. Please select today's date ({0:dd/MM/yyyy}) or an earlier date.", todayDate));
                return;
            }

            if (endDateTime <= startDateTime)
            {
                WarningMsg("End Date & Time must be greater than Start Date & Time.");
                return;
            }

            // 3. Calculate Working Hours (in exact minutes -> HH:MM)
            TimeSpan duration = endDateTime - startDateTime;
            int currentTaskMinutes = (int)Math.Round(duration.TotalMinutes);
            if (currentTaskMinutes <= 0)
            {
                WarningMsg("Task duration must be at least 1 minute.");
                return;
            }
            string currentTaskHoursFormatted = FormatMinutesToHHMM(currentTaskMinutes);
            bool isSameDay = (startDateTime.Date == endDateTime.Date);

            // 4. Check Strict 8-Hour (480 Minutes) Rule for Same-Day Allocations
            if (isSameDay && currentTaskMinutes > 480)
            {
                WarningMsg(string.Format("Task duration ({0} Hrs) exceeds the maximum 08:00 Hours daily limit.", currentTaskHoursFormatted));
                return;
            }

            string selectedAllocId = !string.IsNullOrEmpty(ddlRequirementPoint.SelectedValue) ? ddlRequirementPoint.SelectedValue : "0";
            string selectedReqPointName = "-";
            if (selectedAllocId != "0")
            {
                System.Collections.Generic.Dictionary<string, string> reqMap = ViewState["ReqPointNames"] as System.Collections.Generic.Dictionary<string, string>;
                if (reqMap != null && reqMap.ContainsKey(selectedAllocId))
                {
                    selectedReqPointName = reqMap[selectedAllocId];
                }
                else if (ddlRequirementPoint.SelectedItem != null)
                {
                    selectedReqPointName = System.Text.RegularExpressions.Regex.Replace(ddlRequirementPoint.SelectedItem.Text, @"\s*\(\d{2}:\d{2}\s+Hrs\)$", "").Trim();
                }
            }
            else if (curIsOnSpot)
            {
                selectedReqPointName = "On-Spot";
            }

            // If in Edit Mode, update the database record directly
            if (ViewState["EditTaskEntryId"] != null)
            {
                string editId = ViewState["EditTaskEntryId"].ToString();
                long editEntryNum = 0;
                long.TryParse(editId, out editEntryNum);

                if (isSameDay)
                {
                    int savedOtherMinutes = GetAlreadySavedMinutesOnDate(Convert.ToString(ViewState["Emp_ID"]), startDateTime.Date, editEntryNum);
                    int stagedOnEditDate = 0;
                    string editStartDateStr = startDateTime.ToString("dd/MM/yyyy");
                    DataTable dtStagedEdit = ViewState["TasksTable"] as DataTable;
                    if (dtStagedEdit != null && dtStagedEdit.Rows.Count > 0)
                    {
                        foreach (DataRow row in dtStagedEdit.Rows)
                        {
                            if (row["StartDate"].ToString() == editStartDateStr && Convert.ToBoolean(row["IsSameDay"]))
                            {
                                stagedOnEditDate += ParseWorkingMinutes(row["WorkingHours"]);
                            }
                        }
                    }

                    int combinedEditMinutes = savedOtherMinutes + stagedOnEditDate + currentTaskMinutes;
                    if (combinedEditMinutes > 480)
                    {
                        int remEditMinutes = Math.Max(0, 480 - (savedOtherMinutes + stagedOnEditDate));
                        WarningMsg(string.Format(
                            "Cannot update task! Total working hours on {0} cannot exceed 08:00 Hrs. (Other saved tasks: {1} Hrs + Staged: {2} Hrs + Edited Task: {3} Hrs = {4} Hrs; Remaining allowed: {5} Hrs)",
                            editStartDateStr,
                            FormatMinutesToHHMM(savedOtherMinutes),
                            FormatMinutesToHHMM(stagedOnEditDate),
                            currentTaskHoursFormatted,
                            FormatMinutesToHHMM(combinedEditMinutes),
                            FormatMinutesToHHMM(remEditMinutes)
                        ));
                        return;
                    }
                }

                ds = objdb.ByProcedure("USP_TaskAllocationEntry",
                    new string[] { 
                        "Flag", "TaskEntryId", "ProjectId", "ProjectName", "AllocationId", "RequirementPoint", "StartDate", "StartTime", 
                        "Allocated", "PriorityId", "Priority", "TicketType", 
                        "EndDate", "EndTime", "WorkingHours", "TaskStatus", 
                        "Remark"
                    },
                    new string[] { 
                        "9", 
                        editId,
                        ddlProject.SelectedValue,
                        ddlProject.SelectedItem.Text,
                        selectedAllocId,
                        selectedReqPointName,
                        startDateTime.ToString("dd/MM/yyyy"),
                        txtStartTime.Text.Trim(),
                        ddlAllocated.SelectedItem != null ? ddlAllocated.SelectedItem.Text : "",
                        ddlPriority.SelectedValue,
                        ddlPriority.SelectedItem != null ? ddlPriority.SelectedItem.Text : "",
                        ddlTicketType.SelectedValue,
                        endDateTime.ToString("dd/MM/yyyy"),
                        txtEndTime.Text.Trim(),
                        currentTaskHoursFormatted,
                        ddlStatus.SelectedValue,
                        txtRemark.Text.Trim().Replace(Environment.NewLine, "<br />")
                    }, "ds");

                if (IsNullDataSet(ds) && Convert.ToString(ds.Tables[0].Rows[0]["Stat"]).Equals("Ok"))
                {
                    string updatedProjectName = ddlProject.SelectedItem != null ? ddlProject.SelectedItem.Text : "";
                    ResetEditMode();
                    btnClearInput_Click(sender, e);
                    LoadSavedHistory();
                    SuccessMsg(string.Format("Task #{0} for '{1}' updated successfully!", editId, updatedProjectName));
                }
                else
                {
                    string errMsg = IsNullDataSet(ds) ? Convert.ToString(ds.Tables[0].Rows[0]["Msg"]) : "Failed to update record.";
                    WarningMsg("Update failed: " + errMsg);
                }
                return;
            }

            if (isSameDay)
            {
                string startDateString = startDateTime.ToString("dd/MM/yyyy");
                int savedMinutesOnDate = GetAlreadySavedMinutesOnDate(Convert.ToString(ViewState["Emp_ID"]), startDateTime.Date);
                int stagedMinutesOnDate = 0;

                DataTable dtCurrent = ViewState["TasksTable"] as DataTable;
                if (dtCurrent != null && dtCurrent.Rows.Count > 0)
                {
                    foreach (DataRow row in dtCurrent.Rows)
                    {
                        string rowStartDate = row["StartDate"].ToString();
                        bool rowIsSameDay = Convert.ToBoolean(row["IsSameDay"]);

                        if (rowStartDate == startDateString && rowIsSameDay)
                        {
                            stagedMinutesOnDate += ParseWorkingMinutes(row["WorkingHours"]);
                        }
                    }
                }

                int existingTotalMinutes = savedMinutesOnDate + stagedMinutesOnDate;
                if ((existingTotalMinutes + currentTaskMinutes) > 480)
                {
                    int remainingMinutes = Math.Max(0, 480 - existingTotalMinutes);
                    WarningMsg(string.Format(
                        "Cannot add task! Total working hours on {0} cannot exceed 08:00 Hrs. (Already saved: {1} Hrs + Added in list: {2} Hrs + New Task: {3} Hrs = {4} Hrs; Remaining allowed: {5} Hrs)",
                        startDateString,
                        FormatMinutesToHHMM(savedMinutesOnDate),
                        FormatMinutesToHHMM(stagedMinutesOnDate),
                        currentTaskHoursFormatted,
                        FormatMinutesToHHMM(existingTotalMinutes + currentTaskMinutes),
                        FormatMinutesToHHMM(remainingMinutes)
                    ));
                    return;
                }
            }

            // 5. Add Task into Staging Table
            DataTable dt = ViewState["TasksTable"] as DataTable;
            if (dt == null)
            {
                InitializeTasksTable();
                dt = ViewState["TasksTable"] as DataTable;
            }

            if (selectedAllocId != "0" && dt.Columns.Contains("AllocationId"))
            {
                foreach (DataRow exRow in dt.Rows)
                {
                    if (Convert.ToString(exRow["AllocationId"]) == selectedAllocId)
                    {
                        WarningMsg("This Requirement Point is already added to the list.");
                        return;
                    }
                }
            }

            DataRow newRow = dt.NewRow();
            newRow["Id"] = dt.Rows.Count + 1;
            newRow["ProjectId"] = ddlProject.SelectedValue;
            newRow["ProjectName"] = ddlProject.SelectedItem.Text;
            newRow["AllocationId"] = selectedAllocId;
            newRow["RequirementPoint"] = selectedReqPointName;
            newRow["StartDate"] = startDateTime.ToString("dd/MM/yyyy");
            newRow["StartTime"] = txtStartTime.Text.Trim();
            newRow["Allocated"] = ddlAllocated.SelectedItem != null ? ddlAllocated.SelectedItem.Text : "";
            newRow["PriorityId"] = ddlPriority.SelectedValue;
            newRow["Priority"] = ddlPriority.SelectedItem.Text;
            newRow["TicketType"] = ddlTicketType.SelectedValue;
            newRow["EndDate"] = endDateTime.ToString("dd/MM/yyyy");
            newRow["EndTime"] = txtEndTime.Text.Trim();
            newRow["WorkingHours"] = currentTaskHoursFormatted;
            newRow["TaskStatus"] = ddlStatus.SelectedValue;
            newRow["Remark"] = txtRemark.Text.Trim().Replace(Environment.NewLine, "<br />");
            newRow["IsSameDay"] = isSameDay;

            dt.Rows.Add(newRow);
            ViewState["TasksTable"] = dt;

            BindStagedGrid();
            SuccessMsg(string.Format("Task for '{0}' added to list successfully ({1} Hrs).", ddlProject.SelectedItem.Text, currentTaskHoursFormatted));

            // Refresh available projects, requirement points, and managers (stays visible until all project tasks are staged/filled)
            FillProject(curIsOnSpot);
            FillRequirementPoint(curIsOnSpot);
            FillAllocated(curIsOnSpot);

            // Reset specific fields for convenient next entry
            ddlTicketType.SelectedIndex = 0;
            ddlStatus.SelectedIndex = 0;
            txtRemark.Text = string.Empty;
            txtRemark.Attributes.Remove("style");
            txtRemark.CssClass = txtRemark.CssClass.Replace("text-high-priority", "").Trim();
            txtWorkingHours.Text = currentTaskHoursFormatted + " Hrs";
        }
        catch (Exception ex)
        {
            ErrorMsg(ex);
        }
    }

    protected void gvAddedTasks_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "RemoveTask")
            {
                int rowIndex = Convert.ToInt32(e.CommandArgument);
                DataTable dt = ViewState["TasksTable"] as DataTable;

                if (dt != null && rowIndex >= 0 && rowIndex < dt.Rows.Count)
                {
                    string projectName = dt.Rows[rowIndex]["ProjectName"].ToString();
                    string hoursFormatted = FormatWorkingHoursDisplay(dt.Rows[rowIndex]["WorkingHours"]);

                    string rmPriorityText = ddlPriority.SelectedItem != null ? ddlPriority.SelectedItem.Text.Trim() : "";
                    string rmPriorityVal = ddlPriority.SelectedValue;
                    bool rmIsOnSpot = (rmPriorityVal == "4" || rmPriorityText.IndexOf("On-Spot", StringComparison.OrdinalIgnoreCase) >= 0);

                    dt.Rows.RemoveAt(rowIndex);
                    ViewState["TasksTable"] = dt;
                    BindStagedGrid();
                    FillProject(rmIsOnSpot);
                    FillRequirementPoint(rmIsOnSpot);
                    FillAllocated(rmIsOnSpot);

                    SuccessMsg(string.Format("Removed task for '{0}' ({1} Hrs).", projectName, hoursFormatted));
                }
            }
        }
        catch (Exception ex)
        {
            ErrorMsg(ex);
        }
    }

    protected void btnFinalSave_Click(object sender, EventArgs e)
    {
        btnConfirmSave_Click(sender, e);
    }

    protected void btnConfirmSave_Click(object sender, EventArgs e)
    {
        try
        {
            DataTable dt = ViewState["TasksTable"] as DataTable;
            if (dt == null || dt.Rows.Count == 0)
            {
                WarningMsg("No tasks to save.");
                return;
            }

            // Re-validate future date & strict 08:00 Hrs (480 minutes) daily total across DB + staged rows before saving anything
            string currentEmpId = Convert.ToString(ViewState["Emp_ID"]);
            DateTime saveTodayDate = DateTime.Now.Date;
            System.Collections.Generic.Dictionary<string, int> stagedMinutesByDate = new System.Collections.Generic.Dictionary<string, int>();
            foreach (DataRow row in dt.Rows)
            {
                string rowSDate = Convert.ToString(row["StartDate"]).Trim();
                string rowEDate = Convert.ToString(row["EndDate"]).Trim();
                DateTime chkStart, chkEnd;
                string[] chkFormats = new string[] { "dd/MM/yyyy", "dd-MM-yyyy", "yyyy-MM-dd" };
                if ((DateTime.TryParseExact(rowSDate, chkFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out chkStart) && chkStart.Date > saveTodayDate) ||
                    (DateTime.TryParseExact(rowEDate, chkFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out chkEnd) && chkEnd.Date > saveTodayDate))
                {
                    WarningMsg(string.Format("Final Save blocked! Future date task entry ({0} - {1}) is not allowed.", rowSDate, rowEDate));
                    return;
                }

                if (row["IsSameDay"] != DBNull.Value && Convert.ToBoolean(row["IsSameDay"]))
                {
                    int mins = ParseWorkingMinutes(row["WorkingHours"]);
                    if (!stagedMinutesByDate.ContainsKey(rowSDate)) stagedMinutesByDate[rowSDate] = 0;
                    stagedMinutesByDate[rowSDate] += mins;
                }
            }
            foreach (System.Collections.Generic.KeyValuePair<string, int> kv in stagedMinutesByDate)
            {
                DateTime parsedDt;
                if (DateTime.TryParseExact(kv.Key, new string[] { "dd/MM/yyyy", "dd-MM-yyyy", "yyyy-MM-dd" }, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDt))
                {
                    int savedMins = GetAlreadySavedMinutesOnDate(currentEmpId, parsedDt);
                    if ((savedMins + kv.Value) > 480)
                    {
                        int remMins = Math.Max(0, 480 - savedMins);
                        WarningMsg(string.Format(
                            "Final Save blocked! Total working hours on {0} cannot exceed 08:00 Hrs. (Already saved: {1} Hrs + List total: {2} Hrs = {3} Hrs; Remaining allowed: {4} Hrs)",
                            kv.Key,
                            FormatMinutesToHHMM(savedMins),
                            FormatMinutesToHHMM(kv.Value),
                            FormatMinutesToHHMM(savedMins + kv.Value),
                            FormatMinutesToHHMM(remMins)
                        ));
                        return;
                    }
                }
            }

            int savedCount = 0;
            string lastError = string.Empty;

            foreach (DataRow row in dt.Rows)
            {
                try
                {
                    ds = objdb.ByProcedure("USP_TaskAllocationEntry",
                        new string[] { 
                            "Flag", "ProjectId", "ProjectName", "AllocationId", "RequirementPoint", "StartDate", "StartTime", 
                            "Allocated", "PriorityId", "Priority", "TicketType", 
                            "EndDate", "EndTime", "WorkingHours", "TaskStatus", 
                            "Remark", "CreatedBy", "CreatedByIp" 
                        },
                        new string[] { 
                            "1", 
                            row["ProjectId"].ToString(),
                            row["ProjectName"].ToString(),
                            dt.Columns.Contains("AllocationId") ? row["AllocationId"].ToString() : "0",
                            dt.Columns.Contains("RequirementPoint") ? row["RequirementPoint"].ToString() : "",
                            row["StartDate"].ToString(),
                            row["StartTime"].ToString(),
                            row["Allocated"].ToString(),
                            row["PriorityId"].ToString(),
                            row["Priority"].ToString(),
                            row["TicketType"].ToString(),
                            row["EndDate"].ToString(),
                            row["EndTime"].ToString(),
                            row["WorkingHours"].ToString(),
                            row["TaskStatus"].ToString(),
                            row["Remark"].ToString().Replace(Environment.NewLine, "<br />"),
                            Convert.ToString(ViewState["Emp_ID"]),
                            objdb.GetLocalIPAddress()
                        }, "ds");

                    if (IsNullDataSet(ds))
                    {
                        if (Convert.ToString(ds.Tables[0].Rows[0]["Stat"]).Equals("Ok"))
                        {
                            savedCount++;
                        }
                        else
                        {
                            lastError = Convert.ToString(ds.Tables[0].Rows[0]["Msg"]);
                        }
                    }
                }
                catch (Exception ex)
                {
                    lastError = ex.Message;
                }
            }

            if (savedCount > 0)
            {
                int totalCount = dt.Rows.Count;
                string successText;
                if (totalCount == 1)
                {
                    successText = "Daily task saved successfully!";
                }
                else if (savedCount == totalCount)
                {
                    successText = string.Format("All {0} daily tasks saved successfully!", savedCount);
                }
                else
                {
                    successText = string.Format("{0} of {1} daily tasks saved successfully.", savedCount, totalCount);
                }
                InitializeTasksTable();
                btnClearInput_Click(sender, e);
                LoadSavedHistory();
                SuccessMsg(successText);
                string safeJsMsg = System.Web.HttpUtility.JavaScriptStringEncode(successText);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "showSaveSuccessPopup",
                    "setTimeout(function(){ showSuccessPopup('" + safeJsMsg + "'); }, 150);", true);
            }
            else
            {
                WarningMsg("Unable to save task(s). " + lastError);
            }
        }
        catch (Exception ex)
        {
            ErrorMsg(ex);
        }
    }

    protected void gvSavedHistory_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "ToggleActive")
            {
                string taskEntryId = e.CommandArgument.ToString();
                DataSet dsStatus = objdb.ByProcedure("USP_TaskAllocationEntry",
                    new string[] { "Flag", "TaskEntryId" },
                    new string[] { "10", taskEntryId }, "ds");

                if (IsNullDataSet(dsStatus))
                {
                    if (Convert.ToString(dsStatus.Tables[0].Rows[0]["Stat"]).Equals("Ok"))
                    {
                        SuccessMsg("Task status updated successfully.");
                        FillProject();
                        FillAllocated(false);
                        LoadSavedHistory();
                    }
                    else
                    {
                        WarningMsg(Convert.ToString(dsStatus.Tables[0].Rows[0]["Msg"]));
                    }
                }
                else
                {
                    WarningMsg("Failed to update task status.");
                }
            }
            else if (e.CommandName == "EditTask")
            {
                string taskEntryId = e.CommandArgument.ToString();
                DataSet dsTask = objdb.ByProcedure("USP_TaskAllocationEntry",
                    new string[] { "Flag", "TaskEntryId" },
                    new string[] { "11", taskEntryId }, "ds");

                if (IsNullDataSet(dsTask))
                {
                    DataRow row = dsTask.Tables[0].Rows[0];
                    ViewState["EditTaskEntryId"] = taskEntryId;

                    // 1. Priority
                    string prioId = row["PriorityId"].ToString();
                    string prioName = row["Priority"].ToString();
                    if (ddlPriority.Items.FindByValue(prioId) != null)
                    {
                        ddlPriority.ClearSelection();
                        ddlPriority.SelectedValue = prioId;
                    }
                    else if (ddlPriority.Items.FindByText(prioName) != null)
                    {
                        ddlPriority.ClearSelection();
                        ddlPriority.Items.FindByText(prioName).Selected = true;
                    }

                    // 2. Fill Project, Requirement Point & Allocated dropdowns based on priority (On-Spot vs Normal)
                    bool isOnSpot = (prioName.ToLower().Contains("on-spot") || (ddlPriority.SelectedItem != null && ddlPriority.SelectedItem.Text.ToLower().Contains("on-spot")));
                    FillProject(isOnSpot);

                    // 3. Project
                    string projId = row["ProjectId"].ToString();
                    string projName = row["ProjectName"].ToString();
                    if (!string.IsNullOrEmpty(projId) && projId != "0" && ddlProject.Items.FindByValue(projId) == null)
                    {
                        ddlProject.Items.Add(new ListItem(projName, projId));
                    }
                    if (ddlProject.Items.FindByValue(projId) != null)
                    {
                        ddlProject.ClearSelection();
                        ddlProject.SelectedValue = projId;
                    }

                    // 3b. Requirement Point
                    string editAllocId = row.Table.Columns.Contains("AllocationId") ? Convert.ToString(row["AllocationId"]) : "0";
                    string editReqPoint = row.Table.Columns.Contains("RequirementPoint") ? Convert.ToString(row["RequirementPoint"]) : "";
                    FillRequirementPoint(isOnSpot, editAllocId, editReqPoint);
                    if (!string.IsNullOrEmpty(editAllocId) && ddlRequirementPoint.Items.FindByValue(editAllocId) != null)
                    {
                        ddlRequirementPoint.ClearSelection();
                        ddlRequirementPoint.SelectedValue = editAllocId;
                    }

                    FillAllocated(isOnSpot);

                    // 4. Dates and Times
                    txtStartDate.Text = row["StartDate"].ToString();
                    txtStartTime.Text = row["StartTime"].ToString();
                    txtEndDate.Text = row["EndDate"].ToString();
                    txtEndTime.Text = row["EndTime"].ToString();
                    txtWorkingHours.Text = FormatWorkingHoursDisplay(row["WorkingHours"]) + " Hrs";

                    string alloc = row["Allocated"].ToString();
                    if (ddlAllocated.Items.FindByText(alloc) != null)
                    {
                        ddlAllocated.ClearSelection();
                        ddlAllocated.Items.FindByText(alloc).Selected = true;
                    }
                    else if (ddlAllocated.Items.FindByValue(alloc) != null)
                    {
                        ddlAllocated.ClearSelection();
                        ddlAllocated.Items.FindByValue(alloc).Selected = true;
                    }
                    else if (!string.IsNullOrEmpty(alloc))
                    {
                        ddlAllocated.Items.Add(new ListItem(alloc, alloc));
                        ddlAllocated.ClearSelection();
                        ddlAllocated.Items.FindByText(alloc).Selected = true;
                    }

                    // 5. Ticket Type
                    string ticketType = row["TicketType"].ToString();
                    if (ddlTicketType.Items.FindByValue(ticketType) != null)
                    {
                        ddlTicketType.ClearSelection();
                        ddlTicketType.SelectedValue = ticketType;
                    }
                    else if (ddlTicketType.Items.FindByText(ticketType) != null)
                    {
                        ddlTicketType.ClearSelection();
                        ddlTicketType.Items.FindByText(ticketType).Selected = true;
                    }

                    // 6. Status
                    string status = row["TaskStatus"].ToString();
                    if (ddlStatus.Items.FindByValue(status) != null)
                    {
                        ddlStatus.ClearSelection();
                        ddlStatus.SelectedValue = status;
                    }
                    else if (ddlStatus.Items.FindByText(status) != null)
                    {
                        ddlStatus.ClearSelection();
                        ddlStatus.Items.FindByText(status).Selected = true;
                    }

                    // 7. Remark
                    string remark = row["Remark"].ToString().Replace("<br />", Environment.NewLine).Replace("<br/>", Environment.NewLine);
                    txtRemark.Text = remark;

                    // Priority style on remark
                    if (ddlPriority.SelectedItem != null && (ddlPriority.SelectedItem.Text.ToLower().Contains("high") || ddlPriority.SelectedItem.Text.ToLower().Contains("critical")))
                    {
                        txtRemark.CssClass = "form-control text-high-priority";
                        txtRemark.Attributes["style"] = "color: #dc3545 !important; font-weight: 600 !important; border-color: #dc3545 !important;";
                    }
                    else
                    {
                        txtRemark.CssClass = "form-control";
                        txtRemark.Attributes.Remove("style");
                    }

                    // Switch UI to edit mode
                    btnAddRow.Text = "Update Task";
                    btnAddRow.CssClass = "btn btn-warning px-4 text-dark font-weight-bold";
                    btnCancelEdit.Visible = true;

                    SuccessMsg(string.Format("Task #{0} loaded for editing. Update fields above and click 'Update Task'.", taskEntryId));

                    // Scroll smoothly to form
                    ClientScript.RegisterStartupScript(this.GetType(), "ScrollToTop", "$('html, body').animate({ scrollTop: $('#cardMain').offset().top - 20 }, 500);", true);
                }
                else
                {
                    WarningMsg("Could not find task record details to edit.");
                }
            }
            else if (e.CommandName == "DeleteSavedTask")
            {
                string taskEntryId = e.CommandArgument.ToString();
                DataSet dsDel = objdb.ByProcedure("USP_TaskAllocationEntry",
                    new string[] { "Flag", "TaskEntryId" },
                    new string[] { "3", taskEntryId }, "ds");

                if (IsNullDataSet(dsDel) && Convert.ToString(dsDel.Tables[0].Rows[0]["Stat"]).Equals("Ok"))
                {
                    SuccessMsg("Saved task record deleted successfully.");
                    FillProject();
                    FillAllocated(false);
                    LoadSavedHistory();
                }
                else
                {
                    WarningMsg("Failed to delete record.");
                }
            }
        }
        catch (Exception ex)
        {
            ErrorMsg(ex);
        }
    }

    protected void btnCancelEdit_Click(object sender, EventArgs e)
    {
        ResetEditMode();
        btnClearInput_Click(sender, e);
        SuccessMsg("Edit mode cancelled.");
    }

    private void ResetEditMode()
    {
        ViewState["EditTaskEntryId"] = null;
        btnAddRow.Text = "+ Add Task to List";
        btnAddRow.CssClass = "btn btn-success px-4";
        btnCancelEdit.Visible = false;
    }

    protected void btnClearInput_Click(object sender, EventArgs e)
    {
        ResetEditMode();
        FillProject();
        FillRequirementPoint(false);
        FillAllocated(false);
        ddlPriority.SelectedIndex = 0;
        ddlTicketType.SelectedIndex = 0;
        ddlStatus.SelectedIndex = 0;
        txtRemark.Text = string.Empty;
        txtRemark.Attributes.Remove("style");
        txtRemark.CssClass = txtRemark.CssClass.Replace("text-high-priority", "").Trim();
        txtStartDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
        txtEndDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
        txtStartTime.Text = "09:30 AM";
        txtEndTime.Text = "05:30 PM";
        txtWorkingHours.Text = "08:00 Hrs";
        lblMsg.Text = string.Empty;
    }

    protected int ParseWorkingMinutes(object raw)
    {
        string s = raw != null ? Convert.ToString(raw) : "";
        s = System.Text.RegularExpressions.Regex.Replace(s, "hrs", "", System.Text.RegularExpressions.RegexOptions.IgnoreCase).Trim();
        if (string.IsNullOrEmpty(s) || s == "-" || s.Equals("NA", StringComparison.OrdinalIgnoreCase))
        {
            return 0;
        }

        if (s.Contains(":"))
        {
            string[] parts = s.Split(':');
            int h = 0, m = 0;
            int.TryParse(parts[0].Trim(), out h);
            if (parts.Length > 1)
            {
                int.TryParse(parts[1].Trim(), out m);
            }
            return Math.Max(0, (h * 60) + m);
        }

        double decHours = 0;
        if (double.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out decHours))
        {
            return Math.Max(0, (int)Math.Round(decHours * 60.0, MidpointRounding.AwayFromZero));
        }
        return 0;
    }

    protected string FormatMinutesToHHMM(int totalMinutes)
    {
        if (totalMinutes < 0) totalMinutes = 0;
        int hrs = totalMinutes / 60;
        int mins = totalMinutes % 60;
        return string.Format("{0:00}:{1:00}", hrs, mins);
    }

    protected string FormatWorkingHoursDisplay(object raw)
    {
        string s = raw != null ? Convert.ToString(raw).Trim() : "";
        if (string.IsNullOrEmpty(s) || s == "-" || s.Equals("NA", StringComparison.OrdinalIgnoreCase))
        {
            return "00:00";
        }
        return FormatMinutesToHHMM(ParseWorkingMinutes(s));
    }

    private int GetAlreadySavedMinutesOnDate(string empId, DateTime targetDate, long excludeTaskEntryId = 0)
    {
        int savedMinutes = 0;
        long empNum;
        if (!long.TryParse((empId ?? "").Trim(), out empNum))
        {
            return 0;
        }

        string isoDate = targetDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        string sql = string.Format(
            "SELECT [WorkingHours] FROM [dbo].[Tbl_TaskAllocationEntry] " +
            "WHERE ISNULL([IsActive], 1) = 1 " +
            "AND LTRIM(RTRIM(CAST([CreatedBy] AS NVARCHAR(100)))) = '{0}' " +
            "AND [TaskEntryId] <> {1} " +
            "AND COALESCE(TRY_CONVERT(DATE, [StartDate], 103), TRY_CONVERT(DATE, [StartDate], 105), TRY_CONVERT(DATE, [StartDate])) = '{2}' " +
            "AND COALESCE(TRY_CONVERT(DATE, [EndDate], 103), TRY_CONVERT(DATE, [EndDate], 105), TRY_CONVERT(DATE, [EndDate])) = '{2}'",
            empNum, excludeTaskEntryId, isoDate);

        DataSet dsSaved = objdb.ByDataSet(sql);
        if (IsNullDataSet(dsSaved))
        {
            foreach (DataRow r in dsSaved.Tables[0].Rows)
            {
                savedMinutes += ParseWorkingMinutes(r["WorkingHours"]);
            }
        }
        return savedMinutes;
    }

    protected void btnResetAll_Click(object sender, EventArgs e)
    {
        ResetEditMode();
        btnClearInput_Click(sender, e);
        InitializeTasksTable();
        SuccessMsg("All staged tasks have been cleared.");
    }

    protected string GetPriorityClass(object priority)
    {
        string p = priority != null ? priority.ToString().ToLower() : "";
        if (p.Contains("high") || p.Contains("critical") || p == "1" || p == "4")
            return "bg-danger";
        if (p.Contains("medium") || p == "2")
            return "bg-warning text-dark";
        if (p.Contains("low") || p == "3")
            return "bg-success";
        return "bg-secondary";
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
            return "<span class='badge-status-complete'><i class='fa fa-check-circle me-1'></i>Complete</span>";
        }
        else if (s.Equals("Partially Complete", StringComparison.OrdinalIgnoreCase))
        {
            return "<span class='badge-status-partial'><i class='fa fa-adjust me-1'></i>Partially Complete</span>";
        }
        else if (s.Equals("Pending", StringComparison.OrdinalIgnoreCase))
        {
            return "<span class='badge-status-pending'><i class='fa fa-clock-o me-1'></i>Pending</span>";
        }
        else
        {
            return string.Format("<span class='badge bg-secondary'>{0}</span>", s);
        }
    }

    protected void gvAddedTasks_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            DataRowView drv = e.Row.DataItem as DataRowView;
            if (drv != null)
            {
                string priority = Convert.ToString(drv["Priority"]).ToLower();
                string priorityId = drv.Row.Table.Columns.Contains("PriorityId") ? Convert.ToString(drv["PriorityId"]) : "";
                if (priority.Contains("high") || priority.Contains("critical") || priorityId == "1")
                {
                    e.Row.CssClass = (e.Row.CssClass + " row-high-priority").Trim();
                }
            }
        }
    }

    protected void gvSavedHistory_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            DataRowView drv = e.Row.DataItem as DataRowView;
            if (drv != null)
            {
                string priority = Convert.ToString(drv["Priority"]).ToLower();
                string priorityId = drv.Row.Table.Columns.Contains("PriorityId") ? Convert.ToString(drv["PriorityId"]) : "";
                if (priority.Contains("high") || priority.Contains("critical") || priorityId == "1")
                {
                    e.Row.CssClass = (e.Row.CssClass + " row-high-priority").Trim();
                }

                string isActive = drv.Row.Table.Columns.Contains("IsActive") ? Convert.ToString(drv["IsActive"]) : "1";
                if (isActive == "False" || isActive == "0")
                {
                    e.Row.CssClass = (e.Row.CssClass + " table-secondary text-muted").Trim();
                }

                // Active / Inactive button: Enabled only for 24 hours from task entry time (CreatedOn)
                if (drv.Row.Table.Columns.Contains("CreatedOn") && drv["CreatedOn"] != DBNull.Value)
                {
                    DateTime createdOn;
                    if (DateTime.TryParse(Convert.ToString(drv["CreatedOn"]), out createdOn))
                    {
                        double hoursElapsed = (DateTime.Now - createdOn).TotalHours;
                        if (hoursElapsed > 24)
                        {
                            LinkButton btnToggle = e.Row.FindControl("btnToggleActive") as LinkButton;
                            if (btnToggle != null)
                            {
                                btnToggle.Enabled = false;
                                btnToggle.OnClientClick = "return false;";
                                btnToggle.CssClass = "btn btn-sm btn-outline-secondary disabled";
                                btnToggle.Attributes["style"] = "pointer-events: none; opacity: 0.55; cursor: not-allowed;";
                                btnToggle.ToolTip = string.Format("Action disabled: 24 hours have passed since task was entered on {0:dd/MM/yyyy hh:mm tt}.", createdOn);
                            }
                        }
                    }
                }
            }
        }
    }
}
