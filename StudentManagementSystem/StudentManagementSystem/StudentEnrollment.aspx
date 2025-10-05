<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="StudentEnrollment.aspx.cs" Inherits="StudentManagementSystem.StudentEnrollment" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Student Enrollment</title>
    <style>
        * {
            margin: 0;
            padding: 0;
            box-sizing: border-box;
        }
        body {
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            min-height: 100vh;
            padding: 20px;
        }
        .container {
            max-width: 800px;
            margin: 0 auto;
            background: white;
            border-radius: 15px;
            box-shadow: 0 10px 40px rgba(0,0,0,0.2);
            padding: 40px;
        }
        h2 {
            color: #667eea;
            margin-bottom: 30px;
            text-align: center;
            font-size: 32px;
        }
        .form-group {
            margin-bottom: 25px;
        }
        label {
            display: block;
            margin-bottom: 8px;
            color: #333;
            font-weight: 600;
            font-size: 14px;
        }
        .form-control {
            width: 100%;
            padding: 12px 15px;
            border: 2px solid #e0e0e0;
            border-radius: 8px;
            font-size: 14px;
            transition: all 0.3s;
        }
        .form-control:focus {
            outline: none;
            border-color: #667eea;
            box-shadow: 0 0 0 3px rgba(102, 126, 234, 0.1);
        }
        .error-message {
            color: #e74c3c;
            font-size: 12px;
            margin-top: 5px;
            display: block;
        }
        .btn {
            padding: 12px 30px;
            border: none;
            border-radius: 8px;
            font-size: 16px;
            font-weight: 600;
            cursor: pointer;
            transition: all 0.3s;
            margin-right: 10px;
        }
        .btn-primary {
            background: #667eea;
            color: white;
        }
        .btn-primary:hover {
            background: #5568d3;
            transform: translateY(-2px);
            box-shadow: 0 5px 15px rgba(102, 126, 234, 0.4);
        }
        .btn-secondary {
            background: #95a5a6;
            color: white;
        }
        .btn-secondary:hover {
            background: #7f8c8d;
        }
        .btn-success {
            background: #27ae60;
            color: white;
        }
        .btn-success:hover {
            background: #229954;
        }
        .button-group {
            text-align: center;
            margin-top: 30px;
        }
        .success-message {
            background: #d4edda;
            border: 1px solid #c3e6cb;
            color: #155724;
            padding: 15px;
            border-radius: 8px;
            margin-bottom: 20px;
            text-align: center;
        }
        .row {
            display: flex;
            gap: 20px;
        }
        .col-6 {
            flex: 1;
        }
        @media (max-width: 768px) {
            .row {
                flex-direction: column;
            }
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <h2>Student Enrollment Form</h2>
            
            <asp:Label ID="lblMessage" runat="server" CssClass="success-message" Visible="false"></asp:Label>
            
            <div class="form-group">
                <label>Student Name <span style="color:red;">*</span></label>
                <asp:TextBox ID="txtStudentName" runat="server" CssClass="form-control" placeholder="Enter full name"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvStudentName" runat="server" 
                    ControlToValidate="txtStudentName" 
                    ErrorMessage="Student Name is required" 
                    CssClass="error-message" 
                    Display="Dynamic">
                </asp:RequiredFieldValidator>
            </div>

            <div class="row">
                <div class="col-6">
                    <div class="form-group">
                        <label>Roll Number <span style="color:red;">*</span></label>
                        <asp:TextBox ID="txtRollNumber" runat="server" CssClass="form-control" placeholder="e.g., ROLL001"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvRollNumber" runat="server" 
                            ControlToValidate="txtRollNumber" 
                            ErrorMessage="Roll Number is required" 
                            CssClass="error-message" 
                            Display="Dynamic">
                        </asp:RequiredFieldValidator>
                        <asp:CustomValidator ID="cvRollNumber" runat="server" 
                            ControlToValidate="txtRollNumber"
                            ErrorMessage="Roll Number already exists"
                            CssClass="error-message"
                            OnServerValidate="cvRollNumber_ServerValidate"
                            Display="Dynamic">
                        </asp:CustomValidator>
                    </div>
                </div>
                <div class="col-6">
                    <div class="form-group">
                        <label>Course <span style="color:red;">*</span></label>
                        <asp:DropDownList ID="ddlCourse" runat="server" CssClass="form-control">
                            <asp:ListItem Value="">-- Select Course --</asp:ListItem>
                            <asp:ListItem Value="Computer Science">Computer Science</asp:ListItem>
                            <asp:ListItem Value="Information Technology">Information Technology</asp:ListItem>
                            <asp:ListItem Value="Electronics">Electronics</asp:ListItem>
                            <asp:ListItem Value="Mechanical">Mechanical</asp:ListItem>
                            <asp:ListItem Value="Civil">Civil</asp:ListItem>
                            <asp:ListItem Value="Electrical">Electrical</asp:ListItem>
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvCourse" runat="server" 
                            ControlToValidate="ddlCourse" 
                            InitialValue=""
                            ErrorMessage="Please select a course" 
                            CssClass="error-message" 
                            Display="Dynamic">
                        </asp:RequiredFieldValidator>
                    </div>
                </div>
            </div>

            <div class="form-group">
                <label>Enrollment Date <span style="color:red;">*</span></label>
                <asp:TextBox ID="txtEnrollmentDate" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvEnrollmentDate" runat="server" 
                    ControlToValidate="txtEnrollmentDate" 
                    ErrorMessage="Enrollment Date is required" 
                    CssClass="error-message" 
                    Display="Dynamic">
                </asp:RequiredFieldValidator>
            </div>

            <div class="form-group">
                <label>Email ID <span style="color:red;">*</span></label>
                <asp:TextBox ID="txtEmailID" runat="server" CssClass="form-control" TextMode="Email" placeholder="student@example.com"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvEmailID" runat="server" 
                    ControlToValidate="txtEmailID" 
                    ErrorMessage="Email ID is required" 
                    CssClass="error-message" 
                    Display="Dynamic">
                </asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="revEmailID" runat="server" 
                    ControlToValidate="txtEmailID" 
                    ErrorMessage="Invalid email format" 
                    ValidationExpression="^\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$" 
                    CssClass="error-message" 
                    Display="Dynamic">
                </asp:RegularExpressionValidator>
            </div>

            <div class="form-group">
                <label>Mobile Number <span style="color:red;">*</span></label>
                <asp:TextBox ID="txtMobileNumber" runat="server" CssClass="form-control" placeholder="10 digit mobile number"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvMobileNumber" runat="server" 
                    ControlToValidate="txtMobileNumber" 
                    ErrorMessage="Mobile Number is required" 
                    CssClass="error-message" 
                    Display="Dynamic">
                </asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="revMobileNumber" runat="server" 
                    ControlToValidate="txtMobileNumber" 
                    ErrorMessage="Mobile Number must be 10 digits" 
                    ValidationExpression="^\d{10}$" 
                    CssClass="error-message" 
                    Display="Dynamic">
                </asp:RegularExpressionValidator>
            </div>

            <div class="button-group">
                <asp:Button ID="btnSubmit" runat="server" Text="Submit" CssClass="btn btn-primary" OnClick="btnSubmit_Click" />
                <asp:Button ID="btnReset" runat="server" Text="Reset" CssClass="btn btn-secondary" OnClick="btnReset_Click" CausesValidation="false" />
                <asp:Button ID="btnViewDashboard" runat="server" Text="View Dashboard" CssClass="btn btn-success" OnClick="btnViewDashboard_Click" CausesValidation="false" />
            </div>
        </div>
    </form>
</body>
</html>