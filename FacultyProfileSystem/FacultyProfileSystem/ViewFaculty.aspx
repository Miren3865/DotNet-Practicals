<%@ Page Title="View Faculty" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ViewFaculty.aspx.cs" Inherits="FacultyProfileSystem.ViewFaculty" %>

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
        .search-section {
            background-color: #f8f9fa;
            padding: 20px;
            border-radius: 5px;
            margin-bottom: 25px;
            display: flex;
            gap: 10px;
            align-items: center;
        }
        .search-section input {
            flex: 1;
            padding: 10px;
            border: 1px solid #ddd;
            border-radius: 5px;
            font-size: 14px;
        }
        .btn {
            padding: 10px 25px;
            border: none;
            border-radius: 5px;
            font-size: 14px;
            font-weight: 600;
            cursor: pointer;
            transition: all 0.3s;
        }
        .btn-search {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
        }
        .btn-search:hover {
            transform: translateY(-2px);
        }
        .btn-refresh {
            background-color: #28a745;
            color: white;
        }
        .btn-refresh:hover {
            background-color: #218838;
        }
        .grid-container {
            overflow-x: auto;
        }
        .faculty-grid {
            width: 100%;
            border-collapse: collapse;
            background-color: white;
        }
        .faculty-grid th {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            padding: 12px;
            text-align: left;
            font-weight: 600;
            white-space: nowrap;
        }
        .faculty-grid td {
            padding: 12px;
            border-bottom: 1px solid #e1e4e8;
        }
        .faculty-grid tr:hover {
            background-color: #f6f8fa;
        }
        .no-data {
            text-align: center;
            padding: 40px;
            color: #666;
            font-size: 16px;
        }
        .info-message {
            background-color: #e7f3ff;
            border-left: 4px solid #2196F3;
            padding: 15px;
            border-radius: 5px;
            margin-bottom: 20px;
        }
        .btn-delete {
            background-color: #dc3545;
            color: white;
            padding: 6px 15px;
            border: none;
            border-radius: 4px;
            cursor: pointer;
            font-size: 13px;
        }
        .btn-delete:hover {
            background-color: #c82333;
        }
        .record-count {
            margin-bottom: 15px;
            font-weight: 600;
            color: #667eea;
        }
    </style>

    <h2 class="page-title">Faculty Directory</h2>

    <asp:Panel ID="pnlInfo" runat="server" CssClass="info-message" Visible="false">
        <asp:Label ID="lblInfo" runat="server"></asp:Label>
    </asp:Panel>

    <div class="search-section">
        <asp:TextBox ID="txtSearch" runat="server" placeholder="Search by name, department, or employee ID..."></asp:TextBox>
        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-search" OnClick="btnSearch_Click" CausesValidation="false" />
        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="btn btn-refresh" OnClick="btnRefresh_Click" CausesValidation="false" />
    </div>

    <div class="record-count">
        <asp:Label ID="lblRecordCount" runat="server"></asp:Label>
    </div>

    <div class="grid-container">
        <asp:GridView ID="gvFaculty" runat="server" 
            CssClass="faculty-grid" 
            AutoGenerateColumns="False"
            EmptyDataText="No faculty records found."
            OnRowDeleting="gvFaculty_RowDeleting"
            DataKeyNames="FacultyID">
            <Columns>
                <asp:BoundField DataField="EmployeeID" HeaderText="Employee ID" />
                <asp:BoundField DataField="FullName" HeaderText="Full Name" />
                <asp:BoundField DataField="Department" HeaderText="Department" />
                <asp:BoundField DataField="HighestQualification" HeaderText="Qualification" />
                <asp:BoundField DataField="Specialization" HeaderText="Specialization" />
                <asp:BoundField DataField="Experience" HeaderText="Experience (Years)" />
                <asp:BoundField DataField="EmailID" HeaderText="Email" />
                <asp:BoundField DataField="MobileNumber" HeaderText="Mobile" />
                <asp:BoundField DataField="CreatedDate" HeaderText="Added On" DataFormatString="{0:dd-MMM-yyyy}" />
                <asp:CommandField ShowDeleteButton="True" DeleteText="Delete" ButtonType="Button" 
                    ControlStyle-CssClass="btn-delete" HeaderText="Action" />
            </Columns>
            <EmptyDataTemplate>
                <div class="no-data">
                    <p>📋 No faculty records available</p>
                    <p style="font-size: 14px; margin-top: 10px;">Add faculty members to see them here.</p>
                </div>
            </EmptyDataTemplate>
        </asp:GridView>
    </div>
</asp:Content>