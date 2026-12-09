<%@ Page Language="C#" MasterPageFile="~/mis/MainMaster.master" AutoEventWireup="true" CodeFile="FactoryTaskReport.aspx.cs" Inherits="mis_DailyTask_FactoryTaskReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentHeader" runat="Server">
    <style>
        .report-header {
            background: linear-gradient(135deg, #0d6e6e 0%, #145374 100%);
            color: #fff;
        }

        .kpi-card {
            border-left: 4px solid #0d6e6e;
            transition: transform 0.15s ease;
        }

        .badge-status-complete {
            background-color: #198754;
            color: #fff;
            font-weight: 600;
            padding: 4px 10px;
            border-radius: 4px;
            display: inline-block;
        }

        .badge-status-partial {
            background-color: #0dcaf0;
            color: #000;
            font-weight: 600;
            padding: 4px 10px;
            border-radius: 4px;
            display: inline-block;
        }

        .badge-status-pending {
            background-color: #ffc107;
            color: #000;
            font-weight: 600;
            padding: 4px 10px;
            border-radius: 4px;
            display: inline-block;
        }

        .badge-status-notfilled {
            background-color: #dc3545;
            color: #fff;
            font-weight: 600;
            padding: 4px 10px;
            border-radius: 4px;
            display: inline-block;
        }

        table.datatable thead th {
            white-space: nowrap;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentBody" runat="Server">
    <div class="container-fluid">
        <div class="row">
            <div class="col-12">
                <asp:Label ID="lblMsg" runat="server" Text=""></asp:Label>

                <div class="card mt-3 border-info shadow-sm">
                    <div class="card-header report-header d-flex justify-content-between align-items-center flex-wrap py-3">
                        <div>
                            <h4 class="mb-1 d-block text-white">
                                <i class="fa fa-industry me-2 text-warning"></i>Daily Work Report (Industrial Unit)
                            </h4>
                            <small class="d-block text-white-50">Admin report for Office ID 2 employees</small>
                        </div>
                        <div class="mt-2 mt-md-0">
                            <span class="badge bg-warning text-dark px-3 py-2 fs-6">
                                <i class="fa fa-shield me-1"></i>Admin Report (Office ID: 2)
                            </span>
                        </div>
                    </div>

                    <div class="card-body">
                        <!-- Filters Row -->
                        <div class="row g-3 align-items-end">
                            <div class="col-xl-2 col-md-4">
                                <label class="form-label fw-semibold">From Date <span class="text-danger">*</span></label>
                                <div class="input-group">
                                    <asp:TextBox ID="txtFromDate" runat="server" CssClass="form-control date-picker"
                                        placeholder="DD/MM/YYYY" autocomplete="off"></asp:TextBox>
                                    <span class="input-group-text picker-trigger" style="cursor: pointer;"><i class="fa fa-calendar"></i></span>
                                </div>
                            </div>

                            <div class="col-xl-2 col-md-4">
                                <label class="form-label fw-semibold">To Date <span class="text-danger">*</span></label>
                                <div class="input-group">
                                    <asp:TextBox ID="txtToDate" runat="server" CssClass="form-control date-picker"
                                        placeholder="DD/MM/YYYY" autocomplete="off"></asp:TextBox>
                                    <span class="input-group-text picker-trigger" style="cursor: pointer;"><i class="fa fa-calendar"></i></span>
                                </div>
                            </div>

                            <div class="col-xl-3 col-md-4">
                                <label class="form-label fw-semibold">Employee</label>
                                <asp:DropDownList ID="ddlEmployee" runat="server" CssClass="form-select select2">
                                </asp:DropDownList>
                            </div>

                            <div class="col-xl-2 col-md-4">
                                <label class="form-label fw-semibold">Report View</label>
                                <asp:DropDownList ID="ddlFillStatus" runat="server" CssClass="form-select select2"
                                    AutoPostBack="true" OnSelectedIndexChanged="ddlFillStatus_SelectedIndexChanged">
                                    <asp:ListItem Text="Filled Tasks" Value="1" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="Not Filled Dates" Value="2"></asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="col-xl-3 col-md-4" id="divStatusFilter" runat="server">
                                <label class="form-label fw-semibold">Task Status</label>
                                <asp:DropDownList ID="ddlTaskStatus" runat="server" CssClass="form-select select2">
                                    <asp:ListItem Text="All Statuses" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="Complete" Value="Complete"></asp:ListItem>
                                    <asp:ListItem Text="Partially Complete" Value="Partially Complete"></asp:ListItem>
                                    <asp:ListItem Text="Pending" Value="Pending"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="row mt-3">
                            <div class="col-12 d-flex justify-content-end gap-2">
                                <asp:Button ID="btnSearch" runat="server" Text="Search Report" CssClass="btn btn-primary px-4" OnClick="btnSearch_Click" />
                                <asp:Button ID="btnReset" runat="server" Text="Reset" CssClass="btn btn-outline-secondary px-4" OnClick="btnReset_Click" />
                            </div>
                        </div>

                        <!-- KPI Summary Cards -->
                        <div class="row g-3 mt-3" id="divSummary" runat="server">
                            <div class="col-xl-3 col-md-6">
                                <div class="card kpi-card shadow-sm h-100">
                                    <div class="card-body py-3">
                                        <small class="text-muted text-uppercase fw-semibold">Total Records</small>
                                        <h3 class="mb-0 mt-1 text-primary"><asp:Label ID="lblTotalRecords" runat="server" Text="0"></asp:Label></h3>
                                    </div>
                                </div>
                            </div>
                            <div class="col-xl-3 col-md-6">
                                <div class="card kpi-card shadow-sm h-100" style="border-left-color: #198754;">
                                    <div class="card-body py-3">
                                        <small class="text-muted text-uppercase fw-semibold">Employees Covered</small>
                                        <h3 class="mb-0 mt-1 text-success"><asp:Label ID="lblEmployeeCount" runat="server" Text="0"></asp:Label></h3>
                                    </div>
                                </div>
                            </div>
                            <div class="col-xl-3 col-md-6">
                                <div class="card kpi-card shadow-sm h-100" style="border-left-color: #0dcaf0;">
                                    <div class="card-body py-3">
                                        <small class="text-muted text-uppercase fw-semibold">Total Working Hours</small>
                                        <h3 class="mb-0 mt-1 text-info"><asp:Label ID="lblTotalHours" runat="server" Text="0.00 Hrs"></asp:Label></h3>
                                    </div>
                                </div>
                            </div>
                            <div class="col-xl-3 col-md-6">
                                <div class="card kpi-card shadow-sm h-100" style="border-left-color: #ffc107;">
                                    <div class="card-body py-3">
                                        <small class="text-muted text-uppercase fw-semibold">Complete / Pending</small>
                                        <h4 class="mb-0 mt-1 text-dark">
                                            <asp:Label ID="lblCompleteCount" runat="server" Text="0" CssClass="text-success"></asp:Label> /
                                            <asp:Label ID="lblPendingCount" runat="server" Text="0" CssClass="text-warning"></asp:Label>
                                        </h4>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <!-- Report DataTable -->
                        <div class="table-responsive dt-ext mt-4">
                            <asp:GridView ID="gvFactoryReport" runat="server" AutoGenerateColumns="false"
                                CssClass="datatable table table-bordered table-hover align-middle w-100"
                                EmptyDataText="No records found for the selected criteria."
                                ShowHeaderWhenEmpty="true">
                                <HeaderStyle CssClass="table-primary" />
                                <Columns>
                                    <asp:TemplateField HeaderText="S. No." ItemStyle-HorizontalAlign="Center" ItemStyle-Width="60px">
                                        <ItemTemplate>
                                            <asp:Label runat="server" Text="<%# Container.DataItemIndex + 1 %>"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:BoundField DataField="UserName" HeaderText="User ID" />
                                    <asp:BoundField DataField="EmployeeName" HeaderText="Employee Name" ItemStyle-Font-Bold="true" />
                                    <asp:BoundField DataField="DesignationName" HeaderText="Designation" />
                                    <asp:BoundField DataField="TaskDate" HeaderText="Date" />
                                    <asp:BoundField DataField="DayName" HeaderText="Day" />
                                    <asp:BoundField DataField="ShiftOrArea" HeaderText="Shift / Work Area" />
                                    <asp:BoundField DataField="TaskTitle" HeaderText="Task Title" />
                                    <asp:BoundField DataField="StartTime" HeaderText="Start Time" />
                                    <asp:BoundField DataField="EndTime" HeaderText="End Time" />

                                    <asp:TemplateField HeaderText="Hours" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <span class="badge bg-light text-primary border fw-bold">
                                                <%# Eval("WorkingHours") %> Hrs
                                            </span>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Status" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <%# GetStatusBadge(Eval("TaskStatus")) %>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Work Details / Remark">
                                        <ItemTemplate>
                                            <small class="text-muted"><%# Eval("TaskRemark") %></small>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentFooter" runat="Server">
    <script>
        function initReportPickers() {
            if (typeof flatpickr !== 'undefined') {
                $('.date-picker').each(function () {
                    if (this._flatpickr) this._flatpickr.destroy();
                    flatpickr(this, {
                        dateFormat: "d/m/Y",
                        allowInput: true,
                        disableMobile: true
                    });
                });
            }
        }

        $(document).ready(function () {
            initReportPickers();
            if ($('.select2').length > 0) {
                $('.select2').select2();
            }
            $(document).on('click', '.picker-trigger', function () {
                var $input = $(this).closest('.input-group').find('.date-picker');
                if ($input.length && $input[0]._flatpickr) {
                    $input[0]._flatpickr.open();
                } else {
                    $input.focus();
                }
            });
            if ($('.datatable tbody tr').length > 0 && $('.datatable tbody tr td').length > 1) {
                initCustomDataTable('.datatable', 'Factory_Daily_Work_Report', 'Daily Work Report (Office 2)', []);
            }
        });
    </script>
</asp:Content>
