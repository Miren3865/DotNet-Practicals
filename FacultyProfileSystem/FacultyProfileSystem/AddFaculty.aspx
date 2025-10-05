<%@ Page Title="Add Faculty" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AddFaculty.aspx.cs" Inherits="FacultyProfileSystem.AddFaculty" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .page-title {
            font-size: 24px;
            color: #333;
            margin-bottom: 25px;
            padding-bottom: 10px;
            border-bottom: 2px solid #667eea;
        }
        .form-row {
            display: grid;
            grid-template-columns: 1fr 1fr;
            gap: 20px;
            margin-bottom: 20px;
        }
        .form-group-full {
            margin-bottom: 20px;
        }
        .form-group label {
            display: block;
            margin-bottom: 8px;
            color: #333;
            font-weight: 500;
        }
        .form-group input,
        .form-group select {
            width: 100%;
            padding: 10px;
            border: 1px solid #ddd;
            border-radius: 5px;
            font-size: 14px;
        }
        .form-group input:focus,
        .form-group select:focus {
            outline: none;
            border-color: #667eea;
        }
        .form-group input[readonly] {
            background-color: #f5f5f5;
            cursor: not-allowed;
        }
        .validator {
            color: #dc3545;
            font-size: 12px;
            margin-top: 5px;
            display: block;
        }
        .button-group {
            display: flex;
            gap: 10px;
            margin-top: 30px;
        }
        .btn {
            padding: 12px 30px;
            border: none;
            border-radius: 5px;
            font-size: 16px;
            font-weight: 600;
            cursor: pointer;
            transition: all 0.3s;
        }
        .btn-primary {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
        }
        .btn-primary:hover {
            transform: translateY(-2px);
            box-shadow: 0 5px 15px rgba(102, 126, 234, 0.4);
        }
        .btn-secondary {
            background-color: #6c757d;
            color: white;
        }
        .btn-secondary:hover {
            background-color: #5a6268;
        }
        .success-message {
            background-color: #d4edda;
            border-left: 4px solid #28a745;
            color: #155724;
            padding: 15px;
            border-radius: 5px;
            margin-bottom: 20px;
        }
        .error-message {
            background-color: #f8d7da;
            border-left: 4px solid #dc3545;
            color: #721c24;
            padding: 15px;
            border-radius: 5px;
            margin-bottom: 20px;
        }
        @media (max-width: 768px) {
            .form-row {
                grid-template-columns: 1fr;
            }
        }
    </style>

    <h2 class="page-title">Add New Faculty Member</h2>
    
    <asp:Panel ID="pnlSuccess" runat="server" CssClass="success-message" Visible="false">
        <asp:Label ID="lblSuccess" runat="server"></asp:Label>
    </asp:Panel>
    
    <asp:Panel ID="pnlError" runat="server" CssClass="error-message" Visible="false">
        <asp:Label ID="lblError" runat="server"></asp:Label>
    </asp:Panel>

    <div class="form-row">
        <div class="form-group">
            <label>Employee ID</label>
            <asp:TextBox ID="txtEmployeeID" runat="server" ReadOnly="true" placeholder="Auto-generated"></asp:TextBox>
        </div>
        <div class="form-group">
            <label>Full Name <span style="color: red;">*</span></label>
            <asp:TextBox ID="txtFullName" runat="server" placeholder="Enter full name"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvFullName" runat="server" 
                ControlToValidate="txtFullName" 
                ErrorMessage="Full Name is required" 
                CssClass="validator" 
                Display="Dynamic">
            </asp:RequiredFieldValidator>
        </div>
    </div>

    <div class="form-row">
        <div class="form-group">
            <label>Department <span style="color: red;">*</span></label>
            <asp:DropDownList ID="ddlDepartment" runat="server">
                <asp:ListItem Value="">-- Select Department --</asp:ListItem>
                <asp:ListItem Value="Computer Science">Computer Science</asp:ListItem>
                <asp:ListItem Value="Information Technology">Information Technology</asp:ListItem>
                <asp:ListItem Value="Electronics">Electronics</asp:ListItem>
                <asp:ListItem Value="Mechanical">Mechanical</asp:ListItem>
                <asp:ListItem Value="Civil">Civil</asp:ListItem>
                <asp:ListItem Value="Mathematics">Mathematics</asp:ListItem>
                <asp:ListItem Value="Physics">Physics</asp:ListItem>
                <asp:ListItem Value="Chemistry">Chemistry</asp:ListItem>
            </asp:DropDownList>
            <asp:RequiredFieldValidator ID="rfvDepartment" runat="server" 
                ControlToValidate="ddlDepartment" 
                InitialValue=""
                ErrorMessage="Department is required" 
                CssClass="validator" 
                Display="Dynamic">
            </asp:RequiredFieldValidator>
        </div>
        <div class="form-group">
            <label>Highest Qualification <span style="color: red;">*</span></label>
            <asp:DropDownList ID="ddlQualification" runat="server">
                <asp:ListItem Value="">-- Select Qualification --</asp:ListItem>
                <asp:ListItem Value="Ph.D">Ph.D</asp:ListItem>
                <asp:ListItem Value="M.Tech">M.Tech</asp:ListItem>
                <asp:ListItem Value="M.E">M.E</asp:ListItem>
                <asp:ListItem Value="M.Sc">M.Sc</asp:ListItem>
                <asp:ListItem Value="M.Phil">M.Phil</asp:ListItem>
                <asp:ListItem Value="MBA">MBA</asp:ListItem>
            </asp:DropDownList>
            <asp:RequiredFieldValidator ID="rfvQualification" runat="server" 
                ControlToValidate="ddlQualification" 
                InitialValue=""
                ErrorMessage="Qualification is required" 
                CssClass="validator" 
                Display="Dynamic">
            </asp:RequiredFieldValidator>
        </div>
    </div>

    <div class="form-row">
        <div class="form-group">
            <label>Specialization <span style="color: red;">*</span></label>
            <asp:TextBox ID="txtSpecialization" runat="server" placeholder="e.g., Machine Learning, Database Systems"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvSpecialization" runat="server" 
                ControlToValidate="txtSpecialization" 
                ErrorMessage="Specialization is required" 
                CssClass="validator" 
                Display="Dynamic">
            </asp:RequiredFieldValidator>
        </div>
        <div class="form-group">
            <label>Experience (Years) <span style="color: red;">*</span></label>
            <asp:TextBox ID="txtExperience" runat="server" TextMode="Number" placeholder="Enter years of experience"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvExperience" runat="server" 
                ControlToValidate="txtExperience" 
                ErrorMessage="Experience is required" 
                CssClass="validator" 
                Display="Dynamic">
            </asp:RequiredFieldValidator>
            <asp:RangeValidator ID="rvExperience" runat="server" 
                ControlToValidate="txtExperience" 
                Type="Integer"
                MinimumValue="0"
                MaximumValue="50"
                ErrorMessage="Experience must be between 0 and 50 years" 
                CssClass="validator" 
                Display="Dynamic">
            </asp:RangeValidator>
        </div>
    </div>

    <div class="form-row">
        <div class="form-group">
            <label>Email ID <span style="color: red;">*</span></label>
            <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" placeholder="faculty@example.com"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvEmail" runat="server" 
                ControlToValidate="txtEmail" 
                ErrorMessage="Email is required" 
                CssClass="validator" 
                Display="Dynamic">
            </asp:RequiredFieldValidator>
            <asp:RegularExpressionValidator ID="revEmail" runat="server" 
                ControlToValidate="txtEmail" 
                ErrorMessage="Invalid email format" 
                ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
                CssClass="validator" 
                Display="Dynamic">
            </asp:RegularExpressionValidator>
        </div>
        <div class="form-group">
            <label>Mobile Number <span style="color: red;">*</span></label>
            <asp:TextBox ID="txtMobile" runat="server" placeholder="10-digit mobile number"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvMobile" runat="server" 
                ControlToValidate="txtMobile" 
                ErrorMessage="Mobile number is required" 
                CssClass="validator" 
                Display="Dynamic">
            </asp:RequiredFieldValidator>
            <asp:RegularExpressionValidator ID="revMobile" runat="server" 
                ControlToValidate="txtMobile" 
                ErrorMessage="Mobile number must be 10 digits" 
                ValidationExpression="^[6-9]\d{9}$"
                CssClass="validator" 
                Display="Dynamic">
            </asp:RegularExpressionValidator>
        </div>
    </div>

    <div class="button-group">
        <asp:Button ID="btnSubmit" runat="server" Text="Submit" CssClass="btn btn-primary" OnClick="btnSubmit_Click" />
        <asp:Button ID="btnReset" runat="server" Text="Reset" CssClass="btn btn-secondary" OnClick="btnReset_Click" CausesValidation="false" />
    </div>
</asp:Content>