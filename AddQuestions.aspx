<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage.master" CodeFile="AddQuestions.aspx.cs" Inherits="AddQuestions" %>

<asp:Content ID="h" ContentPlaceHolderID="heading" runat="server">
    Add Questions
</asp:Content>

<asp:Content ID="body" ContentPlaceHolderID="body" runat="server">
    <style>
        .question-form {
            max-width: 800px;
            margin: 0 auto;
            padding: 30px;
            background: #fff;
            border-radius: 10px;
            box-shadow: 0 4px 15px rgba(0,0,0,0.1);
        }
        .form-group {
            margin-bottom: 25px;
        }
        .form-label {
            font-weight: 600;
            color: #333;
            margin-bottom: 8px;
            display: block;
        }
        .form-control {
            width: 100%;
            padding: 12px 15px;
            border: 2px solid #e1e5e9;
            border-radius: 6px;
            font-size: 14px;
            transition: border-color 0.3s ease;
        }
        .form-control:focus {
            border-color: #007bff;
            outline: none;
            box-shadow: 0 0 0 3px rgba(0,123,255,0.1);
        }
        .btn-submit {
            background: linear-gradient(45deg, #007bff, #0056b3);
            color: white;
            padding: 12px 30px;
            border: none;
            border-radius: 6px;
            font-size: 16px;
            font-weight: 600;
            cursor: pointer;
            transition: all 0.3s ease;
            margin-right: 10px;
        }
        .btn-submit:hover {
            transform: translateY(-2px);
            box-shadow: 0 4px 12px rgba(0,123,255,0.3);
        }
        .btn-clear {
            background: #6c757d;
            color: white;
            padding: 12px 30px;
            border: none;
            border-radius: 6px;
            font-size: 16px;
            font-weight: 600;
            cursor: pointer;
            transition: all 0.3s ease;
        }
        .btn-clear:hover {
            background: #5a6268;
            transform: translateY(-2px);
        }
        .options-grid {
            display: grid;
            grid-template-columns: 1fr 1fr;
            gap: 15px;
        }
        .success-message {
            background: #d4edda;
            color: #155724;
            padding: 12px 20px;
            border-radius: 6px;
            margin-bottom: 20px;
            border: 1px solid #c3e6cb;
        }
        .error-message {
            background: #f8d7da;
            color: #721c24;
            padding: 12px 20px;
            border-radius: 6px;
            margin-bottom: 20px;
            border: 1px solid #f5c6cb;
        }
        .question-counter {
            background: #e9ecef;
            padding: 10px 15px;
            border-radius: 6px;
            margin-bottom: 20px;
            text-align: center;
            font-weight: 600;
        }
    </style>

    <div class="question-form">
        <div class="question-counter">
            <asp:Label ID="lblQuestionCount" runat="server" Text="Total Questions: 0"></asp:Label>
        </div>
        
        <asp:Panel ID="pnlMessage" runat="server" Visible="false">
            <asp:Label ID="lblMessage" runat="server"></asp:Label>
        </asp:Panel>

        <div class="form-group">
            <asp:Label ID="Label1" runat="server" Text="Question Type *" CssClass="form-label"></asp:Label>
            <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control">
                <asp:ListItem Value="">--Select Question Type--</asp:ListItem>
                <asp:ListItem Value="Aptitude">Aptitude</asp:ListItem>
                <asp:ListItem Value="Maths">Mathematics</asp:ListItem>
                <asp:ListItem Value="English">English</asp:ListItem>
                <asp:ListItem Value="Science">Science</asp:ListItem>
                <asp:ListItem Value="General Knowledge">General Knowledge</asp:ListItem>
            </asp:DropDownList>
        </div>

        <div class="form-group">
            <asp:Label ID="Label2" runat="server" Text="Question *" CssClass="form-label"></asp:Label>
            <asp:TextBox ID="TextBox1" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" placeholder="Enter your question here..."></asp:TextBox>
        </div>

        <div class="options-grid">
            <div class="form-group">
                <asp:Label ID="Label3" runat="server" Text="Option A *" CssClass="form-label"></asp:Label>
                <asp:TextBox ID="TextBox2" runat="server" CssClass="form-control" placeholder="Option A"></asp:TextBox>
            </div>
            <div class="form-group">
                <asp:Label ID="Label4" runat="server" Text="Option B *" CssClass="form-label"></asp:Label>
                <asp:TextBox ID="TextBox3" runat="server" CssClass="form-control" placeholder="Option B"></asp:TextBox>
            </div>
            <div class="form-group">
                <asp:Label ID="Label5" runat="server" Text="Option C *" CssClass="form-label"></asp:Label>
                <asp:TextBox ID="TextBox4" runat="server" CssClass="form-control" placeholder="Option C"></asp:TextBox>
            </div>
            <div class="form-group">
                <asp:Label ID="Label6" runat="server" Text="Option D *" CssClass="form-label"></asp:Label>
                <asp:TextBox ID="TextBox5" runat="server" CssClass="form-control" placeholder="Option D"></asp:TextBox>
            </div>
        </div>

        <div class="form-group">
            <asp:Label ID="Label7" runat="server" Text="Correct Answer *" CssClass="form-label"></asp:Label>
            <asp:DropDownList ID="ddlCorrectAnswer" runat="server" CssClass="form-control">
                <asp:ListItem Value="">--Select Correct Answer--</asp:ListItem>
                <asp:ListItem Value="A">Option A</asp:ListItem>
                <asp:ListItem Value="B">Option B</asp:ListItem>
                <asp:ListItem Value="C">Option C</asp:ListItem>
                <asp:ListItem Value="D">Option D</asp:ListItem>
            </asp:DropDownList>
        </div>

        <div class="form-group" style="text-align: center; margin-top: 30px;">
            <asp:Button ID="Button1" runat="server" Text="Add Question" OnClick="Button1_Click" CssClass="btn-submit" />
            <asp:Button ID="btnClear" runat="server" Text="Clear Form" OnClick="btnClear_Click" CssClass="btn-clear" />
        </div>
    </div>

    <script type="text/javascript">
        function validateForm() {
            var type = document.getElementById('<%= DropDownList1.ClientID %>').value;
            var question = document.getElementById('<%= TextBox1.ClientID %>').value;
            var optionA = document.getElementById('<%= TextBox2.ClientID %>').value;
            var optionB = document.getElementById('<%= TextBox3.ClientID %>').value;
            var optionC = document.getElementById('<%= TextBox4.ClientID %>').value;
            var optionD = document.getElementById('<%= TextBox5.ClientID %>').value;
            var answer = document.getElementById('<%= ddlCorrectAnswer.ClientID %>').value;
            
            if (type === '' || question.trim() === '' || optionA.trim() === '' || 
                optionB.trim() === '' || optionC.trim() === '' || optionD.trim() === '' || answer === '') {
                alert('Please fill all required fields!');
                return false;
            }
            return true;
        }
    </script>

</asp:Content>