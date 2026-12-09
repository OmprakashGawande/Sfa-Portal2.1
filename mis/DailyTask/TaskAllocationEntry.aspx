<%@ Page Language="C#" MasterPageFile="~/mis/MainMaster.master" AutoEventWireup="true" CodeFile="TaskAllocationEntry.aspx.cs" Inherits="mis_DailyTask_TaskAllocationEntry" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentHeader" runat="Server">
    <style>
        .badge-ticket-a {
            background-color: #0d6efd;
            color: #fff;
        }

        .badge-ticket-b {
            background-color: #6f42c1;
            color: #fff;
        }

        .badge-ticket-c {
            background-color: #0dcaf0;
            color: #000;
        }

        .badge-ticket-d {
            background-color: #fd7e14;
            color: #fff;
        }

        .badge-ticket-e {
            background-color: #20c997;
            color: #fff;
        }

        .badge-ticket-f {
            background-color: #d63384;
            color: #fff;
        }

        .badge-status-complete {
            background-color: #198754;
            color: #fff;
            font-weight: 600;
            padding: 5px 10px;
            border-radius: 4px;
        }

        .badge-status-partial {
            background-color: #0dcaf0;
            color: #000;
            font-weight: 600;
            padding: 5px 10px;
            border-radius: 4px;
        }

        .badge-status-pending {
            background-color: #ffc107;
            color: #000;
            font-weight: 600;
            padding: 5px 10px;
            border-radius: 4px;
        }

        .progress-meter {
            height: 12px;
            border-radius: 6px;
            overflow: hidden;
            background-color: #e9ecef;
        }

        .calc-box {
            background-color: #eef2ff;
            border-left: 4px solid #7366ff;
            padding: 10px 15px;
            border-radius: 4px;
            margin-bottom: 15px;
        }

        .required-star {
            color: #dc3545;
            font-weight: bold;
        }

        .text-high-priority,
        textarea.text-high-priority,
        textarea.form-control.text-high-priority {
            color: #dc3545 !important;
            font-weight: 600 !important;
            border-color: #dc3545 !important;
        }

        /* High Priority Complete Row Red */
        .row-high-priority,
        .row-high-priority > td,
        .row-high-priority > th {
            background-color: #f8d7da !important;
            color: #491217 !important;
        }

            .row-high-priority:hover,
            .row-high-priority:hover > td {
                background-color: #f1b0b7 !important;
                color: #2c0b0e !important;
            }

            .row-high-priority a,
            .row-high-priority .btn {
                opacity: 1 !important;
            }

        /* Compact Timepicker Popup (Leaves Date Calendar intact) */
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

        /* Make Hours & Minutes Arrows Always Visible */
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

                .flatpickr-time .numInputWrapper span:hover {
                    background: #e2e6ea !important;
                }

                .flatpickr-time .numInputWrapper span.arrowUp:after {
                    border-bottom-color: #333 !important;
                }

                .flatpickr-time .numInputWrapper span.arrowDown:after {
                    border-top-color: #333 !important;
                }

        /* AM/PM Box with Clear Up/Down Arrows */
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
            padding-right: 14px !important;
            border-radius: 4px !important;
            border: 1px solid rgba(0, 0, 0, 0.15) !important;
            background: #f8f9fa !important;
            color: #212529 !important;
            margin-left: 4px !important;
            user-select: none !important;
        }

        .time-picker {
            min-width: 96px !important;
            padding-left: 8px !important;
            padding-right: 6px !important;
            font-weight: 500;
        }

        /* Balanced 5-column desktop grid for Row 1 (Meta) & Row 2 (Dates/Times/Hours) */
        .task-entry-grid {
            display: flex;
            flex-wrap: wrap;
            gap: 12px;
        }

        .task-col {
            flex: 1 1 180px;
            min-width: 0;
        }

        @media (min-width: 1200px) {
            .task-col-proj {
                flex: 0 0 calc(24% - 10px);
                max-width: calc(24% - 10px);
            }

            .task-col-alloc {
                flex: 0 0 calc(22% - 10px);
                max-width: calc(22% - 10px);
            }

            .task-col-prio {
                flex: 0 0 calc(18% - 10px);
                max-width: calc(18% - 10px);
            }

            .task-col-ticket {
                flex: 0 0 calc(20% - 10px);
                max-width: calc(20% - 10px);
            }

            .task-col-status {
                flex: 0 0 calc(16% - 10px);
                max-width: calc(16% - 10px);
            }

            .task-col-dt {
                flex: 0 0 calc(22% - 10px);
                max-width: calc(22% - 10px);
            }

            .task-col-tm {
                flex: 0 0 calc(22% - 10px);
                max-width: calc(22% - 10px);
            }

            .task-col-hrs {
                flex: 0 0 calc(12% - 8px);
                max-width: calc(12% - 8px);
            }
        }

        #cardMain .form-label {
            font-size: 0.875rem;
            font-weight: 600;
            margin-bottom: 0.35rem;
        }

        #cardMain .input-group-text.picker-trigger {
            padding: 0.375rem 0.6rem;
        }

        .flatpickr-time .flatpickr-am-pm:hover {
            background: #e2e6ea !important;
            border-color: #adb5bd !important;
        }

        /* Up/Down Arrow Triangles on AM/PM */
        .flatpickr-time .flatpickr-am-pm::before {
            content: "" !important;
            position: absolute !important;
            right: 4px !important;
            top: 9px !important;
            width: 0 !important;
            height: 0 !important;
            border-left: 3.5px solid transparent !important;
            border-right: 3.5px solid transparent !important;
            border-bottom: 4px solid #495057 !important;
        }

        .flatpickr-time .flatpickr-am-pm::after {
            content: "" !important;
            position: absolute !important;
            right: 4px !important;
            bottom: 9px !important;
            width: 0 !important;
            height: 0 !important;
            border-left: 3.5px solid transparent !important;
            border-right: 3.5px solid transparent !important;
            border-top: 4px solid #495057 !important;
        }

        /* =========================================================
           Alert Message Box Styles (Full Visibility at 150% Zoom & Mobile)
           ========================================================= */
        #lblMsg,
        span[id$='lblMsg'],
        #ctl00_ContentBody_lblMsg {
            display: block;
            width: 100%;
        }

            .alert,
            .alert-dismissible,
            #lblMsg .alert,
            span[id$='lblMsg'] .alert {
                display: flex !important;
                align-items: flex-start !important;
                position: relative !important;
                width: 100% !important;
                max-width: 100% !important;
                padding: 12px 45px 12px 16px !important;
                margin-top: 10px !important;
                margin-bottom: 15px !important;
                border-radius: 6px !important;
                overflow: visible !important;
                box-shadow: 0 2px 6px rgba(0, 0, 0, 0.06) !important;
            }

                .alert i,
                .alert svg,
                .alert [data-feather] {
                    flex-shrink: 0 !important;
                    margin-right: 12px !important;
                    margin-top: 2px !important;
                    font-size: 18px !important;
                    width: 20px !important;
                    height: 20px !important;
                    line-height: 1.2 !important;
                }

                .alert p,
                .alert-dismissible p,
                .alert strong ~ p,
                #lblMsg .alert p,
                span[id$='lblMsg'] .alert p {
                    flex: 1 1 auto !important;
                    min-width: 0 !important;
                    max-width: 100% !important;
                    width: 100% !important;
                    white-space: normal !important;
                    overflow: visible !important;
                    text-overflow: clip !important;
                    word-break: break-word !important;
                    overflow-wrap: break-word !important;
                    line-height: 1.55 !important;
                    font-size: 14px !important;
                    margin: 0 !important;
                    padding: 0 !important;
                    display: block !important;
                }

                .alert strong,
                .alert-dismissible strong {
                    font-weight: 700 !important;
                    font-size: 14.5px !important;
                    display: inline-block !important;
                    margin-bottom: 3px !important;
                }

                .alert-dismissible .btn-close {
                    position: absolute !important;
                    top: 12px !important;
                    right: 12px !important;
                    padding: 6px !important;
                    margin: 0 !important;
                    opacity: 0.7 !important;
                    cursor: pointer !important;
                    z-index: 5 !important;
                }

                    .alert-dismissible .btn-close:hover {
                        opacity: 1 !important;
                    }

        /* Confirmation Modal Alert Text Wrapping at 150% Zoom */
        #myModal .modal-dialog {
            max-width: 95vw !important;
        }

        #lblPopupAlert {
            word-break: break-word !important;
            white-space: normal !important;
            line-height: 1.5 !important;
        }

        /* Responsive overrides for zoom levels (125%, 150%, 175%) and all screens */
        @media (max-width: 1400px), (max-width: 1280px), (max-width: 991px), (max-width: 768px), (max-width: 575px) {
            .alert-dismissible p,
            .alert p,
            .alert-dismissible strong ~ p,
            #lblMsg .alert p,
            span[id$='lblMsg'] .alert p {
                max-width: 100% !important;
                white-space: normal !important;
                overflow: visible !important;
                text-overflow: clip !important;
                word-break: break-word !important;
                overflow-wrap: break-word !important;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentBody" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <div class="container-fluid">
        <!-- Save Confirmation Modal -->
        <div class="modal fade" id="myModal" tabindex="-1" role="dialog" aria-labelledby="myModalLabel" aria-hidden="true">
            <div style="display: table; height: 100%; width: 100%;">
                <div class="modal-dialog" style="width: 360px; display: table-cell; vertical-align: middle;">
                    <div class="modal-content" style="width: inherit; height: inherit; margin: 0 auto;">
                        <div class="modal-header" style="background-color: #d7c9988c;">
                            <span class="modal-title f-15" style="float: left;" id="myModalLabel">Confirmation</span>
                            <button type="button" class="btn-close py-0 white" data-bs-dismiss="modal" aria-label="Close" data-dismiss="modal">
                            </button>
                        </div>
                        <div class="clearfix"></div>
                        <div class="modal-body">
                            <p>
                                <i class="fa fa-question-circle fa-2x text-warning me-2" style="vertical-align: middle;"></i>
                                <asp:Label ID="lblPopupAlert" runat="server" Text="Are you sure you want to save all added task(s)?"></asp:Label>
                            </p>
                        </div>
                        <div class="modal-footer">
                            <asp:Button runat="server" CssClass="btn btn-success" Text="Yes, Save Now" ID="btnYes" OnClick="btnConfirmSave_Click" />
                            <button type="button" class="btn btn-secondary" data-bs-dismiss="modal" onclick="closePopup('#myModal')">
                                No
                           
                            </button>
                        </div>
                        <div class="clearfix"></div>
                    </div>
                </div>
            </div>
        </div>

        <!-- Save Success Modal -->
        <div class="modal fade" id="saveSuccessModal" tabindex="-1" aria-labelledby="saveSuccessModalLabel" aria-hidden="true">
            <div class="modal-dialog modal-dialog-centered" style="max-width: 380px;">
                <div class="modal-content border-0 shadow-lg overflow-hidden">
                    <div class="modal-header border-0" style="background-color: #198754;">
                        <h5 class="modal-title text-white fw-semibold" style="color: #ffffff !important;" id="saveSuccessModalLabel">
                            <i class="fa fa-check-circle me-2"></i>Success
                        </h5>
                        <button type="button" class="btn-close btn-close-white" data-bs-dismiss="modal" aria-label="Close" onclick="closePopup('#saveSuccessModal')"></button>
                    </div>
                    <div class="modal-body text-center py-4 px-4">
                        <div class="mb-3">
                            <i class="fa fa-check-circle" style="font-size: 3.25rem; color: #198754;"></i>
                        </div>
                        <p class="mb-0 fs-6 fw-semibold text-dark" id="saveSuccessModalText">Daily task saved successfully!</p>
                    </div>
                    <div class="modal-footer border-0 justify-content-center pb-4 pt-0">
                        <button type="button" class="btn px-4 text-white fw-semibold" style="background-color: #198754;" data-bs-dismiss="modal" onclick="closePopup('#saveSuccessModal')">OK</button>
                    </div>
                </div>
            </div>
        </div>

        <div class="row">
            <div class="col-sm-12">
                <asp:Label ID="lblMsg" runat="server" Text=""></asp:Label>

                <!-- Main Form Card -->
                <div id="cardMain" class="card mt-3 border-warning">
                    <div class="card-header d-flex justify-content-between align-items-center flex-wrap">
                        <div>
                            <h4 class="mb-1 d-block text-white"><i class="fa fa-pencil-square-o me-2 text-warning"></i>Fill Daily Task</h4>
                            <small class="d-block text-white-50">Allocate tasks with multi-add and 8-hour daily limit check</small>
                        </div>
                        <div class="mt-2 mt-md-0">
                            <span class="badge bg-warning text-dark px-3 py-2 fs-6">
                                <i class="fa fa-clock-o me-1"></i>Max 8 Hours / Day Limit
                            </span>
                        </div>
                    </div>

                    <div class="card-body">
                        <!-- Row 1 (Async UpdatePanel): Project, Requirement Point, Priority, Assignee, Ticket Type & Status -->
                        <asp:UpdatePanel ID="upTaskMeta" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <div class="row g-3">
                                    <!-- 1. Project Name -->
                                    <div class="col-xl-4 col-md-6 position-relative">
                                        <div class="form-group mb-1">
                                            <label class="form-label">
                                                Project Name <span class="required-star">*</span>
                                            </label>
                                            <asp:DropDownList ID="ddlProject" runat="server" CssClass="form-select select2" AutoPostBack="true" OnSelectedIndexChanged="ddlProject_SelectedIndexChanged">
                                            </asp:DropDownList>
                                        </div>
                                    </div>

                                    <!-- 2. Requirement Point -->
                                    <div class="col-xl-4 col-md-6 position-relative">
                                        <div class="form-group mb-1">
                                            <label class="form-label">
                                                Requirement Point <span id="reqPointStar" runat="server" class="required-star">*</span>
                                            </label>
                                            <asp:DropDownList ID="ddlRequirementPoint" runat="server" CssClass="form-select select2" AutoPostBack="true" OnSelectedIndexChanged="ddlRequirementPoint_SelectedIndexChanged">
                                            </asp:DropDownList>
                                        </div>
                                    </div>

                                    <!-- 3. Priority -->
                                    <div class="col-xl-4 col-md-6 position-relative">
                                        <div class="form-group mb-1">
                                            <label class="form-label">
                                                Priority <span class="required-star">*</span>
                                            </label>
                                            <asp:DropDownList ID="ddlPriority" runat="server" CssClass="form-select select2" AutoPostBack="true" OnSelectedIndexChanged="ddlPriority_SelectedIndexChanged" onchange="updateActivityColor();">
                                            </asp:DropDownList>
                                        </div>
                                    </div>

                                    <!-- 4. Allocated / Assignee -->
                                    <div class="col-xl-4 col-md-6 position-relative">
                                        <div class="form-group mb-1">
                                            <label class="form-label">
                                                Allocated / Assignee <span class="required-star">*</span>
                                            </label>
                                            <asp:DropDownList ID="ddlAllocated" runat="server" CssClass="form-select select2">
                                            </asp:DropDownList>
                                        </div>
                                    </div>

                                    <!-- 5. Ticket Type -->
                                    <div class="col-xl-4 col-md-6 position-relative">
                                        <div class="form-group mb-1">
                                            <label class="form-label">
                                                Ticket Type <span class="required-star">*</span>
                                            </label>
                                            <asp:DropDownList ID="ddlTicketType" runat="server" CssClass="form-select select2">
                                                <asp:ListItem Text="Select Ticket Type" Value="0"></asp:ListItem>
                                                <asp:ListItem Text="Support" Value="Support"></asp:ListItem>
                                                <asp:ListItem Text="On going Development" Value="Ongoing Development"></asp:ListItem>
                                                <asp:ListItem Text="Enhancement" Value="Enhancement"></asp:ListItem>
                                                <asp:ListItem Text="Production Support" Value="Production Support"></asp:ListItem>
                                                <asp:ListItem Text="Production Development" Value="Production Development"></asp:ListItem>
                                                <asp:ListItem Text="CR Activity" Value="CR Activity"></asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>

                                    <!-- 6. Status -->
                                    <div class="col-xl-4 col-md-6 position-relative">
                                        <div class="form-group mb-1">
                                            <label class="form-label">
                                                Status <span class="required-star">*</span>
                                            </label>
                                            <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select select2">
                                                <asp:ListItem Text="Select Status" Value="0"></asp:ListItem>
                                                <asp:ListItem Text="Complete" Value="Complete"></asp:ListItem>
                                                <asp:ListItem Text="Partially Complete" Value="Partially Complete"></asp:ListItem>
                                                <asp:ListItem Text="Pending" Value="Pending"></asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                </div>
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="ddlProject" EventName="SelectedIndexChanged" />
                                <asp:AsyncPostBackTrigger ControlID="ddlRequirementPoint" EventName="SelectedIndexChanged" />
                                <asp:AsyncPostBackTrigger ControlID="ddlPriority" EventName="SelectedIndexChanged" />
                            </Triggers>
                        </asp:UpdatePanel>

                        <!-- Row 2: Dates, Times & Working Hours (Static outside UpdatePanel so selected times never reset) -->
                        <div class="task-entry-grid mt-2">
                            <!-- 6. Start Date -->
                            <div class="task-col task-col-dt position-relative">
                                <div class="form-group mb-2">
                                    <label class="form-label">
                                        Start Date <span class="required-star">*</span>
                                    </label>
                                    <div class="input-group">
                                        <asp:TextBox ID="txtStartDate" runat="server" CssClass="form-control date-picker" placeholder="DD/MM/YYYY" autocomplete="off" onchange="calculateHoursClient();"></asp:TextBox>
                                        <span class="input-group-text picker-trigger" style="cursor: pointer;"><i class="fa fa-calendar"></i></span>
                                    </div>
                                </div>
                            </div>

                            <!-- 7. Start Time (12hr AM/PM format) -->
                            <div class="task-col task-col-tm position-relative">
                                <div class="form-group mb-2">
                                    <label class="form-label">
                                        Start Time <span class="required-star">*</span>
                                    </label>
                                    <div class="input-group">
                                        <asp:TextBox ID="txtStartTime" runat="server" Text="09:30 AM" CssClass="form-control time-picker" placeholder="hh:mm AM" autocomplete="off" onchange="calculateHoursClient();"></asp:TextBox>
                                        <span class="input-group-text picker-trigger" style="cursor: pointer;"><i class="fa fa-clock-o"></i></span>
                                    </div>
                                </div>
                            </div>

                            <!-- 8. End Date -->
                            <div class="task-col task-col-dt position-relative">
                                <div class="form-group mb-2">
                                    <label class="form-label">
                                        End Date <span class="required-star">*</span>
                                    </label>
                                    <div class="input-group">
                                        <asp:TextBox ID="txtEndDate" runat="server" CssClass="form-control date-picker" placeholder="DD/MM/YYYY" autocomplete="off" onchange="calculateHoursClient();"></asp:TextBox>
                                        <span class="input-group-text picker-trigger" style="cursor: pointer;"><i class="fa fa-calendar"></i></span>
                                    </div>
                                </div>
                            </div>

                            <!-- 9. End Time (12hr AM/PM format) -->
                            <div class="task-col task-col-tm position-relative">
                                <div class="form-group mb-2">
                                    <label class="form-label">
                                        End Time <span class="required-star">*</span>
                                    </label>
                                    <div class="input-group">
                                        <asp:TextBox ID="txtEndTime" runat="server" Text="05:30 PM" CssClass="form-control time-picker" placeholder="hh:mm PM" autocomplete="off" onchange="calculateHoursClient();"></asp:TextBox>
                                        <span class="input-group-text picker-trigger" style="cursor: pointer;"><i class="fa fa-clock-o"></i></span>
                                    </div>
                                </div>
                            </div>

                            <!-- 10. Working Hours (Auto Calculated) -->
                            <div class="task-col task-col-hrs position-relative">
                                <div class="form-group mb-2">
                                    <label class="form-label">
                                        Hours
                                    </label>
                                    <asp:TextBox ID="txtWorkingHours" runat="server" CssClass="form-control bg-light text-primary fw-bold text-center px-1" ReadOnly="true" placeholder="00:00 Hrs"></asp:TextBox>
                                </div>
                            </div>
                        </div>

                        <!-- Input Fields Row 3: Remark (Large Textarea) -->
                        <div class="row g-3 mt-1">
                            <div class="col-12 position-relative">
                                <div class="form-group">
                                    <label class="form-label font-weight-bold">
                                        Activity Performed <span class="required-star">*</span>
                                    </label>
                                    <asp:TextBox ID="txtRemark" runat="server" TextMode="MultiLine" Rows="3" MaxLength="1500" CssClass="form-control" placeholder="Enter detailed remarks, task requirements, implementation details or notes..."></asp:TextBox>
                                </div>
                            </div>
                        </div>

                        <!-- Add Button & Calculation Hint -->
                        <div class="row mt-3">
                            <div class="col-12 d-flex justify-content-between align-items-center flex-wrap">
                                <div class="text-muted small">
                                </div>
                                <div class="mt-2 mt-md-0">
                                    <asp:Button ID="btnAddRow" runat="server" Text="+ Add Task to List" CssClass="btn btn-success px-4" OnClick="btnAddRow_Click" />
                                    <asp:Button ID="btnCancelEdit" runat="server" Text="Cancel Edit" CssClass="btn btn-outline-danger px-3 ms-2" Visible="false" OnClick="btnCancelEdit_Click" />
                                    <asp:Button ID="btnClearInput" runat="server" Text="Clear Fields" CssClass="btn btn-outline-secondary ms-2" OnClick="btnClearInput_Click" />
                                </div>
                            </div>
                        </div>

                        <hr class="my-4" />

                        <!-- Multi-Add Staged Grid Section -->
                        <div class="row mb-3 align-items-center">
                            <div class="col-md-6">
                                <h5 class="mb-0 text-dark">
                                    <i class="fa fa-list-ol text-primary me-2"></i>Added Tasks List (<asp:Label ID="lblAddedCount" runat="server" Text="0"></asp:Label>)
                                </h5>
                            </div>
                            <div class="col-md-6 text-md-end mt-2 mt-md-0">
                                <span class="badge bg-light text-dark border p-2 fs-6">Total Working Hours: <strong class="text-primary">
                                    <asp:Label ID="lblTotalStagedHours" runat="server" Text="00:00"></asp:Label>
                                    Hrs</strong> / 08:00 Hrs
                                </span>
                            </div>
                        </div>

                        <!-- Staged Tasks GridView -->
                        <div class="table-responsive">
                            <asp:GridView ID="gvAddedTasks" runat="server" AutoGenerateColumns="false"
                                CssClass="table table-bordered table-hover w-100"
                                EmptyDataText="No tasks added yet. Fill the fields above and click '+ Add Task to List'."
                                OnRowCommand="gvAddedTasks_RowCommand" OnRowDataBound="gvAddedTasks_RowDataBound" ShowHeaderWhenEmpty="true">
                                <HeaderStyle CssClass="table-primary" />
                                <Columns>
                                    <asp:TemplateField HeaderText="S. No." ItemStyle-HorizontalAlign="Center" ItemStyle-Width="50px">
                                        <ItemTemplate>
                                            <asp:Label runat="server" Text="<%# Container.DataItemIndex + 1 %>"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:BoundField DataField="ProjectName" HeaderText="Project Name" ItemStyle-Font-Bold="true" />
                                    <asp:BoundField DataField="RequirementPoint" HeaderText="Requirement Point" />

                                    <asp:TemplateField HeaderText="Ticket Type">
                                        <ItemTemplate>
                                            <span class='badge <%# GetTicketTypeClass(Eval("TicketType")) %>'>
                                                <%# Eval("TicketType") %>
                                            </span>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Priority" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <span class='badge <%# GetPriorityClass(Eval("Priority")) %>'>
                                                <%# Eval("Priority") %>
                                            </span>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Start Date & Time">
                                        <ItemTemplate>
                                            <i class="fa fa-calendar me-1 text-muted"></i><%# Eval("StartDate") %>
                                            <span class="text-muted"><i class="fa fa-clock-o ms-1"></i><%# Eval("StartTime") %></span>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="End Date & Time">
                                        <ItemTemplate>
                                            <i class="fa fa-calendar me-1 text-muted"></i><%# Eval("EndDate") %>
                                            <span class="text-muted"><i class="fa fa-clock-o ms-1"></i><%# Eval("EndTime") %></span>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Working Hours" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <span class="badge bg-light-success text-success font-weight-bold fs-6">
                                                <i class="fa fa-clock-o me-1"></i><%# FormatWorkingHoursDisplay(Eval("WorkingHours")) %> Hrs
                                            </span>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:BoundField DataField="Allocated" HeaderText="Allocated / Assignee" />

                                    <asp:TemplateField HeaderText="Status" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <%# GetStatusBadge(Eval("TaskStatus")) %>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Activity Performed / Remark">
                                        <ItemTemplate>
                                            <small class='<%# Eval("Priority") != null && (Eval("Priority").ToString().ToLower().Contains("high") || Eval("Priority").ToString().ToLower().Contains("critical")) ? "text-danger fw-bold" : "text-muted" %>'><%# Eval("Remark") %></small>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Action" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="80px">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="btnDeleteRow" runat="server" CommandName="RemoveTask"
                                                CommandArgument='<%# Container.DataItemIndex %>'
                                                CssClass="btn btn-sm btn-outline-danger"
                                                OnClientClick="return confirm('Are you sure you want to remove this task from the list?');">
                                                <i class="fa fa-trash"></i>
                                            </asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>

                        <!-- Final Action Buttons -->
                        <div class="row mt-4">
                            <div class="col-12 d-flex justify-content-end">
                                <asp:Button ID="btnFinalSave" runat="server" Text="Final Save" CssClass="btn btn-primary btn-lg px-5 me-2" OnClick="btnFinalSave_Click" OnClientClick="return confirm('Are you sure you want to save all added task(s)?');" />
                                <asp:Button ID="btnResetAll" runat="server" Text="Reset All" CssClass="btn btn-outline-danger btn-lg px-4" OnClick="btnResetAll_Click" OnClientClick="return confirm('Are you sure you want to reset all added tasks?');" />
                            </div>
                        </div>

                        <!-- Saved Database Records History Section (Current Date Only, Visible after Final Save) -->
                        <asp:Panel ID="pnlSavedHistory" runat="server" Visible="false">
                            <hr class="my-5" />
                            <div class="row mb-3 align-items-center">
                                <div class="col-md-6">
                                    <h5 class="mb-0 text-dark">
                                        <i class="fa fa-database text-success me-2"></i>Today's Saved Task Allocations
                                    </h5>
                                </div>
                            </div>

                            <div class="table-responsive dt-ext">
                                <asp:GridView ID="gvSavedHistory" runat="server" AutoGenerateColumns="false"
                                    CssClass="datatable table table-bordered table-hover w-100"
                                    EmptyDataText="No saved task records found in the database yet."
                                    OnRowCommand="gvSavedHistory_RowCommand" OnRowDataBound="gvSavedHistory_RowDataBound" ShowHeaderWhenEmpty="true">
                                    <Columns>
                                        <asp:TemplateField HeaderText="S. No." ItemStyle-HorizontalAlign="Center" ItemStyle-Width="50px">
                                            <ItemTemplate>
                                                <asp:Label runat="server" Text="<%# Container.DataItemIndex + 1 %>"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:BoundField DataField="ProjectName" HeaderText="Project" ItemStyle-Font-Bold="true" />
                                        <asp:BoundField DataField="RequirementPoint" HeaderText="Requirement Point" />

                                        <asp:TemplateField HeaderText="Ticket Type">
                                            <ItemTemplate>
                                                <span class='badge <%# GetTicketTypeClass(Eval("TicketType")) %>'>
                                                    <%# Eval("TicketType") %>
                                                </span>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Priority" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <span class='badge <%# GetPriorityClass(Eval("Priority")) %>'>
                                                    <%# Eval("Priority") %>
                                                </span>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Start & End Time">
                                            <ItemTemplate>
                                                <div><i class="fa fa-calendar text-muted me-1"></i><%# Eval("StartDate") %> <small class="text-muted"><%# Eval("StartTime") %></small></div>
                                                <div><i class="fa fa-calendar-check-o text-muted me-1"></i><%# Eval("EndDate") %> <small class="text-muted"><%# Eval("EndTime") %></small></div>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Hours" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <span class="badge bg-light-info text-dark font-weight-bold">
                                                    <%# FormatWorkingHoursDisplay(Eval("WorkingHours")) %> Hrs
                                                </span>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:BoundField DataField="Allocated" HeaderText="Assignee" />

                                        <asp:TemplateField HeaderText="Status" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <%# GetStatusBadge(Eval("TaskStatus")) %>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Activity Performed / Remark">
                                            <ItemTemplate>
                                                <small class='<%# Eval("Priority") != null && (Eval("Priority").ToString().ToLower().Contains("high") || Eval("Priority").ToString().ToLower().Contains("critical")) ? "text-danger fw-bold" : "text-muted" %>'><%# Eval("Remark") %></small>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Active / Inactive" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="110px">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnToggleActive" runat="server" CommandName="ToggleActive"
                                                    CommandArgument='<%# Eval("TaskEntryId") %>'
                                                    CssClass='<%# Convert.ToString(Eval("IsActive")) == "False" || Convert.ToString(Eval("IsActive")) == "0" ? "btn btn-sm btn-outline-danger" : "btn btn-sm btn-outline-success" %>'
                                                    OnClientClick='<%# (Convert.ToString(Eval("IsActive")) == "False" || Convert.ToString(Eval("IsActive")) == "0") ? "return confirm(\"Are you sure you want to activate this task?\");" : "return confirm(\"Are you sure you want to deactivate this task?\");" %>'
                                                    ToolTip='<%# (Convert.ToString(Eval("IsActive")) == "False" || Convert.ToString(Eval("IsActive")) == "0") ? "Click to set Active" : "Click to set Inactive" %>'>
                                                <i class='<%# (Convert.ToString(Eval("IsActive")) == "False" || Convert.ToString(Eval("IsActive")) == "0") ? "fa fa-ban me-1" : "fa fa-check-circle me-1" %>'></i>
                                                <%# (Convert.ToString(Eval("IsActive")) == "False" || Convert.ToString(Eval("IsActive")) == "0") ? "Inactive" : "Active" %>
                                                </asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </asp:Panel>

                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentFooter" runat="Server">
    <script>
        $(document).ready(function () {
            // Clear any leftover time cache from older sessions so defaults/selected times stay clean
            try {
                sessionStorage.removeItem('sfa_task_start_time');
                sessionStorage.removeItem('sfa_task_end_time');
            } catch (e) { }

            initFlatpickrs();
            if ($('.select2').length > 0) {
                $('.select2').select2();
            }
            if ($('.datatable tbody tr').length > 0 && $('.datatable td').length > 1) {
                initCustomDataTable('.datatable', 'Saved_Task_Allocations', 'Saved Task Allocations', []);
            }

            // Update remark highlight color immediately when Priority changes
            $(document).on('select2:select change', '#<%= ddlPriority.ClientID %>', function () {
                updateActivityColor();
            });

            // Open date/time picker when clicking calendar/clock icon
            $(document).on('click', '.picker-trigger', function () {
                var $input = $(this).closest('.input-group').find('.date-picker, .time-picker');
                if ($input.length && $input[0]._flatpickr) {
                    $input[0]._flatpickr.open();
                } else {
                    $input.focus();
                }
            });

            // Re-sync Select2 & Priority color after UpdatePanel async postback without resetting Start/End Time
            if (typeof Sys !== 'undefined' && Sys.WebForms && Sys.WebForms.PageRequestManager) {
                Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function () {
                    if ($('.select2').length > 0) {
                        $('.select2').select2();
                    }
                    updateActivityColor();
                });
            }

            // Keep red color active while user is typing in txtRemark
            $(document).on('input keyup paste change focus', '#<%= txtRemark.ClientID %>', function () {
                updateActivityColor();
            });

            // Normalize AM/PM formatting on manual blur if user types time directly
            $(document).on('blur', '.time-picker', function () {
                var parsed = parseTimeToHoursAndMinutes(this.value);
                if (parsed) {
                    var formatted = formatHoursMinutesTo12Hr(parsed.hours, parsed.minutes);
                    this.value = formatted;
                    if (this._flatpickr) {
                        var dt = new Date(2000, 0, 1, parsed.hours, parsed.minutes, 0);
                        this._flatpickr.setDate(dt, false);
                        this.value = formatted;
                    }
                    calculateHoursClient();
                }
            });

            // Initial trigger
            updateActivityColor();
            calculateHoursClient();
        });

function updateActivityColor() {
    try {
        var $ddl = $('#<%= ddlPriority.ClientID %>');
                var $txt = $('#<%= txtRemark.ClientID %>');
                if ($ddl.length === 0 || $txt.length === 0) return;

                var selectedText = ($ddl.find('option:selected').text() || '').trim().toLowerCase();
                var selectedVal = ($ddl.val() || '').trim().toLowerCase();

                var isHigh = (selectedText.indexOf('high') > -1 || selectedText.indexOf('critical') > -1 || selectedVal === '1');

                if (isHigh) {
                    $txt.addClass('text-high-priority');
                    $txt.css({
                        'color': '#dc3545',
                        'font-weight': '600',
                        'border-color': '#dc3545'
                    });
                } else {
                    $txt.removeClass('text-high-priority');
                    $txt.css({
                        'color': '',
                        'font-weight': '',
                        'border-color': ''
                    });
                }
            } catch (err) {
                console.error(err);
            }
        }

        function formatHoursMinutesTo12Hr(hours24, minutes) {
            var period = hours24 >= 12 ? 'PM' : 'AM';
            var h12 = hours24 % 12;
            if (h12 === 0) h12 = 12;
            var hh = (h12 < 10 ? '0' : '') + h12;
            var mm = (minutes < 10 ? '0' : '') + minutes;
            return hh + ':' + mm + ' ' + period;
        }

        function ensureAmPmSync(instance) {
            if (!instance) return;
            var dt = instance.latestSelectedDateObj;
            if (dt) {
                var formatted = formatHoursMinutesTo12Hr(dt.getHours(), dt.getMinutes());
                instance.input.value = formatted;
                if (instance.amPM) {
                    instance.amPM.textContent = dt.getHours() >= 12 ? 'PM' : 'AM';
                }
            } else if (instance.config) {
                var isEnd = instance.input && instance.input.id && instance.input.id.indexOf('txtEndTime') > -1;
                var defH = typeof instance.config.defaultHour === 'number' ? instance.config.defaultHour : (isEnd ? 17 : 9);
                var defM = typeof instance.config.defaultMinute === 'number' ? instance.config.defaultMinute : 30;
                if (instance.amPM) {
                    instance.amPM.textContent = defH >= 12 ? 'PM' : 'AM';
                }
                if (!instance.input.value) {
                    instance.input.value = formatHoursMinutesTo12Hr(defH, defM);
                }
            }
        }

        function initFlatpickrs() {
            $('.date-picker').each(function () {
                if (this._flatpickr) {
                    this._flatpickr.destroy();
                }
                flatpickr(this, {
                    dateFormat: "d/m/Y",
                    maxDate: "today",
                    allowInput: false,
                    disableMobile: true,
                    onChange: function () {
                        calculateHoursClient();
                    }
                });
            });

            $('.time-picker').each(function () {
                var input = this;
                if (input._flatpickr) {
                    input._flatpickr.destroy();
                }
                var isEndInput = input.id && input.id.indexOf('txtEndTime') > -1;
                var fallbackHours = isEndInput ? 17 : 9;
                var fallbackMinutes = 30;

                var currentVal = (input.value || '').trim();
                var parsed = parseTimeToHoursAndMinutes(currentVal);
                var targetH = parsed ? parsed.hours : fallbackHours;
                var targetM = parsed ? parsed.minutes : fallbackMinutes;

                var todayNow = new Date();
                var defaultDateObj = new Date(todayNow.getFullYear(), todayNow.getMonth(), todayNow.getDate(), targetH, targetM, 0);
                input.value = formatHoursMinutesTo12Hr(targetH, targetM);

                flatpickr(input, {
                    enableTime: true,
                    noCalendar: true,
                    dateFormat: "h:i K",
                    time_24hr: false,
                    minuteIncrement: 5,
                    allowInput: true,
                    disableMobile: true,
                    defaultHour: targetH,
                    defaultMinute: targetM,
                    defaultDate: defaultDateObj,
                    onReady: function (selectedDates, dateStr, instance) {
                        ensureAmPmSync(instance);
                    },
                    onOpen: function (selectedDates, dateStr, instance) {
                        ensureAmPmSync(instance);
                    },
                    onValueUpdate: function (selectedDates, dateStr, instance) {
                        ensureAmPmSync(instance);
                        calculateHoursClient();
                    },
                    onChange: function (selectedDates, dateStr, instance) {
                        ensureAmPmSync(instance);
                        calculateHoursClient();
                    },
                    onClose: function (selectedDates, dateStr, instance) {
                        ensureAmPmSync(instance);
                        calculateHoursClient();
                    }
                });
            });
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

        function calculateHoursClient() {
            try {
                var sDateStr = document.getElementById('<%= txtStartDate.ClientID %>').value;
                var sTimeStr = document.getElementById('<%= txtStartTime.ClientID %>').value;
                var eDateStr = document.getElementById('<%= txtEndDate.ClientID %>').value;
                var eTimeStr = document.getElementById('<%= txtEndTime.ClientID %>').value;
                var txtHours = document.getElementById('<%= txtWorkingHours.ClientID %>');

                if (!sDateStr || !sTimeStr || !eDateStr || !eTimeStr) {
                    return;
                }

                var sParts = sDateStr.split('/');
                var eParts = eDateStr.split('/');
                if (sParts.length !== 3 || eParts.length !== 3) return;

                var sTime = parseTimeToHoursAndMinutes(sTimeStr);
                var eTime = parseTimeToHoursAndMinutes(eTimeStr);
                if (!sTime || !eTime) return;

                var startDt = new Date(parseInt(sParts[2], 10), parseInt(sParts[1], 10) - 1, parseInt(sParts[0], 10), sTime.hours, sTime.minutes, 0);
                var endDt = new Date(parseInt(eParts[2], 10), parseInt(eParts[1], 10) - 1, parseInt(eParts[0], 10), eTime.hours, eTime.minutes, 0);

                var diffMs = endDt - startDt;
                if (diffMs > 0) {
                    var totalMins = Math.round(diffMs / 60000);
                    var hrs = Math.floor(totalMins / 60);
                    var mins = totalMins % 60;
                    var hrsStr = (hrs < 10 ? "0" : "") + hrs;
                    var minsStr = (mins < 10 ? "0" : "") + mins;
                    txtHours.value = hrsStr + ":" + minsStr + " Hrs";
                } else {
                    txtHours.value = "00:00 Hrs";
                }
            } catch (err) {
                console.error(err);
            }
        }

        function showConfirmationModal() {
            $('#myModal').modal('show');
        }

        function closePopup(modalId) {
            var el = document.querySelector(modalId);
            if (el && window.bootstrap && bootstrap.Modal) {
                var inst = bootstrap.Modal.getInstance(el);
                if (inst) {
                    inst.hide();
                    return;
                }
            }
            if (window.jQuery && $(modalId).modal) {
                $(modalId).modal('hide');
            }
        }

        function showSuccessPopup(message) {
            var msgEl = document.getElementById('saveSuccessModalText');
            var modalEl = document.getElementById('saveSuccessModal');
            if (msgEl && message) {
                msgEl.textContent = message;
            }
            if (modalEl && window.bootstrap && bootstrap.Modal) {
                bootstrap.Modal.getOrCreateInstance(modalEl).show();
            } else if (modalEl && window.jQuery && $('#saveSuccessModal').modal) {
                $('#saveSuccessModal').modal('show');
            }
        }

        $(document).ready(function () {
            try {
                if (typeof feather !== 'undefined') {
                    feather.replace();
                }
                var $msg = $('[id$="lblMsg"] .alert');
                if ($msg.length > 0 && $msg.is(':visible') && $msg.text().trim() !== '') {
                    $('html, body').animate({
                        scrollTop: $msg.offset().top - 90
                    }, 350);
                }
            } catch (e) { }
        });
    </script>
</asp:Content>
