<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AdminDashboard.aspx.cs" Inherits="StudentManagementSystem.AdminDashboard" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Admin Dashboard - Student Management</title>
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
            max-width: 1400px;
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
        .filter-section {
            background: #f8f9fa;
            padding: 20px;
            border-radius: 10px;
            margin-bottom: 30px;
        }
        .filter-row {
            display: flex;
            gap: 15px;
            align-items: flex-end;
            flex-wrap: wrap;
        }
        .filter-group {
            flex: 1;
            min-width: 200px;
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
            padding: 10px 15px;
            border: 2px solid #e0e0e0;
            border-radius: 8px;
            font-size: 14px;
        }
        .btn {
            padding: 10px 25px;
            border: none;
            border-radius: 8px;
            font-size: 14px;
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
        .gridview-container {
            overflow-x: auto;
        }
        .gridview {
            width: 100%;
            border-collapse: collapse;
            margin-top: 20px;
        }
        .gridview th {
            background: #667eea;
            color: white;
            padding: 15px;
            text-align: left;
            font-weight: 600;
            border: 1px solid #5568d3;
        }
        .gridview td {
            padding: 12px 15px;
            border: 1px solid #e0e0e0;
        }
        .gridview tr:nth-child(even) {
            background: #f8f9fa;
        }
        .gridview tr:hover {
            background: #e9ecef;
        }
        .pager {
            margin-top: 20px;
            text-align: center;
        }
        .pager table {
            margin: 0 auto;
        }
        .pager td {
            padding: 8px 12px;
            margin: 0 5px;
        }
        .pager a {
            color: #667eea;
            text-decoration: none;
            font-weight: 600;
        }
        .pager span {
            color: white;
            background: #667eea;
            padding: 8px 12px;
            border-radius: 5px;
        }
        .message {
            padding: 15px;
            border-radius: 8px;
            margin-bottom: 20px;
            text-align: center;
        }
        .success-message {
            background: #d4edda;
            border: 1px solid #c3e6cb;
            color: #155724;
        }
        .error-message {
            background: #f8d7da;
            border: 1px solid #f5c6cb;
            color: #721c24;
        }
        .action-buttons {
            margin-bottom: 20px;
        }
    </style>
    <script type="text/javascript">
        function confirmDelete() {
            return confirm('Are you sure you want to delete this student record?');
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <h2>Student Management Dashboard</h2>
            
            <asp:Label ID="lblMessage" runat="server" CssClass="message" Visible="false"></asp:Label>
            
            <div class="action-buttons">
                <asp:Button ID="btnAddNew" runat="server" Text="+ Add New Student" CssClass="btn btn-success" OnClick="btnAddNew_Click" />
            </div>

            <div class="filter-section">
                <h3 style="margin-bottom: 15px; color: #333;">Filter Students</h3>
                <div class="filter-row">
                    <div class="filter-group">
                        <label>Course</label>
                        <asp:DropDownList ID="ddlFilterCourse" runat="server" CssClass="form-control" AutoPostBack="false">
                            <asp:ListItem Value="">-- All Courses --</asp:ListItem>
                            <asp:ListItem Value="Computer Science">Computer Science</asp:ListItem>
                            <asp:ListItem Value="Information Technology">Information Technology</asp:ListItem>
                            <asp:ListItem Value="Electronics">Electronics</asp:ListItem>
                            <asp:ListItem Value="Mechanical">Mechanical</asp:ListItem>
                            <asp:ListItem Value="Civil">Civil</asp:ListItem>
                            <asp:ListItem Value="Electrical">Electrical</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="filter-group">
                        <label>Enrollment Year</label>
                        <asp:DropDownList ID="ddlFilterYear" runat="server" CssClass="form-control" AutoPostBack="false">
                            <asp:ListItem Value="">-- All Years --</asp:ListItem>
                            <asp:ListItem Value="2025">2025</asp:ListItem>
                            <asp:ListItem Value="2024">2024</asp:ListItem>
                            <asp:ListItem Value="2023">2023</asp:ListItem>
                            <asp:ListItem Value="2022">2022</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="filter-group">
                        <label>Search by Name/Roll</label>
                        <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="Enter name or roll number"></asp:TextBox>
                    </div>
                    <div class="filter-group">
                        <asp:Button ID="btnFilter" runat="server" Text="Apply Filter" CssClass="btn btn-primary" OnClick="btnFilter_Click" />
                        <asp:Button ID="btnClearFilter" runat="server" Text="Clear" CssClass="btn btn-secondary" OnClick="btnClearFilter_Click" />
                    </div>
                </div>
            </div>

            <div class="gridview-container">
                <asp:GridView ID="gvStudents" runat="server" 
                    CssClass="gridview" 
                    AutoGenerateColumns="False" 
                    AllowPaging="True" 
                    PageSize="10"
                    OnPageIndexChanging="gvStudents_PageIndexChanging"
                    OnRowEditing="gvStudents_RowEditing"
                    OnRowCancelingEdit="gvStudents_RowCancelingEdit"
                    OnRowUpdating="gvStudents_RowUpdating"
                    OnRowDeleting="gvStudents_RowDeleting"
                    DataKeyNames="StudentID"
                    EmptyDataText="No student records found.">
                    
                    <Columns>
                        <asp:BoundField DataField="StudentID" HeaderText="Student ID" ReadOnly="True" />
                        <asp:BoundField DataField="StudentName" HeaderText="Name" />
                        <asp:BoundField DataField="RollNumber" HeaderText="Roll Number" />
                        <asp:BoundField DataField="Course" HeaderText="Course" />
                        <asp:BoundField DataField="EnrollmentDate" HeaderText="Enrollment Date" DataFormatString="{0:dd-MMM-yyyy}" />
                        <asp:BoundField DataField="EmailID" HeaderText="Email" />
                        <asp:BoundField DataField="MobileNumber" HeaderText="Mobile" />
                        
                        <asp:CommandField ShowEditButton="True" ButtonType="Button" 
                            EditText="Edit" UpdateText="Update" CancelText="Cancel"
                            ControlStyle-CssClass="btn btn-primary" />
                        
                        <asp:TemplateField HeaderText="Actions">
                            <ItemTemplate>
                                <asp:Button ID="btnDelete" runat="server" Text="Delete" 
                                    CommandName="Delete" 
                                    CssClass="btn btn-secondary"
                                    OnClientClick="return confirmDelete();" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    
                    <PagerStyle CssClass="pager" HorizontalAlign="Center" />
                    <PagerSettings Mode="NumericFirstLast" PageButtonCount="5" FirstPageText="First" LastPageText="Last" />
                </asp:GridView>
            </div>
        </div>
    </form>
</body>
</html>