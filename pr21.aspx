<%@ Page Language="C#" AutoEventWireup="true" CodeFile="pr21.aspx.cs" Inherits="pr21" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
    </div>
    <asp:DropDownList ID="DropDownList1" runat="server" AutoPostBack="True" 
        DataSourceID="SqlDataSource1" DataTextField="deptname" 
        DataValueField="deptname">
        <asp:ListItem>Engineer</asp:ListItem>
        <asp:ListItem>Accounting</asp:ListItem>
    </asp:DropDownList>
    <asp:SqlDataSource ID="SqlDataSource1" runat="server" 
        ConnectionString="<%$ ConnectionStrings:ConnectionString %>">
    </asp:SqlDataSource>
    <br />
    <br />
    <br />
    <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" 
        DataKeyNames="eno" DataSourceID="SqlDataSource2">
        <Columns>
            <asp:BoundField DataField="eno" HeaderText="eno" ReadOnly="True" 
                SortExpression="eno" />
            <asp:BoundField DataField="ename" HeaderText="ename" SortExpression="ename" />
            <asp:BoundField DataField="job" HeaderText="job" SortExpression="job" />
            <asp:BoundField DataField="hiredate" HeaderText="hiredate" 
                SortExpression="hiredate" />
            <asp:BoundField DataField="sal" HeaderText="sal" SortExpression="sal" />
            <asp:BoundField DataField="comm" HeaderText="comm" SortExpression="comm" />
            <asp:BoundField DataField="deptname" HeaderText="deptname" 
                SortExpression="deptname" />
        </Columns>
    </asp:GridView>
&nbsp;<asp:SqlDataSource ID="SqlDataSource2" runat="server" 
        ConnectionString="<%$ ConnectionStrings:ConnectionString %>" 
        SelectCommand="SELECT * FROM [pr21] WHERE ([deptname] = @deptname)">
        <SelectParameters>
            <asp:ControlParameter ControlID="DropDownList1" Name="deptname" 
                PropertyName="SelectedValue" Type="String" />
        </SelectParameters>
    </asp:SqlDataSource>
    <br />
    <br />
    </form>
</body>
</html>
