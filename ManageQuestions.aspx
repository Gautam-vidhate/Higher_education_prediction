<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage.master" CodeFile="ManageQuestions.aspx.cs" Inherits="ManageQuestions" %>

<asp:Content ID="h" ContentPlaceHolderID="heading" runat="server">
    Manage Questions
</asp:Content>

<asp:Content ID="body" ContentPlaceHolderID="body" runat="server">
    <style>
        .questions-container {
            max-width: 1200px;
            margin: 0 auto;
            padding: 20px;
        }
        .filter-section {
            background: #f8f9fa;
            padding: 20px;
            border-radius: 8px;
            margin-bottom: 30px;
        }
        .questions-grid {
            background: white;
            border-radius: 8px;
            box-shadow: 0 2px 10px rgba(0,0,0,0.1);
            overflow: hidden;
        }
        .grid-header {
            background: #007bff;
            color: white;
            padding: 15px;
            font-weight: 600;
        }
        .question-item {
            border-bottom: 1px solid #eee;
            padding: 20px;
            transition: background-color 0.3s ease;
        }
        .question-item:hover {
            background-color: #f8f9fa;
        }
        .question-text {
            font-weight: 600;
            color: #333;
            margin-bottom: 10px;
        }
        .options-list {
            margin: 10px 0;
        }
        .option {
            padding: 5px 0;
            color: #666;
        }
        .correct-answer {
            color: #28a745;
            font-weight: 600;
        }
        .question-type {
            background: #e9ecef;
            padding: 4px 12px;
            border-radius: 20px;
            font-size: 12px;
            font-weight: 600;
            color: #495057;
        }
        .btn-delete {
            background: #dc3545;
            color: white;
            border: none;
            padding: 8px 15px;
            border-radius: 4px;
            cursor: pointer;
            font-size: 12px;
        }
        .btn-delete:hover {
            background: #c82333;
        }
        .stats-section {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
            gap: 20px;
            margin-bottom: 30px;
        }
        .stat-card {
            background: white;
            padding: 20px;
            border-radius: 8px;
            box-shadow: 0 2px 10px rgba(0,0,0,0.1);
            text-align: center;
        }
        .stat-number {
            font-size: 2em;
            font-weight: 700;
            color: #007bff;
        }
        .stat-label {
            color: #666;
            font-size: 14px;
        }
    </style>

    <div class="questions-container">
        <div class="stats-section">
            <div class="stat-card">
                <div class="stat-number"><asp:Label ID="lblTotalQuestions" runat="server" Text="0"></asp:Label></div>
                <div class="stat-label">Total Questions</div>
            </div>
            <div class="stat-card">
                <div class="stat-number"><asp:Label ID="lblAptitudeCount" runat="server" Text="0"></asp:Label></div>
                <div class="stat-label">Aptitude Questions</div>
            </div>
            <div class="stat-card">
                <div class="stat-number"><asp:Label ID="lblMathsCount" runat="server" Text="0"></asp:Label></div>
                <div class="stat-label">Maths Questions</div>
            </div>
            <div class="stat-card">
                <div class="stat-number"><asp:Label ID="lblEnglishCount" runat="server" Text="0"></asp:Label></div>
                <div class="stat-label">English Questions</div>
            </div>
        </div>

        <div class="filter-section">
            <div style="display: flex; gap: 15px; align-items: center;">
                <asp:Label runat="server" Text="Filter by Type:"></asp:Label>
                <asp:DropDownList ID="ddlFilterType" runat="server" CssClass="form-control" style="width: 200px;" AutoPostBack="true" OnSelectedIndexChanged="ddlFilterType_SelectedIndexChanged">
                    <asp:ListItem Value="">All Types</asp:ListItem>
                    <asp:ListItem Value="Aptitude">Aptitude</asp:ListItem>
                    <asp:ListItem Value="Maths">Mathematics</asp:ListItem>
                    <asp:ListItem Value="English">English</asp:ListItem>
                </asp:DropDownList>
                <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="btn btn-primary" OnClick="btnRefresh_Click" />
            </div>
        </div>

        <div class="questions-grid">
            <div class="grid-header">
                Questions List
            </div>
            <asp:Repeater ID="rptQuestions" runat="server" OnItemCommand="rptQuestions_ItemCommand">
                <ItemTemplate>
                    <div class="question-item">
                        <div style="display: flex; justify-content: between; align-items: flex-start;">
                            <div style="flex: 1;">
                                <div style="display: flex; gap: 10px; align-items: center; margin-bottom: 10px;">
                                    <span class="question-type"><%# Eval("type") %></span>
                                    <span style="font-size: 12px; color: #999;">ID: <%# Eval("qid") %></span>
                                </div>
                                <div class="question-text"><%# Eval("question") %></div>
                                <div class="options-list">
                                    <div class="option">A) <%# Eval("a1") %></div>
                                    <div class="option">B) <%# Eval("a2") %></div>
                                    <div class="option">C) <%# Eval("a3") %></div>
                                    <div class="option">D) <%# Eval("a4") %></div>
                                </div>
                                <div class="correct-answer">Correct Answer: <%# Eval("ans") %></div>
                            </div>
                            <div>
                                <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="btn-delete" 
                                    CommandName="DeleteQuestion" CommandArgument='<%# Eval("qid") %>' 
                                    OnClientClick="return confirm('Are you sure you want to delete this question?');" />
                            </div>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
            
            <asp:Panel ID="pnlNoQuestions" runat="server" Visible="false" style="padding: 40px; text-align: center; color: #666;">
                <div>No questions found.</div>
                <asp:HyperLink ID="lnkAddQuestion" runat="server" NavigateUrl="AddQuestions.aspx" 
                    style="color: #007bff; text-decoration: none; font-weight: 600;">Add your first question</asp:HyperLink>
            </asp:Panel>
        </div>
    </div>
</asp:Content>