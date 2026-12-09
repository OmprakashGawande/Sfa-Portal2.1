<%@ Page Title="Dashboard | SFA Portal" Language="C#" MasterPageFile="~/mis/MainMaster.master" AutoEventWireup="true" CodeFile="Home.aspx.cs" Inherits="mis_Dashboard_Home" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentHeader" runat="Server">
    <style>
        :root {
            --sfa-teal: #0d6b63;
            --sfa-teal-dark: #094f49;
            --sfa-teal-soft: rgba(13, 107, 99, 0.10);
            --sfa-card-shadow: 0 4px 18px rgba(15, 23, 42, 0.06);
            --sfa-card-hover: 0 10px 26px rgba(13, 107, 99, 0.14);
        }

        .dash-wrapper {
            padding: 12px 6px 24px;
        }

        .dash-hero {
            background: linear-gradient(135deg, #0d6b63 0%, #148278 60%, #1b9b8e 100%);
            border-radius: 14px;
            padding: 18px 22px;
            color: #fff;
            box-shadow: var(--sfa-card-shadow);
            margin-bottom: 18px;
        }

        .dash-hero h4 {
            color: #fff;
            font-weight: 700;
            margin: 0 0 4px;
            font-size: 1.25rem;
        }

        .dash-hero .sub-meta {
            font-size: 0.85rem;
            opacity: 0.9;
        }

        .role-pill {
            display: inline-flex;
            align-items: center;
            gap: 6px;
            background: rgba(255, 255, 255, 0.18);
            border: 1px solid rgba(255, 255, 255, 0.28);
            padding: 4px 12px;
            border-radius: 999px;
            font-size: 0.78rem;
            font-weight: 600;
            letter-spacing: 0.3px;
        }

        .filter-bar {
            background: #fff;
            border-radius: 12px;
            padding: 14px 18px;
            box-shadow: var(--sfa-card-shadow);
            margin-bottom: 18px;
            border: 1px solid #e9eef2;
        }

        .quick-range-btn {
            border: 1px solid #d5e0e5;
            background: #f8fafb;
            color: #334155;
            font-size: 0.78rem;
            font-weight: 600;
            padding: 5px 12px;
            border-radius: 8px;
            transition: all 0.18s ease;
        }

        .quick-range-btn.active,
        .quick-range-btn:hover {
            background: var(--sfa-teal);
            border-color: var(--sfa-teal);
            color: #fff;
        }

        .kpi-card {
            background: #fff;
            border-radius: 14px;
            padding: 16px 18px;
            box-shadow: var(--sfa-card-shadow);
            border: 1px solid #edf2f5;
            border-bottom: 3px solid transparent;
            cursor: pointer;
            transition: transform 0.18s ease, box-shadow 0.18s ease;
            height: 100%;
            position: relative;
        }

        .kpi-card:hover {
            transform: translateY(-3px);
            box-shadow: var(--sfa-card-hover);
        }

        .kpi-card.border-teal { border-bottom-color: #0d6b63; }
        .kpi-card.border-blue { border-bottom-color: #2563eb; }
        .kpi-card.border-green { border-bottom-color: #16a34a; }
        .kpi-card.border-amber { border-bottom-color: #d97706; }
        .kpi-card.border-rose { border-bottom-color: #dc2626; }
        .kpi-card.border-indigo { border-bottom-color: #6366f1; }

        .kpi-label {
            font-size: 0.78rem;
            font-weight: 600;
            color: #64748b;
            text-transform: uppercase;
            letter-spacing: 0.4px;
        }

        .kpi-value {
            font-size: 1.75rem;
            font-weight: 800;
            color: #0f172a;
            line-height: 1.2;
            margin: 6px 0 4px;
        }

        .kpi-sub {
            font-size: 0.76rem;
            color: #64748b;
        }

        .kpi-icon {
            width: 42px;
            height: 42px;
            border-radius: 10px;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 1.1rem;
        }

        .dash-card {
            background: #fff;
            border-radius: 14px;
            box-shadow: var(--sfa-card-shadow);
            border: 1px solid #edf2f5;
            margin-bottom: 18px;
            overflow: hidden;
        }

        .dash-card-header {
            padding: 14px 18px;
            border-bottom: 1px solid #f1f5f9;
            display: flex;
            align-items: center;
            justify-content: space-between;
            flex-wrap: wrap;
            gap: 8px;
        }

        .dash-card-header h5 {
            margin: 0;
            font-size: 0.98rem;
            font-weight: 700;
            color: #0f172a;
        }

        .dash-card-body {
            padding: 16px 18px;
        }

        .pipeline-step {
            margin-bottom: 12px;
        }

        .pipeline-step:last-child {
            margin-bottom: 0;
        }

        .pipeline-meta {
            display: flex;
            justify-content: space-between;
            font-size: 0.82rem;
            font-weight: 600;
            color: #334155;
            margin-bottom: 4px;
        }

        .progress-thin {
            height: 8px;
            border-radius: 999px;
            background: #eef2f6;
        }

        .project-row {
            cursor: pointer;
            transition: background 0.15s ease;
        }

        .project-row:hover {
            background: #f8fafc;
        }

        .proj-status-drill,
        .emp-status-drill {
            cursor: pointer;
            transition: transform 0.12s ease, opacity 0.12s ease;
            display: inline-block;
            min-width: 28px;
        }

        .proj-status-drill:hover,
        .emp-status-drill:hover {
            transform: scale(1.12);
            opacity: 0.9;
        }

        .p2c-pill {
            display: flex;
            align-items: center;
            justify-content: center;
            gap: 6px;
            width: 100%;
            margin-top: 8px;
            padding: 6px 10px;
            font-size: 0.80rem;
            font-weight: 700;
            color: #0f5132;
            background: #d1fae5;
            border: 1px solid #34d399;
            border-radius: 8px;
            cursor: pointer;
            transition: all 0.15s ease;
        }

        .p2c-pill:hover {
            background: #0d6b63;
            border-color: #0d6b63;
            color: #ffffff;
        }

        .emp-reminder-banner {
            background: linear-gradient(90deg, #fff7ed 0%, #fef3c7 100%);
            border: 1px solid #fdba74;
            border-left: 5px solid #ea580c;
            border-radius: 12px;
            padding: 14px 18px;
            margin-bottom: 18px;
            box-shadow: var(--sfa-card-shadow);
        }

        .badge-soft-success { background: #dcfce7; color: #15803d; }
        .badge-soft-warning { background: #fef3c7; color: #b45309; }
        .badge-soft-danger  { background: #fee2e2; color: #b91c1c; }
        .badge-soft-info    { background: #dbeafe; color: #1d4ed8; }
        .badge-soft-teal    { background: #ccfbf1; color: #0f766e; }

        .dash-loader {
            position: fixed;
            inset: 0;
            background: rgba(255, 255, 255, 0.6);
            z-index: 9999;
            display: none;
            align-items: center;
            justify-content: center;
        }

        /* Clean & Responsive DataTable + Modal Styling */
        .dash-wrapper .dataTables_wrapper .dt-buttons,
        #drillDownModal .dataTables_wrapper .dt-buttons {
            display: inline-flex;
            flex-wrap: wrap;
            gap: 6px;
            margin-bottom: 10px;
        }

        .dash-wrapper .dataTables_wrapper .dataTables_filter,
        #drillDownModal .dataTables_wrapper .dataTables_filter {
            margin-bottom: 10px;
        }

        .dash-wrapper .dataTables_wrapper .dataTables_filter input,
        #drillDownModal .dataTables_wrapper .dataTables_filter input {
            border: 1px solid #cbd5e1;
            border-radius: 6px;
            padding: 4px 10px;
            margin-left: 6px;
            outline: none;
        }

        .dash-wrapper .dataTables_wrapper .dataTables_paginate,
        #drillDownModal .dataTables_wrapper .dataTables_paginate {
            display: flex;
            flex-wrap: wrap;
            justify-content: flex-end;
            align-items: center;
            gap: 4px;
            margin-top: 10px;
            border: none !important;
            background: transparent !important;
        }

        .dash-wrapper .dataTables_wrapper .dataTables_paginate .paginate_button,
        #drillDownModal .dataTables_wrapper .dataTables_paginate .paginate_button {
            border: 1px solid #d1d5db !important;
            background: #ffffff !important;
            color: #334155 !important;
            border-radius: 6px !important;
            padding: 5px 11px !important;
            margin: 0 !important;
            font-size: 0.84rem !important;
            font-weight: 600 !important;
            line-height: 1.3 !important;
            box-shadow: none !important;
            transition: all 0.15s ease !important;
        }

        .dash-wrapper .dataTables_wrapper .dataTables_paginate .paginate_button:hover,
        #drillDownModal .dataTables_wrapper .dataTables_paginate .paginate_button:hover {
            background: #e6f4f2 !important;
            border-color: #0d6b63 !important;
            color: #0d6b63 !important;
        }

        .dash-wrapper .dataTables_wrapper .dataTables_paginate .paginate_button.current,
        .dash-wrapper .dataTables_wrapper .dataTables_paginate .paginate_button.current:hover,
        #drillDownModal .dataTables_wrapper .dataTables_paginate .paginate_button.current,
        #drillDownModal .dataTables_wrapper .dataTables_paginate .paginate_button.current:hover {
            background: #0d6b63 !important;
            border-color: #0d6b63 !important;
            color: #ffffff !important;
        }

        .dash-wrapper .dataTables_wrapper .dataTables_paginate .paginate_button.disabled,
        .dash-wrapper .dataTables_wrapper .dataTables_paginate .paginate_button.disabled:hover,
        #drillDownModal .dataTables_wrapper .dataTables_paginate .paginate_button.disabled,
        #drillDownModal .dataTables_wrapper .dataTables_paginate .paginate_button.disabled:hover {
            background: #f8fafc !important;
            border-color: #e2e8f0 !important;
            color: #94a3b8 !important;
            cursor: not-allowed !important;
        }

        #drillDownModal .modal-dialog {
            max-width: 94vw;
        }

        #drillDownModal .modal-header {
            padding: 14px 22px;
        }

        #drillDownModal .modal-header .modal-title,
        #drillModalTitle {
            color: #ffffff !important;
            font-weight: 600;
        }

        #drillDownModal .modal-body {
            padding: 20px 24px;
            background: #f8fafc;
        }

        #drillDownModal .modal-footer {
            padding: 12px 22px;
            background: #ffffff;
        }

        #drillDownModal .dt-card-box {
            background: #ffffff;
            border: 1px solid #e2e8f0;
            border-radius: 10px;
            padding: 16px 18px;
            box-shadow: 0 2px 10px rgba(15, 23, 42, 0.04);
        }

        #drillDownModal .dataTables_wrapper {
            width: 100%;
        }

        #drillDownModal .dt-scroll-box {
            width: 100%;
            overflow-x: auto;
            margin-top: 8px;
            margin-bottom: 10px;
            border: 1px solid #e2e8f0;
            border-radius: 8px;
        }

        #tblDrillDown {
            margin-top: 0 !important;
            margin-bottom: 0 !important;
            width: 100% !important;
        }

        #tblMainSummary th,
        #tblDrillDown th {
            white-space: nowrap;
            font-size: 0.79rem;
            font-weight: 700;
            letter-spacing: 0.2px;
            padding: 11px 22px 11px 12px !important;
        }

        #tblMainSummary td,
        #tblDrillDown td {
            font-size: 0.83rem;
            padding: 10px 12px !important;
            vertical-align: top;
            border-color: #edf2f7;
        }

        .remark-cell {
            min-width: 280px;
            max-width: 440px;
            max-height: 125px;
            overflow-y: auto;
            white-space: normal;
            word-break: break-word;
            line-height: 1.45;
            padding-right: 4px;
        }

        .taskname-cell {
            min-width: 190px;
            max-width: 300px;
            white-space: normal;
            word-break: break-word;
            line-height: 1.4;
        }

        @media (max-width: 767.98px) {
            .dash-hero {
                padding: 14px 16px;
            }
            .dash-wrapper .dataTables_wrapper .dt-buttons,
            .dash-wrapper .dataTables_wrapper .dataTables_filter,
            #drillDownModal .dataTables_wrapper .dt-buttons,
            #drillDownModal .dataTables_wrapper .dataTables_filter {
                width: 100%;
                justify-content: flex-start;
                text-align: left !important;
            }
            .dash-wrapper .dataTables_wrapper .dataTables_filter input,
            #drillDownModal .dataTables_wrapper .dataTables_filter input {
                width: calc(100% - 65px);
            }
            .dash-wrapper .dataTables_wrapper .dataTables_paginate,
            #drillDownModal .dataTables_wrapper .dataTables_paginate {
                justify-content: center;
            }
            .dash-wrapper .dataTables_wrapper .dataTables_info,
            #drillDownModal .dataTables_wrapper .dataTables_info {
                text-align: center;
                width: 100%;
                margin-top: 6px;
            }
        }

        /* =========================================================
           Dark Mode Support (body.dark-only)
           ========================================================= */
        body.dark-only .filter-bar,
        body.dark-only .kpi-card,
        body.dark-only .dash-card,
        body.dark-only #drillDownModal .modal-content,
        body.dark-only #drillDownModal .dt-card-box,
        body.dark-only #drillDownModal .modal-footer {
            background: #262932 !important;
            border-color: #373c4a !important;
            color: #e2e8f0 !important;
        }

        body.dark-only #drillDownModal .modal-body {
            background: #1d1f27 !important;
        }

        body.dark-only .dash-card-header {
            border-bottom-color: #373c4a !important;
        }

        body.dark-only .kpi-value,
        body.dark-only .dash-card-header h5,
        body.dark-only .pipeline-meta,
        body.dark-only #priorityBreakdown {
            color: #f1f5f9 !important;
            border-top-color: #373c4a !important;
        }

        body.dark-only .kpi-label,
        body.dark-only .kpi-sub,
        body.dark-only .dash-wrapper .text-muted,
        body.dark-only .filter-bar .form-label {
            color: #94a3b8 !important;
        }

        body.dark-only .quick-range-btn {
            background: #1d1f27;
            border-color: #373c4a;
            color: #cbd5e1;
        }

        body.dark-only .quick-range-btn.active,
        body.dark-only .quick-range-btn:hover {
            background: var(--sfa-teal);
            border-color: var(--sfa-teal);
            color: #ffffff;
        }

        body.dark-only .emp-reminder-banner {
            background: linear-gradient(90deg, #3b2814 0%, #422c14 100%) !important;
            border-color: #9a3412 !important;
            border-left-color: #f97316 !important;
        }

        body.dark-only .emp-reminder-banner strong,
        body.dark-only .emp-reminder-banner .text-muted {
            color: #ffedd5 !important;
        }

        body.dark-only .project-row:hover,
        body.dark-only #tblMainSummary tbody tr:hover,
        body.dark-only #tblDrillDown tbody tr:hover {
            background: #2f3340 !important;
        }

        body.dark-only #tblTopProjects td,
        body.dark-only #tblMainSummary td,
        body.dark-only #tblDrillDown td {
            color: #e2e8f0 !important;
            border-color: #373c4a !important;
        }

        body.dark-only .progress-thin {
            background: #373c4a !important;
        }

        body.dark-only .dataTables_wrapper .dataTables_filter input,
        body.dark-only .filter-bar .form-control,
        body.dark-only .filter-bar .form-select,
        body.dark-only .select2-container--default .select2-selection--single {
            background-color: #1d1f27 !important;
            border-color: #373c4a !important;
            color: #e2e8f0 !important;
        }

        body.dark-only .select2-container--default .select2-selection--single .select2-selection__rendered {
            color: #e2e8f0 !important;
        }

        body.dark-only .dataTables_wrapper .dataTables_paginate .paginate_button {
            background: #1d1f27 !important;
            border-color: #373c4a !important;
            color: #e2e8f0 !important;
        }

        body.dark-only .dataTables_wrapper .dataTables_paginate .paginate_button.current {
            background: #0d6b63 !important;
            border-color: #0d6b63 !important;
            color: #ffffff !important;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentBody" runat="Server">
    <div id="dashLoader" class="dash-loader">
        <div class="spinner-border text-success" role="status" style="width: 3rem; height: 3rem;">
            <span class="visually-hidden">Loading...</span>
        </div>
    </div>

    <div class="container-fluid dash-wrapper">
        <!-- Procedure Missing Alert (shown only if SP not created yet) -->
        <div id="procMissingAlert" class="alert alert-warning d-none mb-3" role="alert">
            <strong>Database Setup Required:</strong> Stored procedure <code>dbo.Usp_GetDashboardAnalytics</code> has not been executed in the database yet.
            Please execute the provided <code>Usp_GetDashboardAnalytics.sql</code> script in SQL Server and click <strong>Refresh</strong>.
        </div>

        <!-- Hero Header -->
        <div class="dash-hero d-flex flex-wrap justify-content-between align-items-center gap-3">
            <div>
                <h4>Welcome, <%= Server.HtmlEncode(CurrentEmpName) %><% if (!string.IsNullOrEmpty(CurrentDesignation)) { %> <small class="fw-normal opacity-75">(<%= Server.HtmlEncode(CurrentDesignation) %>)</small><% } %></h4>
                <div class="sub-meta">
                    <span>Code: <strong><%= Server.HtmlEncode(CurrentUserName) %></strong></span>
                    <% if (!string.IsNullOrEmpty(CurrentDesignation)) { %>
                        &nbsp;|&nbsp;<span><%= Server.HtmlEncode(CurrentDesignation) %></span>
                    <% } %>
                    <% if (!string.IsNullOrEmpty(CurrentOffice)) { %>
                        &nbsp;|&nbsp;<span><%= Server.HtmlEncode(CurrentOffice) %></span>
                    <% } %>
                </div>
            </div>
            <div class="d-flex align-items-center gap-2 flex-wrap">
                <span class="role-pill">
                    <i data-feather="<%= CurrentIsPureAdmin ? "shield" : (CurrentIsAdmin ? "briefcase" : "user") %>" style="width:14px;height:14px;"></i>
                    <%= CurrentIsPureAdmin ? "Admin / All-Employee View" : (CurrentIsAdmin ? "Manager / Team View" : "Employee Self View") %>
                </span>
                <span id="heroStatusBadge" class="role-pill">Loading status...</span>
            </div>
        </div>

        <!-- Employee Pending Reminder Banner (Non-Admin Only) -->
        <% if (!CurrentIsAdmin) { %>
        <div id="empReminderBanner" class="emp-reminder-banner d-none d-flex flex-wrap justify-content-between align-items-center gap-2">
            <div>
                <strong class="text-dark">Today's Task Filling Pending!</strong>
                <div class="small text-muted">You have not yet finalized today's task. Please update your daily task.</div>
            </div>
            <a href="../DailyTask/TaskAllocationEntry.aspx" class="btn btn-sm btn-warning fw-semibold px-3">Fill Today's Task</a>
        </div>
        <% } %>

        <!-- Filter Bar -->
        <div class="filter-bar">
            <div class="row g-2 align-items-end">
                <div class="col-lg-4 col-md-12">
                    <label class="form-label fw-semibold small text-muted mb-1">Quick Period</label>
                    <div class="d-flex flex-wrap gap-1">
                        <button type="button" class="quick-range-btn" data-range="today">Today</button>
                        <button type="button" class="quick-range-btn" data-range="7d">Last 7 Days</button>
                        <button type="button" class="quick-range-btn active" data-range="30d">Last 30 Days</button>
                        <button type="button" class="quick-range-btn" data-range="month">This Month</button>
                    </div>
                </div>
                <div class="col-lg-2 col-sm-6">
                    <label class="form-label fw-semibold small text-muted mb-1">From Date</label>
                    <input type="date" id="txtFromDate" class="form-control form-control-sm" />
                </div>
                <div class="col-lg-2 col-sm-6">
                    <label class="form-label fw-semibold small text-muted mb-1">To Date</label>
                    <input type="date" id="txtToDate" class="form-control form-control-sm" />
                </div>
                <div class="col-lg-2 col-sm-6">
                    <label class="form-label fw-semibold small text-muted mb-1">Project</label>
                    <select id="ddlProject" class="form-select form-select-sm select2">
                        <option value="0">All Projects</option>
                    </select>
                </div>
                <% if (CurrentIsAdmin) { %>
                <div class="col-lg-2 col-sm-6">
                    <label class="form-label fw-semibold small text-muted mb-1">Employee</label>
                    <select id="ddlEmployee" class="form-select form-select-sm select2">
                        <option value="0">All Employees</option>
                    </select>
                </div>
                <% } %>
                <div class="col-12 d-flex justify-content-end gap-2 mt-2 flex-wrap">
                    <button type="button" id="btnApplyFilter" class="btn btn-sm btn-success px-3">
                        Apply &amp; Refresh
                    </button>
                    <button type="button" id="btnExportExcel" class="btn btn-sm btn-outline-success px-3">
                        Export Excel (All Sheets)
                    </button>
                    <asp:HiddenField ID="hfExpFromDate" runat="server" ClientIDMode="Static" />
                    <asp:HiddenField ID="hfExpToDate" runat="server" ClientIDMode="Static" />
                    <asp:HiddenField ID="hfExpProjectId" runat="server" ClientIDMode="Static" />
                    <asp:HiddenField ID="hfExpEmpId" runat="server" ClientIDMode="Static" />
                    <asp:Button ID="btnServerExportExcel" runat="server" ClientIDMode="Static" Text="Export" OnClick="btnServerExportExcel_Click" Style="display: none;" />
                </div>
            </div>
        </div>

        <!-- Row 1: 6 Click-to-Drill KPI Cards -->
        <div class="row g-3 mb-3" id="kpiCardsRow"></div>

        <!-- Row 2: Charts -->
        <div class="row g-3">
            <div class="col-xl-8 col-lg-7">
                <div class="dash-card">
                    <div class="dash-card-header">
                        <div class="d-flex align-items-center gap-2 flex-wrap">
                            <h5 id="trendChartTitle">Daily Task Status Summary <small class="text-muted fw-normal">(Click bar to view tasks)</small></h5>
                            <button type="button" id="btnTrendBack" class="btn btn-xs btn-outline-secondary d-none">&larr; Back to Months</button>
                        </div>
                        <span class="badge badge-soft-teal" id="trendRangeLabel">Last 30 Days</span>
                    </div>
                    <div class="dash-card-body">
                        <div id="chartTrend" style="min-height: 310px;"></div>
                    </div>
                </div>
            </div>
            <div class="col-xl-4 col-lg-5">
                <div class="dash-card">
                    <div class="dash-card-header">
                        <h5>Status Distribution <small class="text-muted fw-normal">(Click slice)</small></h5>
                    </div>
                    <div class="dash-card-body">
                        <div id="chartStatusDonut" style="min-height: 220px;"></div>
                        <div id="priorityBreakdown" class="mt-2 pt-2 border-top"></div>
                    </div>
                </div>
            </div>
        </div>

        <!-- Row 3: Review Pipeline + Top Projects -->
        <div class="row g-3">
            <div class="col-xl-5 col-lg-5">
                <div class="dash-card h-100">
                    <div class="dash-card-header">
                        <h5>Task Lifecycle &amp; Review Pipeline</h5>
                    </div>
                    <div class="dash-card-body" id="pipelineContainer"></div>
                </div>
            </div>
            <div class="col-xl-7 col-lg-7">
                <div class="dash-card h-100">
                    <div class="dash-card-header">
                        <h5>Top Projects Breakdown <small class="text-muted fw-normal">(Click row to drill down)</small></h5>
                    </div>
                    <div class="dash-card-body p-0">
                        <div class="table-responsive">
                            <table class="table table-hover align-middle mb-0" id="tblTopProjects">
                                <thead class="table-light">
                                    <tr>
                                        <th>Project</th>
                                        <th class="text-center">Total</th>
                                        <th class="text-center">Complete</th>
                                        <th class="text-center">Partial</th>
                                        <th class="text-center">Pending</th>
                                        <th class="text-center">Not Filled</th>
                                        <th style="width: 130px;">Progress</th>
                                    </tr>
                                </thead>
                                <tbody></tbody>
                            </table>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <!-- Row 3.5: Department-Wise Performance (Admin Only) -->
        <% if (CurrentIsAdmin) { %>
        <div class="row g-3 mt-1">
            <div class="col-12">
                <div class="dash-card">
                    <div class="dash-card-header">
                        <h5>Department-Wise Task Performance <small class="text-muted fw-normal">(Click bar to drill down)</small></h5>
                    </div>
                    <div class="dash-card-body">
                        <div id="chartDepartment" style="min-height: 260px;"></div>
                    </div>
                </div>
            </div>
        </div>
        <% } %>

        <!-- Row 4: Main Drillable Table -->
        <div class="row g-3 mt-1">
            <div class="col-12">
                <div class="dash-card">
                    <div class="dash-card-header">
                        <h5 id="mainTableTitle"><%= CurrentIsAdmin ? "Employee-Wise Task & Filling Summary" : "My Assigned Tasks & Filling Status" %></h5>
                        <% if (!CurrentIsAdmin) { %>
                        <a href="../DailyTask/TaskAllocationEntry.aspx" class="btn btn-sm btn-outline-success">Go to Task Entry</a>
                        <% } %>
                    </div>
                    <div class="dash-card-body">
                        <div class="table-responsive">
                            <table class="table table-striped table-hover align-middle w-100" id="tblMainSummary">
                                <thead></thead>
                                <tbody></tbody>
                            </table>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <!-- Drill-Down Modal -->
    <div class="modal fade" id="drillDownModal" tabindex="-1" aria-hidden="true">
        <div class="modal-dialog modal-xl modal-dialog-scrollable modal-fullscreen-md-down">
            <div class="modal-content">
                <div class="modal-header" style="background: #0d6b63; color: #fff;">
                    <h5 class="modal-title" id="drillModalTitle">Drill-Down Details</h5>
                    <button type="button" class="btn-close btn-close-white" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
                    <div class="dt-card-box">
                        <table class="table table-sm table-striped table-hover align-top w-100" id="tblDrillDown">
                            <thead></thead>
                            <tbody></tbody>
                        </table>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-sm btn-secondary" data-bs-dismiss="modal">Close</button>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentFooter" runat="Server">
    <script src="../assets/js/chart/apex-chart/apex-chart.js"></script>
    <script>
        window.addEventListener('load', function () {
            var IS_ADMIN = <%= CurrentIsAdmin ? "true" : "false" %>;
            var IS_PURE_ADMIN = <%= CurrentIsPureAdmin ? "true" : "false" %>;
            var trendChart = null;
            var donutChart = null;
            var deptChart = null;
            var mainDt = null;
            var drillDt = null;
            var rawTrendData = [];
            var activeMonthDrill = null;
            var lastChartPayload = null;

            function isDarkMode() {
                return $('body').hasClass('dark-only');
            }

            function formatIsoDate(d) {
                var yyyy = d.getFullYear();
                var mm = String(d.getMonth() + 1).padStart(2, '0');
                var dd = String(d.getDate()).padStart(2, '0');
                return yyyy + '-' + mm + '-' + dd;
            }

            function setQuickRange(range) {
                var today = new Date();
                var from = new Date();
                if (range === 'today') {
                    from = today;
                } else if (range === '7d') {
                    from.setDate(today.getDate() - 6);
                } else if (range === '30d') {
                    from.setDate(today.getDate() - 29);
                } else if (range === 'month') {
                    from = new Date(today.getFullYear(), today.getMonth(), 1);
                }
                $('#txtFromDate').val(formatIsoDate(from));
                $('#txtToDate').val(formatIsoDate(today));
                $('#trendRangeLabel').text($('#txtFromDate').val() + ' to ' + $('#txtToDate').val());
            }

            function callWebMethod(methodName, payload, onSuccess) {
                $('#dashLoader').css('display', 'flex');
                $.ajax({
                    type: 'POST',
                    url: 'Home.aspx/' + methodName,
                    data: JSON.stringify(payload),
                    contentType: 'application/json; charset=utf-8',
                    dataType: 'json',
                    success: function (res) {
                        $('#dashLoader').hide();
                        var data = JSON.parse(res.d);
                        if (!data.ok) {
                            if (data.error === 'PROC_MISSING') {
                                $('#procMissingAlert').removeClass('d-none');
                            } else if (data.error === 'SESSION_EXPIRED') {
                                window.location.href = '../Login.aspx';
                            } else {
                                alert(data.message || 'Failed to load dashboard.');
                            }
                            return;
                        }
                        $('#procMissingAlert').addClass('d-none');
                        onSuccess(data);
                    },
                    error: function (xhr) {
                        $('#dashLoader').hide();
                        console.error('Dashboard error:', xhr.responseText);
                        var errMsg = 'Failed to load data (Status ' + xhr.status + ').';
                        try {
                            var parsed = JSON.parse(xhr.responseText);
                            if (parsed && parsed.Message) errMsg = parsed.Message;
                        } catch (e) { }
                        alert(errMsg);
                    }
                });
            }

            function esc(val) {
                return $('<div>').text(val == null ? '' : String(val)).html();
            }

            function formatRichText(val) {
                var safe = esc(val);
                return safe.replace(/&lt;br\s*\/?&gt;/gi, '<br>');
            }

            function getFilters() {
                return {
                    fromDate: $('#txtFromDate').val(),
                    toDate: $('#txtToDate').val(),
                    projectId: parseInt($('#ddlProject').val() || '0', 10),
                    filterEmpId: IS_ADMIN ? parseInt($('#ddlEmployee').val() || '0', 10) : 0
                };
            }

            function renderFilters(projects, employees) {
                if (projects && projects.length) {
                    var $p = $('#ddlProject').empty().append('<option value="0">All Projects</option>');
                    projects.forEach(function (r) {
                        $p.append('<option value="' + r.Project_ID + '">' + esc(r.Project_Name_Eng) + '</option>');
                    });
                }
                if (IS_ADMIN && employees && employees.length) {
                    var $e = $('#ddlEmployee').empty().append('<option value="0">All Employees</option>');
                    employees.forEach(function (r) {
                        $e.append('<option value="' + r.Emp_ID + '">' + esc(r.EmpLabel) + '</option>');
                    });
                }
                if ($.fn.select2) {
                    $('#ddlProject, #ddlEmployee').each(function () {
                        if ($(this).hasClass('select2-hidden-accessible')) {
                            $(this).select2('destroy');
                        }
                        $(this).select2({ width: '100%' });
                    });
                }
            }

            function renderKpis(kpi) {
                if (!kpi || !kpi.length) return;
                var k = kpi[0];
                var qaPct = k.TotalTestCases > 0 ? Math.round((k.PassTestCases * 100) / k.TotalTestCases) : 0;
                var compPct = k.TotalAllocated > 0 ? Math.round((k.CompletedCount * 100) / k.TotalAllocated) : 0;

                if (IS_ADMIN) {
                    $('#heroStatusBadge').text('Not Filled Today: ' + k.TodayFillingMetric + ' / ' + k.TotalEmployees);
                } else {
                    var filledText = k.TodayFillingMetric > 0 ? ('Today Filled (' + k.TodayFillingMetric + ')') : 'Today Filling Pending';
                    $('#heroStatusBadge').text(filledText);
                    if (k.TodayFillingMetric === 0) {
                        $('#empReminderBanner').removeClass('d-none');
                    } else {
                        $('#empReminderBanner').addClass('d-none');
                    }
                }

                var p2cCount = k.PartialToCompleteCount || 0;
                var p2cPill = p2cCount > 0
                    ? '<div class="p2c-pill" title="Click to view tasks filled Partial first then Completed">' +
                      '<i data-feather="eye" style="width:14px;height:14px;"></i>' +
                      '<span>' + p2cCount + ' Partial &rarr; Done</span>' +
                      '</div>'
                    : '';

                var clTaken = k.CasualLeavesTaken || 0;
                var clTakenYear = (k.CasualLeavesTakenYear !== undefined ? k.CasualLeavesTakenYear : clTaken);
                var lwpTaken = k.LWPLeavesTaken || 0;
                var totalLeaves = k.TotalLeavesYear || 0;
                var clLeft = Math.max(0, 12 - clTakenYear);
                var showIndividualCL = !IS_ADMIN || (parseInt($('#ddlEmployee').val() || '0', 10) > 0);
                var leaveSub = showIndividualCL
                    ? ('CL: ' + clTaken + ', LWP: ' + lwpTaken + ' | CL Left: ' + clLeft + '/12')
                    : ('CL: ' + clTaken + ', LWP: ' + lwpTaken + ' (In Range)');

                var cards = [];
                if (IS_ADMIN) {
                    if (IS_PURE_ADMIN) {
                        cards.push({ label: 'Active Employees', val: k.TotalEmployees, sub: k.TotalActiveProjects + ' active projects', cls: 'border-teal', bg: '#ccfbf1', color: '#0f766e', icon: 'users', drillType: 'EMPLOYEES', drillKey: 'ALL', title: 'All Active Employees' });
                    }
                    cards.push(
                        { label: 'Total Allocated', val: k.TotalAllocated, sub: k.ActiveProjectsInRange + ' projects in range', cls: 'border-blue', bg: '#dbeafe', color: '#1d4ed8', icon: 'layers', drillType: 'STATUS', drillKey: 'ALL', title: 'All Allocated Tasks' },
                        { label: 'Completed Tasks', val: k.CompletedCount, sub: compPct + '% completion rate', cls: 'border-green', bg: '#dcfce7', color: '#15803d', icon: 'check-circle', drillType: 'STATUS', drillKey: '1', title: 'Completed Tasks' },
                        { label: 'Partial / Pending', val: (k.PartialCount + k.PendingCount), sub: k.PartialCount + ' partial, ' + k.PendingCount + ' pending', extraHtml: p2cPill, cls: 'border-amber', bg: '#fef3c7', color: '#b45309', icon: 'clock', drillType: 'STATUS', drillKey: '2,3', title: 'Partial & Pending Tasks' },
                        { label: 'Not Filled Today', val: k.TodayFillingMetric, sub: 'Allocated today, not filled', cls: 'border-rose', bg: '#fee2e2', color: '#b91c1c', icon: 'alert-circle', drillType: 'DEFAULTERS', drillKey: 'TODAY', title: 'Allocated Today But Not Filled' },
                        { label: 'Not Allocated Today', val: (k.NotAllocatedMetric || 0), sub: 'No task assigned today', cls: 'border-amber', bg: '#f1f5f9', color: '#475569', icon: 'user-x', drillType: 'NOT_ALLOCATED', drillKey: 'TODAY', title: 'Employees With No Task Allocated Today' },
                        { label: 'QA Reviewed', val: k.QAReviewedCount, sub: qaPct + '% test cases passed', cls: 'border-indigo', bg: '#e0e7ff', color: '#4338ca', icon: 'award', drillType: 'QA', drillKey: 'ALL', title: 'QA Reviewed Tasks' },
                        { label: 'Leaves', val: totalLeaves, sub: leaveSub, cls: 'border-teal', bg: '#fef3c7', color: '#b45309', icon: 'briefcase', drillType: 'LEAVES', drillKey: 'RANGE', title: 'Applied Leave Details (Selected Period)' }
                    );
                } else {
                    cards = [
                        { label: 'My Allocated Tasks', val: k.TotalAllocated, sub: k.ActiveProjectsInRange + ' projects', cls: 'border-blue', bg: '#dbeafe', color: '#1d4ed8', icon: 'layers', drillType: 'STATUS', drillKey: 'ALL', title: 'My Allocated Tasks' },
                        { label: 'Completed', val: k.CompletedCount, sub: compPct + '% completion rate', cls: 'border-green', bg: '#dcfce7', color: '#15803d', icon: 'check-circle', drillType: 'STATUS', drillKey: '1', title: 'My Completed Tasks' },
                        { label: 'Partially Complete', val: k.PartialCount, sub: 'Currently partial', extraHtml: p2cPill, cls: 'border-amber', bg: '#fef3c7', color: '#b45309', icon: 'loader', drillType: 'STATUS', drillKey: '2', title: 'Currently Partially Completed Tasks' },
                        { label: 'Pending / Not Filled', val: (k.PendingCount + k.NotFilledCount), sub: k.NotFilledCount + ' not filled yet', cls: 'border-rose', bg: '#fee2e2', color: '#b91c1c', icon: 'alert-triangle', drillType: 'STATUS', drillKey: '3,0', title: 'Pending & Unfilled Tasks' },
                        { label: 'Not Allocated Days', val: (k.NotAllocatedMetric || 0), sub: 'Working days w/o task', cls: 'border-amber', bg: '#f1f5f9', color: '#475569', icon: 'calendar', drillType: 'NOT_ALLOCATED', drillKey: 'RANGE', title: 'Working Days With No Task Allocated' },
                        { label: 'QA Pass Rate', val: qaPct + '%', sub: k.PassTestCases + '/' + k.TotalTestCases + ' test cases', cls: 'border-indigo', bg: '#e0e7ff', color: '#4338ca', icon: 'award', drillType: 'QA', drillKey: 'ALL', title: 'My QA Reviewed Tasks' },
                        { label: 'My Leaves', val: totalLeaves, sub: leaveSub, cls: 'border-teal', bg: '#fef3c7', color: '#b45309', icon: 'briefcase', drillType: 'LEAVES', drillKey: 'RANGE', title: 'My Applied Leave Details (Selected Period)' }
                    ];
                }

                var html = '';
                cards.forEach(function (c) {
                    html += '<div class="col-xl col-md-4 col-sm-6">' +
                        '<div class="kpi-card ' + c.cls + '" data-drill-type="' + c.drillType + '" data-drill-key="' + c.drillKey + '" data-drill-title="' + esc(c.title) + '">' +
                        '<div class="d-flex justify-content-between align-items-start">' +
                        '<div><div class="kpi-label">' + esc(c.label) + '</div><div class="kpi-value">' + esc(c.val) + '</div></div>' +
                        '<div class="kpi-icon" style="background:' + c.bg + ';color:' + c.color + ';"><i data-feather="' + c.icon + '" style="width:20px;height:20px;"></i></div>' +
                        '</div>' +
                        '<div class="kpi-sub">' + esc(c.sub) + '</div>' +
                        (c.extraHtml || '') +
                        '</div></div>';
                });
                $('#kpiCardsRow').html(html);
                if (window.feather) feather.replace();
            }

            function renderTrendView(monthKey) {
                activeMonthDrill = monthKey || null;
                var data = rawTrendData || [];
                var isMonthlyMode = (!activeMonthDrill && data.length > 45);
                var cats = [], keys = [], sComp = [], sPart = [], sPend = [], sUnf = [], sNotAlloc = [];

                if (isMonthlyMode) {
                    $('#btnTrendBack').addClass('d-none');
                    $('#trendChartTitle').html('Monthly Task Status Summary <small class="text-muted fw-normal">(Click month to view days)</small>');
                    var monthNames = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'];
                    var monthMap = {};
                    data.forEach(function (r) {
                        var mk = String(r.DateKey || '').substring(0, 7); // yyyy-MM
                        if (!mk) return;
                        if (!monthMap[mk]) {
                            var parts = mk.split('-');
                            var mLabel = (parts.length === 2 ? monthNames[parseInt(parts[1], 10) - 1] + ' ' + parts[0] : mk);
                            monthMap[mk] = { key: mk, label: mLabel, comp: 0, part: 0, pend: 0, unf: 0, notAlloc: 0 };
                        }
                        monthMap[mk].comp += (r.Completed || 0);
                        monthMap[mk].part += (r.Partial || 0);
                        monthMap[mk].pend += (r.Pending || 0);
                        monthMap[mk].unf  += (r.NotFilled || 0);
                        monthMap[mk].notAlloc += (r.NotAllocated || 0);
                    });
                    Object.keys(monthMap).sort().forEach(function (mk) {
                        var m = monthMap[mk];
                        cats.push(m.label);
                        keys.push(m.key);
                        sComp.push(m.comp);
                        sPart.push(m.part);
                        sPend.push(m.pend);
                        sUnf.push(m.unf);
                        sNotAlloc.push(m.notAlloc);
                    });
                } else {
                    var filtered = activeMonthDrill
                        ? data.filter(function (r) { return String(r.DateKey || '').indexOf(activeMonthDrill) === 0; })
                        : data;
                    if (activeMonthDrill) {
                        $('#btnTrendBack').removeClass('d-none');
                        $('#trendChartTitle').html('Daily Task Status: ' + esc(activeMonthDrill) + ' <small class="text-muted fw-normal">(Click bar to view tasks)</small>');
                    } else {
                        $('#btnTrendBack').addClass('d-none');
                        $('#trendChartTitle').html('Daily Task Status Summary <small class="text-muted fw-normal">(Click bar to view tasks)</small>');
                    }
                    filtered.forEach(function (r) {
                        cats.push(r.DateLabel);
                        keys.push(r.DateKey);
                        sComp.push(r.Completed);
                        sPart.push(r.Partial);
                        sPend.push(r.Pending);
                        sUnf.push(r.NotFilled);
                        sNotAlloc.push(r.NotAllocated || 0);
                    });
                }

                var isDark = isDarkMode();
                if (trendChart) trendChart.destroy();
                trendChart = new ApexCharts(document.querySelector('#chartTrend'), {
                    theme: { mode: isDark ? 'dark' : 'light' },
                    chart: {
                        type: 'bar',
                        height: 310,
                        stacked: true,
                        background: 'transparent',
                        toolbar: { show: false },
                        events: {
                            dataPointSelection: function (event, chartContext, config) {
                                var k = keys[config.dataPointIndex];
                                var lbl = cats[config.dataPointIndex];
                                if (!k) return;
                                if (isMonthlyMode) {
                                    renderTrendView(k);
                                } else {
                                    openDrillDown('DATE', k, 'Tasks on ' + lbl);
                                }
                            }
                        }
                    },
                    colors: ['#16a34a', '#f59e0b', '#ef4444', '#64748b', '#8b5cf6'],
                    series: [
                        { name: 'Complete', data: sComp },
                        { name: 'Partially Complete', data: sPart },
                        { name: 'Pending', data: sPend },
                        { name: 'Not Filled', data: sUnf },
                        { name: 'Not Allocated', data: sNotAlloc }
                    ],
                    grid: {
                        padding: { left: 28, right: 16, bottom: 8 }
                    },
                    xaxis: {
                        categories: cats,
                        tickAmount: Math.min(cats.length, 12),
                        labels: {
                            rotate: -25,
                            rotateAlways: false,
                            hideOverlappingLabels: true,
                            trim: false,
                            style: { fontSize: '10.5px' }
                        }
                    },
                    yaxis: {
                        forceNiceScale: true,
                        labels: {
                            formatter: function (val) { return Math.round(val); }
                        }
                    },
                    legend: { position: 'top' },
                    plotOptions: { bar: { borderRadius: 4, columnWidth: '52%' } },
                    dataLabels: { enabled: false }
                });
                trendChart.render();
            }

            function renderCharts(trend, kpi, priority) {
                lastChartPayload = { trend: trend, kpi: kpi, priority: priority };
                rawTrendData = trend || [];
                renderTrendView(null);

                var isDark = isDarkMode();
                var k = (kpi && kpi[0]) || { CompletedCount: 0, PartialCount: 0, PendingCount: 0, NotFilledCount: 0 };
                var statusKeys = ['1', '2', '3', '0'];
                var statusLabels = ['Complete', 'Partially Complete', 'Pending', 'Not Filled'];
                if (donutChart) donutChart.destroy();
                donutChart = new ApexCharts(document.querySelector('#chartStatusDonut'), {
                    theme: { mode: isDark ? 'dark' : 'light' },
                    chart: {
                        type: 'donut',
                        height: 220,
                        background: 'transparent',
                        events: {
                            dataPointSelection: function (event, chartContext, config) {
                                var sk = statusKeys[config.dataPointIndex];
                                var sl = statusLabels[config.dataPointIndex];
                                openDrillDown('STATUS', sk, sl + ' Tasks');
                            }
                        }
                    },
                    labels: statusLabels,
                    series: [k.CompletedCount, k.PartialCount, k.PendingCount, k.NotFilledCount],
                    colors: ['#16a34a', '#f59e0b', '#ef4444', '#94a3b8'],
                    legend: { position: 'bottom', fontSize: '12px' }
                });
                donutChart.render();

                var pHtml = '<div class="small fw-bold text-muted mb-2">Priority Breakdown</div>';
                (priority || []).forEach(function (p) {
                    var pct = p.Total > 0 ? Math.round((p.Completed * 100) / p.Total) : 0;
                    pHtml += '<div class="d-flex justify-content-between small mb-1"><span>' + esc(p.PriorityType) + '</span><span><strong>' + p.Completed + '</strong> / ' + p.Total + '</span></div>' +
                        '<div class="progress progress-thin mb-2"><div class="progress-bar bg-success" style="width:' + pct + '%"></div></div>';
                });
                $('#priorityBreakdown').html(pHtml);
            }

            function renderDepartmentChart(departments) {
                if (!IS_ADMIN || !document.querySelector('#chartDepartment')) return;
                var cats = [], deptIds = [], sComp = [], sPart = [], sPend = [], sUnf = [];
                (departments || []).forEach(function (d) {
                    cats.push(d.DepartmentName);
                    deptIds.push(d.Department_ID);
                    sComp.push(d.Completed);
                    sPart.push(d.Partial);
                    sPend.push(d.Pending);
                    sUnf.push(d.NotFilled);
                });

                var isDark = isDarkMode();
                if (deptChart) deptChart.destroy();
                var chartHeight = Math.max(240, cats.length * 38 + 60);
                deptChart = new ApexCharts(document.querySelector('#chartDepartment'), {
                    theme: { mode: isDark ? 'dark' : 'light' },
                    chart: {
                        type: 'bar',
                        height: chartHeight,
                        stacked: true,
                        background: 'transparent',
                        toolbar: { show: false },
                        events: {
                            dataPointSelection: function (event, chartContext, config) {
                                var did = deptIds[config.dataPointIndex];
                                var dname = cats[config.dataPointIndex];
                                if (did !== undefined) openDrillDown('DEPARTMENT', did, 'Department: ' + dname);
                            }
                        }
                    },
                    plotOptions: { bar: { horizontal: true, barHeight: '55%', borderRadius: 3 } },
                    colors: ['#16a34a', '#f59e0b', '#ef4444', '#94a3b8'],
                    series: [
                        { name: 'Complete', data: sComp },
                        { name: 'Partially Complete', data: sPart },
                        { name: 'Pending', data: sPend },
                        { name: 'Not Filled', data: sUnf }
                    ],
                    xaxis: { categories: cats },
                    legend: { position: 'top' },
                    dataLabels: { enabled: false }
                });
                deptChart.render();
            }

            function renderPipelineAndProjects(pipeline, projects) {
                var p = (pipeline && pipeline[0]) || { Allocated: 0, Filled: 0, FwdToQA: 0, QAReviewed: 0, PMReviewed: 0, FinalApproved: 0 };
                var total = p.Allocated || 1;
                var steps = [
                    { name: '1. Allocated Tasks', count: p.Allocated, color: '#2563eb' },
                    { name: '2. Task Filled', count: p.Filled, color: '#0d6b63' },
                    { name: '3. Forwarded to QA', count: p.FwdToQA, color: '#7c3aed' },
                    { name: '4. QA Reviewed', count: p.QAReviewed, color: '#d97706' },
                    { name: '5. PM Reviewed', count: p.PMReviewed, color: '#0284c7' },
                    { name: '6. Final Approved', count: p.FinalApproved, color: '#16a34a' }
                ];
                var pHtml = '';
                steps.forEach(function (s) {
                    var pct = Math.round((s.count * 100) / total);
                    pHtml += '<div class="pipeline-step">' +
                        '<div class="pipeline-meta"><span>' + s.name + '</span><span>' + s.count + ' (' + pct + '%)</span></div>' +
                        '<div class="progress progress-thin"><div class="progress-bar" style="width:' + pct + '%;background:' + s.color + ';"></div></div>' +
                        '</div>';
                });
                $('#pipelineContainer').html(pHtml);

                var $tbody = $('#tblTopProjects tbody').empty();
                (projects || []).forEach(function (pr) {
                    var pct = pr.TotalTasks > 0 ? Math.round((pr.Completed * 100) / pr.TotalTasks) : 0;
                    var pid = pr.ProjectId;
                    var pname = esc(pr.ProjectName);
                    $tbody.append(
                        '<tr class="project-row" data-project-id="' + pid + '" data-project-name="' + pname + '">' +
                        '<td class="fw-semibold">' + pname + '</td>' +
                        '<td class="text-center"><span class="badge badge-soft-info proj-status-drill" title="View All Tasks" data-project-id="' + pid + '" data-project-name="' + pname + '" data-status-key="ALL" data-status-label="All">' + pr.TotalTasks + '</span></td>' +
                        '<td class="text-center"><span class="badge badge-soft-success proj-status-drill" title="View Complete Tasks" data-project-id="' + pid + '" data-project-name="' + pname + '" data-status-key="1" data-status-label="Complete">' + pr.Completed + '</span></td>' +
                        '<td class="text-center"><span class="badge badge-soft-warning proj-status-drill" title="View Partial Tasks" data-project-id="' + pid + '" data-project-name="' + pname + '" data-status-key="2" data-status-label="Partial">' + pr.Partial + '</span></td>' +
                        '<td class="text-center"><span class="badge badge-soft-danger proj-status-drill" title="View Pending Tasks" data-project-id="' + pid + '" data-project-name="' + pname + '" data-status-key="3" data-status-label="Pending">' + pr.Pending + '</span></td>' +
                        '<td class="text-center"><span class="badge bg-secondary proj-status-drill" title="View Not Filled Tasks" data-project-id="' + pid + '" data-project-name="' + pname + '" data-status-key="0" data-status-label="Not Filled">' + pr.NotFilled + '</span></td>' +
                        '<td><div class="d-flex align-items-center gap-2"><div class="progress progress-thin flex-grow-1"><div class="progress-bar bg-success" style="width:' + pct + '%"></div></div><small class="fw-bold">' + pct + '%</small></div></td>' +
                        '</tr>'
                    );
                });
            }

            function renderMainTable(rows) {
                if (mainDt) {
                    mainDt.clear().destroy();
                    mainDt = null;
                }
                var $thead = $('#tblMainSummary thead').empty();
                var $tbody = $('#tblMainSummary tbody').empty();

                if (IS_ADMIN) {
                    $thead.html('<tr><th>Emp Code</th><th>Employee Name</th><th>Department</th><th>Designation</th><th>Allocated</th><th>Completed</th><th>Partial</th><th>Partial &rarr; Done</th><th>Pending</th><th>Not Filled</th><th>Last Filled</th><th>Action</th></tr>');
                    (rows || []).forEach(function (r) {
                        var eid = r.Emp_ID;
                        var desig = esc(r.Designation_Name || '-');
                        var ename = esc(r.Emp_Name) + ' (' + desig + ')';
                        var p2c = r.PartialToComplete || 0;
                        $tbody.append(
                            '<tr>' +
                            '<td><strong>' + esc(r.UserName) + '</strong></td>' +
                            '<td>' + esc(r.Emp_Name) + ' <small class="text-muted">(' + desig + ')</small></td>' +
                            '<td>' + esc(r.Department_Name) + '</td>' +
                            '<td>' + desig + '</td>' +
                            '<td><span class="badge badge-soft-info emp-status-drill" title="View All Tasks" data-emp-id="' + eid + '" data-emp-name="' + ename + '" data-status-key="ALL" data-status-label="All">' + r.Allocated + '</span></td>' +
                            '<td><span class="badge badge-soft-success emp-status-drill" title="View Completed Tasks" data-emp-id="' + eid + '" data-emp-name="' + ename + '" data-status-key="1" data-status-label="Complete">' + r.Completed + '</span></td>' +
                            '<td><span class="badge badge-soft-warning emp-status-drill" title="View Currently Partial Tasks" data-emp-id="' + eid + '" data-emp-name="' + ename + '" data-status-key="2" data-status-label="Partial">' + r.Partial + '</span></td>' +
                            '<td><span class="badge badge-soft-teal emp-status-drill" title="View Tasks Filled Partial First Then Completed" data-emp-id="' + eid + '" data-emp-name="' + ename + '" data-status-key="P2C" data-status-label="Partial to Complete">' + p2c + '</span></td>' +
                            '<td><span class="badge badge-soft-danger emp-status-drill" title="View Pending Tasks" data-emp-id="' + eid + '" data-emp-name="' + ename + '" data-status-key="3" data-status-label="Pending">' + r.Pending + '</span></td>' +
                            '<td><span class="badge bg-secondary emp-status-drill" title="View Not Filled Tasks" data-emp-id="' + eid + '" data-emp-name="' + ename + '" data-status-key="0" data-status-label="Not Filled">' + r.NotFilled + '</span></td>' +
                            '<td>' + esc(r.LastFilledDate) + '</td>' +
                            '<td><button type="button" class="btn btn-xs btn-outline-success btn-drill-emp" data-emp-id="' + eid + '" data-emp-name="' + ename + '">Drill Down</button></td>' +
                            '</tr>'
                        );
                    });
                } else {
                    $thead.html('<tr><th>Date</th><th>Project</th><th>Task Name</th><th>Priority</th><th>Status</th><th>Status History</th><th>QA Status</th><th>Remark</th></tr>');
                    (rows || []).forEach(function (r) {
                        var stCls = r.TastStatusId === 1 ? 'badge-soft-success' : (r.TastStatusId === 2 ? 'badge-soft-warning' : 'badge-soft-danger');
                        var hist = r.StatusHistory ? '<span class="badge badge-soft-teal">' + esc(r.StatusHistory) + '</span>' : '<span class="text-muted small">-</span>';
                        $tbody.append(
                            '<tr>' +
                            '<td>' + esc(r.AllocationDate) + '</td>' +
                            '<td>' + esc(r.ProjectName) + '</td>' +
                            '<td class="fw-semibold"><div class="taskname-cell">' + formatRichText(r.TaskName) + '</div></td>' +
                            '<td>' + esc(r.PriorityType) + '</td>' +
                            '<td><span class="badge ' + stCls + '">' + esc(r.StatusName) + '</span></td>' +
                            '<td>' + hist + '</td>' +
                            '<td>' + esc(r.QAStatus) + '</td>' +
                            '<td><div class="remark-cell">' + formatRichText(r.TaskRemark) + '</div></td>' +
                            '</tr>'
                        );
                    });
                }

                if ($.fn.DataTable) {
                    mainDt = $('#tblMainSummary').DataTable({
                        responsive: true,
                        autoWidth: false,
                        pageLength: 15,
                        order: [],
                        dom: 'Bfrtip',
                        buttons: ['excel', 'pdf', 'print']
                    });
                }
            }

            function openDrillDown(drillType, drillKey, title) {
                var f = getFilters();
                callWebMethod('GetDrillDownData', {
                    fromDate: f.fromDate,
                    toDate: f.toDate,
                    projectId: f.projectId,
                    filterEmpId: f.filterEmpId,
                    drillType: drillType,
                    drillKey: String(drillKey)
                }, function (res) {
                    var rows = res.rows || [];
                    var titleText = title || 'Drill-Down Details';
                    titleText += ' (' + rows.length + ' records)';
                    $('#drillModalTitle').text(titleText);

                    if (drillDt) {
                        drillDt.clear().destroy();
                        drillDt = null;
                    }
                    var $thead = $('#tblDrillDown thead').empty();
                    var $tbody = $('#tblDrillDown tbody').empty();
                    var hiddenCols = { 'emp_id': true, 'allocationid': true, 'projectid': true };
                    var headerMap = {
                        'AllocationDate': 'Date',
                        'EmployeeName': 'Employee',
                        'ProjectName': 'Project',
                        'TaskName': 'Task',
                        'PriorityType': 'Priority',
                        'StatusName': 'Status',
                        'StatusHistory': 'Status History',
                        'TotalTestCase': 'Total TC',
                        'PassTestCase': 'Pass TC',
                        'FailTestCase': 'Fail TC',
                        'EmpCode': 'Emp Code',
                        'MobileNo': 'Mobile',
                        'LastFilledDate': 'Last Filled',
                        'TodayStatus': 'Today Status',
                        'LeaveStatus': 'Leave Status',
                        'LeaveDay': 'Leave Day',
                        'LeaveType': 'Leave Type',
                        'AppliedDate': 'Applied Date',
                        'FromDate': 'From Date',
                        'ToDate': 'To Date'
                    };

                    if (rows.length > 0) {
                        var cols = Object.keys(rows[0]).filter(function (c) { return !hiddenCols[c.toLowerCase()]; });
                        var h = '<tr><th>S.No.</th>';
                        cols.forEach(function (c) { h += '<th>' + esc(headerMap[c] || c) + '</th>'; });
                        h += '</tr>';
                        $thead.html(h);
                        rows.forEach(function (r, idx) {
                            var tr = '<tr><td class="text-center fw-semibold">' + (idx + 1) + '</td>';
                            cols.forEach(function (c) {
                                var val = r[c];
                                if (c === 'Remark' || c === 'TaskRemark') {
                                    tr += '<td><div class="remark-cell">' + formatRichText(val) + '</div></td>';
                                } else if (c === 'TaskName') {
                                    tr += '<td><div class="taskname-cell">' + formatRichText(val) + '</div></td>';
                                } else if (c === 'StatusName' || c === 'TodayStatus' || c === 'LeaveStatus') {
                                    var sVal = String(val || '');
                                    var bCls = (sVal === 'Complete' || sVal === 'Filled Today' || sVal === 'Approved') ? 'badge-soft-success'
                                        : (sVal === 'Partially Complete' || sVal === 'Pending' ? 'badge-soft-warning'
                                        : (sVal === 'Rejected' ? 'badge-soft-danger' : 'bg-secondary text-white'));
                                    tr += '<td><span class="badge ' + bCls + '">' + esc(sVal) + '</span></td>';
                                } else if (c === 'StatusHistory') {
                                    tr += '<td>' + (val ? '<span class="badge badge-soft-teal">' + esc(val) + '</span>' : '<span class="text-muted small">-</span>') + '</td>';
                                } else {
                                    tr += '<td>' + esc(val) + '</td>';
                                }
                            });
                            tr += '</tr>';
                            $tbody.append(tr);
                        });
                    } else {
                        $thead.html('<tr><th>Info</th></tr>');
                        $tbody.html('<tr><td class="text-center text-muted py-4">No records found for this selection.</td></tr>');
                    }

                    if ($.fn.DataTable && rows.length > 0) {
                        drillDt = $('#tblDrillDown').DataTable({
                            responsive: false,
                            autoWidth: false,
                            pageLength: 10,
                            dom: 'Bfrtip',
                            buttons: ['excel', 'pdf', 'print']
                        });
                        if (!$('#tblDrillDown').parent().hasClass('dt-scroll-box')) {
                            $('#tblDrillDown').wrap('<div class="dt-scroll-box"></div>');
                        }
                    }

                    var modalEl = document.getElementById('drillDownModal');
                    var modal = bootstrap.Modal.getOrCreateInstance(modalEl);
                    $(modalEl).off('shown.bs.modal.dt').on('shown.bs.modal.dt', function () {
                        if (drillDt) {
                            drillDt.columns.adjust();
                        }
                    });
                    modal.show();
                });
            }

            function loadDashboard(includeFilters) {
                var f = getFilters();
                callWebMethod('GetDashboardData', {
                    fromDate: f.fromDate,
                    toDate: f.toDate,
                    projectId: f.projectId,
                    filterEmpId: f.filterEmpId,
                    includeFilters: !!includeFilters
                }, function (data) {
                    if (includeFilters) {
                        renderFilters(data.projectsFilter, data.employeesFilter);
                    }
                    renderKpis(data.kpi);
                    renderCharts(data.trend, data.kpi, data.priority);
                    renderPipelineAndProjects(data.pipeline, data.topProjects);
                    renderDepartmentChart(data.department);
                    renderMainTable(data.mainTable);
                });
            }

            $(function () {
                setQuickRange('30d');
                loadDashboard(true);

                $('.quick-range-btn').on('click', function () {
                    $('.quick-range-btn').removeClass('active');
                    $(this).addClass('active');
                    setQuickRange($(this).data('range'));
                    loadDashboard(false);
                });

                $('#btnApplyFilter').on('click', function () {
                    $('#trendRangeLabel').text($('#txtFromDate').val() + ' to ' + $('#txtToDate').val());
                    loadDashboard(false);
                });

                $('#btnExportExcel').on('click', function () {
                    var f = getFilters();
                    $('#hfExpFromDate').val(f.fromDate);
                    $('#hfExpToDate').val(f.toDate);
                    $('#hfExpProjectId').val(f.projectId);
                    $('#hfExpEmpId').val(f.filterEmpId);
                    document.getElementById('btnServerExportExcel').click();
                });

                $('#ddlEmployee, #ddlProject').on('change', function () {
                    $('#trendRangeLabel').text($('#txtFromDate').val() + ' to ' + $('#txtToDate').val());
                    loadDashboard(false);
                });

                $('#btnTrendBack').on('click', function () {
                    renderTrendView(null);
                });

                $(document).on('click', '.mode', function () {
                    setTimeout(function () {
                        if (lastChartPayload) {
                            renderTrendView(activeMonthDrill);
                            var isDark = isDarkMode();
                            if (donutChart) donutChart.updateOptions({ theme: { mode: isDark ? 'dark' : 'light' } });
                            if (deptChart) deptChart.updateOptions({ theme: { mode: isDark ? 'dark' : 'light' } });
                        }
                    }, 80);
                });

                $(document).on('click', '.p2c-pill', function (e) {
                    e.stopPropagation();
                    openDrillDown('STATUS', 'P2C', 'Partial to Complete (History)');
                });

                $(document).on('click', '.kpi-card', function () {
                    openDrillDown($(this).data('drill-type'), $(this).data('drill-key'), $(this).data('drill-title'));
                });

                $(document).on('click', '.proj-status-drill', function (e) {
                    e.stopPropagation();
                    var pid = $(this).data('project-id');
                    var pname = $(this).data('project-name');
                    var skey = $(this).data('status-key');
                    var slabel = $(this).data('status-label');
                    openDrillDown('PROJECT', pid + '|' + skey, pname + ' — ' + slabel + ' Tasks');
                });

                $(document).on('click', '.project-row', function () {
                    openDrillDown('PROJECT', $(this).data('project-id') + '|ALL', 'Project: ' + $(this).data('project-name'));
                });

                $(document).on('click', '.emp-status-drill', function () {
                    var eid = $(this).data('emp-id');
                    var ename = $(this).data('emp-name');
                    var skey = $(this).data('status-key');
                    var slabel = $(this).data('status-label');
                    openDrillDown('EMPLOYEE', eid + '|' + skey, ename + ' — ' + slabel + ' Tasks');
                });

                $(document).on('click', '.btn-drill-emp', function () {
                    openDrillDown('EMPLOYEE', $(this).data('emp-id') + '|ALL', 'Tasks for ' + $(this).data('emp-name'));
                });
            });
        });
    </script>
</asp:Content>
