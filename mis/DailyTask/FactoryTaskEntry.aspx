<%@ Page Language="C#" MasterPageFile="~/mis/MainMaster.master" AutoEventWireup="true" CodeFile="FactoryTaskEntry.aspx.cs" Inherits="mis_DailyTask_FactoryTaskEntry" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentHeader" runat="Server">
    <style>
        .required-star {
            color: #dc3545;
            font-weight: bold;
        }

        .factory-header {
            background: linear-gradient(135deg, #0d6e6e 0%, #145374 100%);
            color: #fff;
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

        /* Compact Timepicker Popup */
        .flatpickr-calendar.noCalendar,
        .flatpickr-calendar.hasTime.noCalendar {
            width: 220px !important;
            min-width: 220px !important;
            max-width: 220px !important;
            box-shadow: 0 4px 15px rgba(0, 0, 0, 0.18) !important;
            border-radius: 8px !important;
            border: 1px solid #ced4da !important;
            background: #ffffff !important;
            padding: 4px 6px !important;
        }

            .flatpickr-calendar.noCalendar .flatpickr-time {
                height: 42px !important;
                max-height: 42px !important;
                line-height: 42px !important;
                display: flex !important;
                align-items: center !important;
                justify-content: space-between !important;
                padding: 0 4px !important;
                overflow: visible !important;
            }

        .flatpickr-time .numInputWrapper {
            height: 34px !important;
            flex: 1 1 54px !important;
            min-width: 54px !important;
            border: 1px solid rgba(0, 0, 0, 0.15) !important;
            border-radius: 4px !important;
            background: #fff !important;
            margin: 0 2px !important;
        }

            .flatpickr-time .numInputWrapper span {
                opacity: 1 !important;
                visibility: visible !important;
                border: 1px solid rgba(0, 0, 0, 0.1) !important;
                background: #f8f9fa !important;
            }

        .flatpickr-time .flatpickr-am-pm {
            position: relative !important;
            display: inline-flex !important;
            visibility: visible !important;
            opacity: 1 !important;
            align-items: center !important;
            justify-content: center !important;
            font-weight: 700 !important;
            font-size: 13px !important;
            cursor: pointer !important;
            flex: 0 0 56px !important;
            width: 56px !important;
            min-width: 56px !important;
            height: 34px !important;
            line-height: 34px !important;
            border-radius: 4px !important;
            border: 1px solid rgba(0, 0, 0, 0.15) !important;
            background: #f8f9fa !important;
            color: #212529 !important;
            margin-left: 4px !important;
            user-select: none !important;
        }

        .time-picker {
            min-width: 96px !important;
            font-weight: 500;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentBody" runat="Server">
    <div class="container-fluid">
        <!-- Save Success Modal -->
        <div class="modal fade" id="saveSuccessModal" tabindex="-1" aria-labelledby="saveSuccessModalLabel" aria-hidden="true">
            <div class="modal-dialog modal-dialog-centered" style="max-width: 380px;">
                <div class="modal-content border-0 shadow-lg overflow-hidden">
                    <div class="modal-header border-0" style="background-color: #198754;">
                        <h5 class="modal-title text-white fw-semibold" style="color: #ffffff !important;" id="saveSuccessModalLabel">
                            <i class="fa fa-check-circle me-2"></i>Success
                        </h5>
                        <button type="button" class="btn-close btn-close-white" data-bs-dismiss="modal" aria-label="Close" onclick="closeSuccessPopup()"></button>
                    </div>
                    <div class="modal-body text-center py-4 px-4">
                        <div class="mb-3">
                            <i class="fa fa-check-circle" style="font-size: 3.25rem; color: #198754;"></i>
                        </div>
                        <p class="mb-0 fs-6 fw-semibold text-dark" id="saveSuccessModalText">Daily task saved successfully!</p>
                    </div>
                    <div class="modal-footer border-0 justify-content-center pb-4 pt-0">
                        <button type="button" class="btn px-4 text-white fw-semibold" style="background-color: #198754;" data-bs-dismiss="modal" onclick="closeSuccessPopup()">OK</button>
                    </div>
                </div>
            </div>
        </div>

        <div class="row">
            <div class="col-12">
                <asp:Label ID="lblMsg" runat="server" Text=""></asp:Label>

                <!-- Main Task Entry Card -->
                <div id="cardFactoryEntry" class="card mt-3 border-info shadow-sm">
                    <div class="card-header factory-header d-flex justify-content-between align-items-center flex-wrap py-3">
                        <div>
                            <h4 class="mb-1 d-block text-white">
                                <i class="fa fa-industry me-2 text-warning"></i>Daily Work Entry
                            </h4>
                            <small class="d-block text-white-50">Record your daily tasks, work timings, and task summary</small>
                        </div>
                        <div class="mt-2 mt-md-0 text-md-end">
                            <span class="badge bg-light text-dark px-3 py-2 fs-6 me-2">
                                <i class="fa fa-user me-1 text-primary"></i>
                                <asp:Label ID="lblEmployeeBadge" runat="server" Text="Staff"></asp:Label>
                            </span>
                            <span class="badge bg-warning text-dark px-3 py-2 fs-6">
                                <i class="fa fa-building-o me-1"></i>
                                <asp:Label ID="lblOfficeBadge" runat="server" Text="Industrial Unit"></asp:Label>
                            </span>
                        </div>
                    </div>

                    <div class="card-body">
                        <!-- Row 1: Task Date, Task Title, Shift / Work Area -->
                        <div class="row g-3">
                            <div class="col-xl-3 col-md-4 position-relative">
                                <div class="form-group mb-2">
                                    <label class="form-label fw-semibold">
                                        Task Date <span class="required-star">*</span>
                                    </label>
                                    <div class="input-group">
                                        <asp:TextBox ID="txtTaskDate" runat="server" CssClass="form-control date-picker"
                                            placeholder="DD/MM/YYYY" autocomplete="off"
                                            AutoPostBack="true" OnTextChanged="txtTaskDate_TextChanged"></asp:TextBox>
                                        <span class="input-group-text picker-trigger" style="cursor: pointer;"><i class="fa fa-calendar"></i></span>
                                    </div>
                                </div>
                            </div>

                            <div class="col-xl-5 col-md-8 position-relative">
                                <div class="form-group mb-2">
                                    <label class="form-label fw-semibold">
                                        Task Title / Work Name <span class="required-star">*</span>
                                    </label>
                                    <asp:TextBox ID="txtTaskTitle" runat="server" MaxLength="250" CssClass="form-control"
                                        placeholder="e.g., Production Inspection, Packaging & Dispatch, Machine Maintenance..." autocomplete="off"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-xl-4 col-md-6 position-relative">
                                <div class="form-group mb-2">
                                    <label class="form-label fw-semibold">
                                        Shift / Work Area
                                    </label>
                                    <asp:DropDownList ID="ddlShiftOrArea" runat="server" CssClass="form-select select2">
                                        <asp:ListItem Text="General Shift" Value="General Shift"></asp:ListItem>
                                        <asp:ListItem Text="Morning Shift" Value="Morning Shift"></asp:ListItem>
                                        <asp:ListItem Text="Afternoon Shift" Value="Afternoon Shift"></asp:ListItem>
                                        <asp:ListItem Text="Night Shift" Value="Night Shift"></asp:ListItem>
                                        <asp:ListItem Text="Production Floor" Value="Production Floor"></asp:ListItem>
                                        <asp:ListItem Text="Packaging & Dispatch" Value="Packaging & Dispatch"></asp:ListItem>
                                        <asp:ListItem Text="Quality Control" Value="Quality Control"></asp:ListItem>
                                        <asp:ListItem Text="Maintenance" Value="Maintenance"></asp:ListItem>
                                        <asp:ListItem Text="Store & Inventory" Value="Store & Inventory"></asp:ListItem>
                                        <asp:ListItem Text="Field / Other" Value="Field / Other"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>

                        <!-- Row 2: Start Time, End Time, Working Hours, Status -->
                        <div class="row g-3 mt-1">
                            <div class="col-xl-3 col-md-4 position-relative">
                                <div class="form-group mb-2">
                                    <label class="form-label fw-semibold">
                                        Start Time <span class="required-star">*</span>
                                    </label>
                                    <div class="input-group">
                                        <asp:TextBox ID="txtStartTime" runat="server" CssClass="form-control time-picker"
                                            placeholder="hh:mm AM" autocomplete="off" onchange="calculateHoursClient();"></asp:TextBox>
                                        <span class="input-group-text picker-trigger" style="cursor: pointer;"><i class="fa fa-clock-o"></i></span>
                                    </div>
                                </div>
                            </div>

                            <div class="col-xl-3 col-md-4 position-relative">
                                <div class="form-group mb-2">
                                    <label class="form-label fw-semibold">
                                        End Time <span class="required-star">*</span>
                                    </label>
                                    <div class="input-group">
                                        <asp:TextBox ID="txtEndTime" runat="server" CssClass="form-control time-picker"
                                            placeholder="hh:mm PM" autocomplete="off" onchange="calculateHoursClient();"></asp:TextBox>
                                        <span class="input-group-text picker-trigger" style="cursor: pointer;"><i class="fa fa-clock-o"></i></span>
                                    </div>
                                </div>
                            </div>

                            <div class="col-xl-2 col-md-4 position-relative">
                                <div class="form-group mb-2">
                                    <label class="form-label fw-semibold">
                                        Working Hours
                                    </label>
                                    <asp:TextBox ID="txtWorkingHours" runat="server"
                                        CssClass="form-control bg-light text-primary fw-bold text-center"
                                        ReadOnly="true" placeholder="0.00 Hrs"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-xl-4 col-md-6 position-relative">
                                <div class="form-group mb-2">
                                    <label class="form-label fw-semibold">
                                        Task Status <span class="required-star">*</span>
                                    </label>
                                    <asp:DropDownList ID="ddlTaskStatus" runat="server" CssClass="form-select select2">
                                        <asp:ListItem Text="Select Status" Value="0"></asp:ListItem>
                                        <asp:ListItem Text="Complete" Value="Complete"></asp:ListItem>
                                        <asp:ListItem Text="Partially Complete" Value="Partially Complete"></asp:ListItem>
                                        <asp:ListItem Text="Pending" Value="Pending"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>

                        <!-- Row 3: Task Remark -->
                        <div class="row g-3 mt-1">
                            <div class="col-12 position-relative">
                                <div class="form-group mb-2">
                                    <label class="form-label fw-semibold">
                                        Task Details / Remark <span class="required-star">*</span>
                                    </label>
                                    <asp:TextBox ID="txtTaskRemark" runat="server" TextMode="MultiLine" Rows="3" MaxLength="2000"
                                        CssClass="form-control"
                                        placeholder="Describe the work performed, production output, issues resolved, or notes..."></asp:TextBox>
                                </div>
                            </div>
                        </div>

                        <!-- Action Buttons -->
                        <div class="row mt-3">
                            <div class="col-12 d-flex justify-content-end gap-2">
                                <asp:Button ID="btnSave" runat="server" Text="Save Task" CssClass="btn btn-success px-4"
                                    OnClick="btnSave_Click" />
                                <asp:Button ID="btnCancelEdit" runat="server" Text="Cancel Edit" CssClass="btn btn-outline-danger px-3"
                                    Visible="false" OnClick="btnCancelEdit_Click" />
                                <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-outline-secondary px-4"
                                    OnClick="btnClear_Click" />
                            </div>
                        </div>
                    </div>
                </div>

                <!-- Saved Entries Table for Selected Date -->
                <div class="card mt-4 shadow-sm">
                    <div class="card-header bg-light d-flex justify-content-between align-items-center flex-wrap">
                        <h5 class="mb-0 text-dark">
                            <i class="fa fa-list-alt text-primary me-2"></i>Saved Daily Work Entries
                            (<asp:Label ID="lblSelectedDateHeading" runat="server"></asp:Label>)
                        </h5>
                        <div>
                            <span class="badge bg-primary px-3 py-2 fs-6 me-2">
                                Tasks: <asp:Label ID="lblTaskCount" runat="server" Text="0"></asp:Label>
                            </span>
                            <span class="badge bg-success px-3 py-2 fs-6">
                                Total Hours: <asp:Label ID="lblTotalHours" runat="server" Text="0.00"></asp:Label> Hrs
                            </span>
                        </div>
                    </div>

                    <div class="card-body">
                        <div class="table-responsive">
                            <asp:GridView ID="gvFactoryTasks" runat="server" AutoGenerateColumns="false"
                                CssClass="table table-bordered table-hover align-middle w-100"
                                EmptyDataText="No task recorded for the selected date."
                                OnRowCommand="gvFactoryTasks_RowCommand" ShowHeaderWhenEmpty="true">
                                <HeaderStyle CssClass="table-primary" />
                                <Columns>
                                    <asp:TemplateField HeaderText="S. No." ItemStyle-HorizontalAlign="Center" ItemStyle-Width="60px">
                                        <ItemTemplate>
                                            <asp:Label runat="server" Text="<%# Container.DataItemIndex + 1 %>"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:BoundField DataField="TaskDate" HeaderText="Date" ItemStyle-Width="105px" />
                                    <asp:BoundField DataField="TaskTitle" HeaderText="Task Title" ItemStyle-Font-Bold="true" />
                                    <asp:BoundField DataField="ShiftOrArea" HeaderText="Shift / Work Area" />

                                    <asp:TemplateField HeaderText="Timings">
                                        <ItemTemplate>
                                            <span class="text-nowrap">
                                                <i class="fa fa-clock-o text-muted me-1"></i>
                                                <%# Eval("StartTime") %> - <%# Eval("EndTime") %>
                                            </span>
                                        </ItemTemplate>
                                    </asp:TemplateField>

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

                                    <asp:TemplateField HeaderText="Task Details / Remark">
                                        <ItemTemplate>
                                            <small class="text-muted"><%# Eval("TaskRemark") %></small>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Action" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="110px">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="btnEdit" runat="server" CommandName="EditTask"
                                                CommandArgument='<%# Eval("TaskId") %>' ToolTip="Edit"
                                                CssClass="btn btn-sm btn-outline-primary me-1">
                                                <i class="fa fa-edit"></i>
                                            </asp:LinkButton>
                                            <asp:LinkButton ID="btnDelete" runat="server" CommandName="DeleteTask"
                                                CommandArgument='<%# Eval("TaskId") %>' ToolTip="Delete"
                                                CssClass="btn btn-sm btn-outline-danger"
                                                OnClientClick="return confirm('Are you sure you want to delete this task?');">
                                                <i class="fa fa-trash"></i>
                                            </asp:LinkButton>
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
        function closeSuccessPopup() {
            var modalEl = document.getElementById('saveSuccessModal');
            if (modalEl && window.bootstrap && bootstrap.Modal) {
                var inst = bootstrap.Modal.getInstance(modalEl);
                if (inst) { inst.hide(); return; }
            }
            if (window.jQuery && $('#saveSuccessModal').modal) {
                $('#saveSuccessModal').modal('hide');
            }
        }

        function showSuccessPopup(message) {
            var msgEl = document.getElementById('saveSuccessModalText');
            var modalEl = document.getElementById('saveSuccessModal');
            if (msgEl && message) msgEl.textContent = message;
            if (modalEl && window.bootstrap && bootstrap.Modal) {
                bootstrap.Modal.getOrCreateInstance(modalEl).show();
            } else if (modalEl && window.jQuery && $('#saveSuccessModal').modal) {
                $('#saveSuccessModal').modal('show');
            }
        }

        function parseTimeToHoursAndMinutes(timeStr) {
            if (!timeStr) return null;
            timeStr = timeStr.trim();
            var isPM = timeStr.toUpperCase().indexOf('PM') > -1;
            var isAM = timeStr.toUpperCase().indexOf('AM') > -1;
            var cleanTime = timeStr.replace(/AM|PM/gi, '').trim();
            var parts = cleanTime.split(':');
            if (parts.length < 2) return null;
            var h = parseInt(parts[0], 10);
            var m = parseInt(parts[1], 10);
            if (isNaN(h) || isNaN(m)) return null;
            if (isPM && h < 12) h += 12;
            if (isAM && h === 12) h = 0;
            return { hours: h, minutes: m };
        }

        function formatHoursMinutesTo12Hr(hours24, minutes) {
            var period = hours24 >= 12 ? 'PM' : 'AM';
            var h12 = hours24 % 12;
            if (h12 === 0) h12 = 12;
            return (h12 < 10 ? '0' : '') + h12 + ':' + (minutes < 10 ? '0' : '') + minutes + ' ' + period;
        }

        function ensureAmPmSync(instance) {
            if (!instance || !instance.latestSelectedDateObj) return;
            var dt = instance.latestSelectedDateObj;
            instance.input.value = formatHoursMinutesTo12Hr(dt.getHours(), dt.getMinutes());
            if (instance.amPM) {
                instance.amPM.textContent = dt.getHours() >= 12 ? 'PM' : 'AM';
            }
        }

        function calculateHoursClient() {
            try {
                var sTimeStr = document.getElementById('<%= txtStartTime.ClientID %>').value;
                var eTimeStr = document.getElementById('<%= txtEndTime.ClientID %>').value;
                var txtHours = document.getElementById('<%= txtWorkingHours.ClientID %>');
                if (!sTimeStr || !eTimeStr || !txtHours) return;

                var sTime = parseTimeToHoursAndMinutes(sTimeStr);
                var eTime = parseTimeToHoursAndMinutes(eTimeStr);
                if (!sTime || !eTime) return;

                var startDt = new Date(2000, 0, 1, sTime.hours, sTime.minutes, 0);
                var endDt = new Date(2000, 0, 1, eTime.hours, eTime.minutes, 0);
                var diffMs = endDt - startDt;
                if (diffMs > 0) {
                    txtHours.value = (diffMs / (1000 * 60 * 60)).toFixed(2) + " Hrs";
                } else {
                    txtHours.value = "0.00 Hrs";
                }
            } catch (e) { }
        }

        function initFactoryPickers() {
            if (typeof flatpickr === 'undefined') return;

            $('.date-picker').each(function () {
                if (this._flatpickr) this._flatpickr.destroy();
                flatpickr(this, {
                    dateFormat: "d/m/Y",
                    maxDate: "today",
                    allowInput: true,
                    disableMobile: true
                });
            });

            $('.time-picker').each(function () {
                var input = this;
                if (input._flatpickr) input._flatpickr.destroy();
                var currentVal = (input.value || '').trim();
                var parsed = parseTimeToHoursAndMinutes(currentVal);
                var defaultDateObj = parsed ? new Date(2000, 0, 1, parsed.hours, parsed.minutes, 0) : undefined;
                if (parsed) {
                    input.value = formatHoursMinutesTo12Hr(parsed.hours, parsed.minutes);
                }

                flatpickr(input, {
                    enableTime: true,
                    noCalendar: true,
                    dateFormat: "h:i K",
                    time_24hr: false,
                    minuteIncrement: 5,
                    allowInput: true,
                    disableMobile: true,
                    defaultDate: defaultDateObj,
                    onReady: function (s, d, inst) { ensureAmPmSync(inst); },
                    onOpen: function (s, d, inst) { ensureAmPmSync(inst); },
                    onValueUpdate: function (s, d, inst) { ensureAmPmSync(inst); calculateHoursClient(); },
                    onChange: function (s, d, inst) { ensureAmPmSync(inst); calculateHoursClient(); },
                    onClose: function (s, d, inst) { ensureAmPmSync(inst); calculateHoursClient(); }
                });
            });
        }

        $(document).ready(function () {
            initFactoryPickers();
            if ($('.select2').length > 0) {
                $('.select2').select2();
            }
            $(document).on('click', '.picker-trigger', function () {
                var $input = $(this).closest('.input-group').find('.date-picker, .time-picker');
                if ($input.length && $input[0]._flatpickr) {
                    $input[0]._flatpickr.open();
                } else {
                    $input.focus();
                }
            });
            calculateHoursClient();
        });
    </script>
</asp:Content>
