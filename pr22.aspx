<%@ Page Language="C#" AutoEventWireup="true" CodeFile="pr22.aspx.cs" Inherits="pr22" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
        <asp:GridView ID="GridView1" runat="server" AllowPaging="True" 
            AutoGenerateColumns="False" AutoGenerateSelectButton="True" DataKeyNames="eno" 
            DataSourceID="SqlDataSource1" PageSize="3">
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
        <asp:SqlDataSource ID="SqlDataSource1" runat="server" 
            ConnectionString="<%$ ConnectionStrings:ConnectionString %>" 
            SelectCommand="SELECT * FROM [pr21]"></asp:SqlDataSource>
        <br />
        <br />
        <asp:DetailsView ID="DetailsView1" runat="server" AutoGenerateRows="False" 
            DataKeyNames="eno" DataSourceID="SqlDataSource2" Height="50px" Width="125px">
            <Fields>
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
            </Fields>
        </asp:DetailsView>
        <asp:SqlDataSource ID="SqlDataSource2" runat="server" 
            ConnectionString="<%$ ConnectionStrings:ConnectionString %>" 
            SelectCommand="SELECT * FROM [pr21] WHERE ([eno] = @eno)">
            <SelectParameters>
                <asp:ControlParameter ControlID="GridView1" Name="eno" 
                    PropertyName="SelectedValue" Type="Decimal" />
            </SelectParameters>
        </asp:SqlDataSource>
    
    </div>
    </form>
</body>
</html>
