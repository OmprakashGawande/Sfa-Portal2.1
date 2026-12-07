<%@ Page Title="Employee Daily Task Status Report" Language="C#" MasterPageFile="~/mis/MainMaster.master" AutoEventWireup="true" CodeFile="DailyTaskStatusReport.aspx.cs" Inherits="mis_DailyTask_DailyTaskStatusReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentHeader" runat="Server">
    <style>
        .datatable th,
        .datatable td,
        .summary-datatable th,
        .summary-datatable td,
        .detail-datatable th,
        .detail-datatable td {
            vertical-align: middle !important;
        }

        .summary-datatable th,
        .detail-datatable th {
            text-align: center !important;
            vertical-align: middle !important;
            white-space: nowrap !important;
            padding: 10px 8px !important;
        }

        .summary-datatable td,
        .detail-datatable td {
            vertical-align: middle !important;
            padding: 8px 10px !important;
        }

        .text-nowrap {
            white-space: nowrap !important;
        }

        .date-picker-addon {
            cursor: pointer;
        }

        .kpi-card {
            border-radius: 8px;
            box-shadow: 0 2px 6px rgba(0, 0, 0, 0.08);
            transition: transform 0.2s ease;
        }

        .kpi-card:hover {
            transform: translateY(-2px);
        }

        .count-link {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            min-width: 58px;
            padding: 5px 12px;
            border-radius: 20px;
            font-weight: 700;
            font-size: 13px;
            text-decoration: none !important;
            cursor: pointer;
            transition: all 0.15s ease-in-out;
        }

        .count-link:hover {
            transform: scale(1.06);
            box-shadow: 0 2px 8px rgba(0, 0, 0, 0.16);
        }

        .count-total {
            background-color: #e7f1ff;
            color: #0d6efd !important;
            border: 1px solid #b6d4fe;
        }

        .count-filled {
            background-color: #d1e7dd;
            color: #0f5132 !important;
            border: 1px solid #a3cfbb;
        }

        .count-notfilled {
            background-color: #f8d7da;
            color: #842029 !important;
            border: 1px solid #f1aeb5;
        }

        .badge-status-filled {
            background-color: #d1e7dd;
            color: #0f5132;
            padding: 5px 10px;
            border-radius: 4px;
            font-weight: 600;
            font-size: 11px;
            white-space: nowrap !important;
            display: inline-block !important;
        }

        .badge-status-notfilled {
            background-color: #f8d7da;
            color: #842029;
            padding: 5px 10px;
            border-radius: 4px;
            font-weight: 600;
            font-size: 11px;
            white-space: nowrap !important;
            display: inline-block !important;
        }

        .badge-status-partial {
            background-color: #fff3cd;
            color: #664d03;
            padding: 5px 10px;
            border-radius: 4px;
            font-weight: 600;
            font-size: 11px;
            white-space: nowrap !important;
            display: inline-block !important;
        }

        .table-responsive {
            overflow-x: auto !important;
        }

        .dt-buttons {
            margin-bottom: 12px;
        }

        .buttons-excel,
        a.buttons-excel,
        button.buttons-excel {
            background-color: #ff5722 !important;
            border-color: #ff5722 !important;
            color: #fff !important;
            font-weight: 600 !important;
            border-radius: 4px !important;
            padding: 6px 14px !important;
            margin-right: 6px !important;
            border: none !important;
            box-shadow: 1px 2px 4px rgba(0, 0, 0, 0.15) !important;
        }

        .buttons-pdf,
        a.buttons-pdf,
        button.buttons-pdf {
            background-color: #e91e63 !important;
            border-color: #e91e63 !important;
            color: #fff !important;
            font-weight: 600 !important;
            border-radius: 4px !important;
            padding: 6px 14px !important;
            margin-right: 6px !important;
            border: none !important;
            box-shadow: 1px 2px 4px rgba(0, 0, 0, 0.15) !important;
        }

        .buttons-print,
        a.buttons-print,
        button.buttons-print,
        .dt-buttons .buttons-print {
            display: none !important;
        }

        .progress-compact {
            height: 8px;
            min-width: 90px;
            border-radius: 6px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentBody" runat="Server">
    <div class="container-fluid">
        <div class="row">
            <div class="col-sm-12">
                <asp:Label ID="lblMsg" runat="server" Text=""></asp:Label>

                <!-- Filter Card -->
                <div class="card mt-3 border-primary">
                    <div class="card-header d-flex justify-content-between align-items-center flex-wrap">
                        <div>
                            <h4 class="mb-0"><i class="fa fa-bar-chart me-2 text-primary"></i>Employee Daily Task Status Report</h4>
                            <small class="text-white">Date-wise employee task filling summary (Mon–Fri working days; click any count to view details &amp; download Excel)</small>
                        </div>
                        <div class="mt-2 mt-md-0">
                            <span class="badge bg-info text-white px-3 py-2 fs-6">
                                <i class="fa fa-users me-1"></i>Employees Only (Admin &amp; PM Excluded)
                            </span>
                        </div>
                    </div>

                    <div class="card-body">
                        <div class="row g-3 align-items-end">
                            <!-- From Date -->
                            <div class="col-xl-3 col-md-6">
                                <div class="form-group">
                                    <label class="form-label font-weight-bold">
                                        From Date <span class="text-danger">*</span>
                                    </label>
                                    <div class="input-group">
                                        <asp:TextBox ID="txtFromDate" runat="server" CssClass="form-control date-picker" placeholder="DD/MM/YYYY" autocomplete="off"></asp:TextBox>
                                        <span class="input-group-text date-picker-addon"><i class="fa fa-calendar"></i></span>
                                    </div>
                                </div>
                            </div>

                            <!-- To Date -->
                            <div class="col-xl-3 col-md-6">
                                <div class="form-group">
                                    <label class="form-label font-weight-bold">
                                        To Date <span class="text-danger">*</span>
                                    </label>
                                    <div class="input-group">
                                        <asp:TextBox ID="txtToDate" runat="server" CssClass="form-control date-picker" placeholder="DD/MM/YYYY" autocomplete="off"></asp:TextBox>
                                        <span class="input-group-text date-picker-addon"><i class="fa fa-calendar"></i></span>
                                    </div>
                                </div>
                            </div>

                            <!-- Action Buttons -->
                            <div class="col-xl-6 col-md-12 d-flex justify-content-start justify-content-xl-end">
                                <asp:Button ID="btnSearch" runat="server" Text="Search Report" CssClass="btn btn-primary px-4 me-2" OnClick="btnSearch_Click" />
                                <asp:Button ID="btnReset" runat="server" Text="Reset Filters" CssClass="btn btn-outline-secondary px-4" OnClick="btnReset_Click" />
                            </div>
                        </div>

                        <!-- KPI Summary Cards -->
                        <div class="row g-3 mt-3">
                            <div class="col-md-3 col-sm-6">
                                <div class="card kpi-card border-start border-4 border-primary mb-0">
                                    <div class="card-body py-3">
                                        <div class="text-muted small font-weight-bold">TOTAL DAYS</div>
                                        <h3 class="mb-0 text-primary"><asp:Label ID="lblTotalDays" runat="server" Text="0"></asp:Label></h3>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-3 col-sm-6">
                                <div class="card kpi-card border-start border-4 border-info mb-0">
                                    <div class="card-body py-3">
                                        <div class="text-muted small font-weight-bold">ELIGIBLE EMPLOYEES</div>
                                        <h3 class="mb-0 text-info"><asp:Label ID="lblEligibleEmployees" runat="server" Text="0"></asp:Label></h3>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-3 col-sm-6">
                                <div class="card kpi-card border-start border-4 border-success mb-0">
                                    <div class="card-body py-3">
                                        <div class="text-muted small font-weight-bold">TOTAL FILLED (EMP-DAYS)</div>
                                        <h3 class="mb-0 text-success"><asp:Label ID="lblTotalFilledCount" runat="server" Text="0"></asp:Label></h3>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-3 col-sm-6">
                                <div class="card kpi-card border-start border-4 border-danger mb-0">
                                    <div class="card-body py-3">
                                        <div class="text-muted small font-weight-bold">TOTAL NOT FILLED (EMP-DAYS)</div>
                                        <h3 class="mb-0 text-danger"><asp:Label ID="lblTotalNotFilledCount" runat="server" Text="0"></asp:Label></h3>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

                <!-- Date-Wise Summary Card -->
                <div class="card mt-4">
                    <div class="card-header d-flex justify-content-between align-items-center flex-wrap">
                        <h5 class="mb-0 text-white">
                            <i class="fa fa-table text-primary me-2"></i>Date-Wise Employee Task Summary
                            (<asp:Label ID="lblRecordCount" runat="server" Text="0"></asp:Label>
                            days)
                        </h5>
                        <small class="text-white">Click on any count to view employee details and download Excel</small>
                    </div>

                    <div class="card-body">
                        <div class="table-responsive dt-ext">
                            <asp:GridView ID="gvSummary" runat="server" AutoGenerateColumns="false"
                                CssClass="summary-datatable table table-bordered table-hover w-100"
                                EmptyDataText="No records found for the selected date range."
                                OnRowCommand="gvSummary_RowCommand"
                                OnPreRender="gvSummary_PreRender"
                                ShowHeaderWhenEmpty="true">
                                <HeaderStyle CssClass="table-primary" />
                                <Columns>
                                    <asp:TemplateField HeaderText="S. No." ItemStyle-HorizontalAlign="Center" ItemStyle-Width="60px">
                                        <ItemTemplate>
                                            <span class="fw-bold"><%# Container.DataItemIndex + 1 %></span>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Date" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="180px">
                                        <ItemTemplate>
                                            <div class="fw-bold text-nowrap">
                                                <i class="fa fa-calendar text-primary me-1"></i><%# Eval("ReportDate") %>
                                            </div>
                                            <small class="text-muted"><%# Eval("DayName") %></small>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Total Employees" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="150px">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkTotalEmployees" runat="server"
                                                CssClass="count-link count-total"
                                                CommandName="ViewDetail"
                                                CommandArgument='<%# Eval("DateIso") + "|0|" + Eval("ReportDate") %>'
                                                ToolTip="Click to view all eligible employees">
                                                <i class="fa fa-users me-1"></i><%# Eval("TotalEmployees") %>
                                            </asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Task Filled" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="150px">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkFilledEmployees" runat="server"
                                                CssClass="count-link count-filled"
                                                CommandName="ViewDetail"
                                                CommandArgument='<%# Eval("DateIso") + "|1|" + Eval("ReportDate") %>'
                                                ToolTip="Click to view employees who filled task">
                                                <i class="fa fa-check-circle me-1"></i><%# Eval("FilledEmployees") %>
                                            </asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Not Filled" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="150px">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkNotFilledEmployees" runat="server"
                                                CssClass="count-link count-notfilled"
                                                CommandName="ViewDetail"
                                                CommandArgument='<%# Eval("DateIso") + "|2|" + Eval("ReportDate") %>'
                                                ToolTip="Click to view employees who did not fill task">
                                                <i class="fa fa-times-circle me-1"></i><%# Eval("NotFilledEmployees") %>
                                            </asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Completion %" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="180px">
                                        <ItemTemplate>
                                            <div class="d-flex align-items-center justify-content-center gap-2">
                                                <div class="progress progress-compact">
                                                    <div class='<%# GetProgressBarClass(Eval("CompletionPercent")) %>'
                                                        role="progressbar"
                                                        style='<%# "width:" + Eval("CompletionPercent") + "%;" %>'>
                                                    </div>
                                                </div>
                                                <span class="fw-bold text-nowrap"><%# Eval("CompletionPercent") %>%</span>
                                            </div>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <!-- Detail Drill-Down Modal -->
        <div class="modal fade" id="detailModal" tabindex="-1" aria-labelledby="detailModalLabel" aria-hidden="true">
            <div class="modal-dialog modal-xl modal-dialog-scrollable">
                <div class="modal-content">
                    <div class="modal-header bg-primary text-white">
                        <div>
                            <h5 class="modal-title text-white mb-0" id="detailModalLabel">
                                <i class="fa fa-list-alt me-2"></i>
                                <asp:Label ID="lblModalTitle" runat="server" Text="Employee Task Details"></asp:Label>
                            </h5>
                            <small class="text-white-50">
                                <asp:Label ID="lblModalSubtitle" runat="server" Text=""></asp:Label>
                            </small>
                        </div>
                        <button type="button" class="btn-close btn-close-white" data-bs-dismiss="modal" data-dismiss="modal" aria-label="Close"></button>
                    </div>
                    <div class="modal-body">
                        <div class="table-responsive dt-ext">
                            <asp:GridView ID="gvDetail" runat="server" AutoGenerateColumns="false"
                                CssClass="detail-datatable table table-bordered table-hover w-100"
                                EmptyDataText="No employee records found for the selected category and date."
                                OnPreRender="gvDetail_PreRender"
                                ShowHeaderWhenEmpty="true">
                                <HeaderStyle CssClass="table-primary" />
                                <Columns>
                                    <asp:TemplateField HeaderText="S. No." ItemStyle-HorizontalAlign="Center" ItemStyle-Width="50px">
                                        <ItemTemplate>
                                            <span class="fw-bold"><%# Container.DataItemIndex + 1 %></span>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Emp Code" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="95px">
                                        <ItemTemplate>
                                            <span class="text-nowrap fw-bold"><%# Eval("EmployeeCode") %></span>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Employee Name" ItemStyle-Width="160px">
                                        <ItemTemplate>
                                            <span class="fw-bold text-nowrap"><%# Eval("EmployeeName") %></span>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Designation" ItemStyle-Width="150px">
                                        <ItemTemplate>
                                            <span class="text-nowrap"><%# Eval("DesignationName") %></span>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Mobile No." ItemStyle-HorizontalAlign="Center" ItemStyle-Width="115px">
                                        <ItemTemplate>
                                            <span class="text-nowrap"><%# Eval("MobileNo") %></span>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Project Name" ItemStyle-Width="150px">
                                        <ItemTemplate>
                                            <span class="fw-bold text-dark text-nowrap"><%# Eval("ProjectName") %></span>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Start Time" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="90px">
                                        <ItemTemplate>
                                            <span class="text-nowrap"><%# Eval("StartTime") %></span>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="End Time" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="90px">
                                        <ItemTemplate>
                                            <span class="text-nowrap"><%# Eval("EndTime") %></span>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Working Hours" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="100px">
                                        <ItemTemplate>
                                            <%# GetHoursBadge(Eval("WorkingHours")) %>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Priority" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="100px">
                                        <ItemTemplate>
                                            <span class="text-nowrap"><%# Eval("Priority") %></span>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Allocated By / Assignee" ItemStyle-Width="140px">
                                        <ItemTemplate>
                                            <span class="text-nowrap"><%# Eval("Allocated") %></span>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Ticket Type" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="120px">
                                        <ItemTemplate>
                                            <span class="text-nowrap"><%# Eval("TicketType") %></span>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Allocated Project" ItemStyle-Width="140px">
                                        <ItemTemplate>
                                            <span class="text-nowrap"><%# Eval("AllocatedProject") %></span>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Allocated Task" ItemStyle-Width="180px">
                                        <ItemTemplate>
                                            <span class="text-break"><%# Eval("AllocatedTask") %></span>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Status" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="115px">
                                        <ItemTemplate>
                                            <%# GetDetailStatusBadge(Eval("TaskStatus")) %>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Activity / Remark" ItemStyle-Width="220px">
                                        <ItemTemplate>
                                            <small class="text-muted text-break"><%# Eval("Remark") %></small>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                    <div class="modal-footer">
                        <button type="button" class="btn btn-secondary" data-bs-dismiss="modal" data-dismiss="modal">Close</button>
                    </div>
                </div>
            </div>
        </div>

        <asp:HiddenField ID="hfModalExcelTitle" runat="server" Value="Employee Task Details" />
    </div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentFooter" runat="Server">
    <script>
        function initStatusDatePickers() {
            if (typeof flatpickr !== 'undefined') {
                $('.date-picker').each(function () {
                    if (this._flatpickr) {
                        this._flatpickr.destroy();
                    }
                    flatpickr(this, {
                        dateFormat: 'd/m/Y',
                        allowInput: true
                    });
                });
            } else if (window.jQuery && $.fn.datepicker) {
                $('.date-picker').datepicker({
                    autoclose: true,
                    format: 'dd/mm/yyyy',
                    todayHighlight: true
                });
            }
        }

        function initSummaryDataTable() {
            if (typeof initCustomDataTable === 'function') {
                if ($('.summary-datatable tbody tr').length > 0 && $('.summary-datatable tbody td').length > 1) {
                    initCustomDataTable('.summary-datatable', 'Date_Wise_Task_Status_Summary', 'Date-Wise Employee Task Status Summary', [], { showPrint: false });
                }
            }
        }

        function initDetailDataTable() {
            if (typeof initCustomDataTable === 'function') {
                if ($('.detail-datatable tbody tr').length > 0 && $('.detail-datatable tbody td').length > 1) {
                    var modalTitle = $('#<%= hfModalExcelTitle.ClientID %>').val() || 'Employee Task Details';
                    var modalFileName = modalTitle.replace(/[^a-zA-Z0-9]+/g, '_');
                    initCustomDataTable('.detail-datatable', modalFileName, modalTitle, [], { showPrint: false });
                }
            }
        }

        function showDetailModal() {
            var modalEl = document.getElementById('detailModal');
            if (!modalEl) return;

            if (window.bootstrap && bootstrap.Modal) {
                bootstrap.Modal.getOrCreateInstance(modalEl).show();
            } else if (window.jQuery && $.fn.modal) {
                $('#detailModal').modal('show');
            }
        }

        $(document).ready(function () {
            initStatusDatePickers();
            initSummaryDataTable();

            $(document).off('click.statusDatePicker', '.date-picker-addon').on('click.statusDatePicker', '.date-picker-addon', function () {
                var $input = $(this).closest('.input-group').find('.date-picker');
                if ($input.length) {
                    if ($input[0]._flatpickr) {
                        $input[0]._flatpickr.open();
                    } else {
                        $input.focus();
                    }
                }
            });

            $('#detailModal').off('shown.bs.modal.detailDt').on('shown.bs.modal.detailDt', function () {
                initDetailDataTable();
            });

            $(document).off('click.detailModalClose', '#detailModal [data-bs-dismiss="modal"]').on('click.detailModalClose', '#detailModal [data-bs-dismiss="modal"]', function () {
                var modalEl = document.getElementById('detailModal');
                if (window.bootstrap && bootstrap.Modal) {
                    var instance = bootstrap.Modal.getInstance(modalEl);
                    if (instance) instance.hide();
                } else if (window.jQuery && $.fn.modal) {
                    $('#detailModal').modal('hide');
                }
            });
        });
    </script>
</asp:Content>
