<%@ Page Language="C#" AutoEventWireup="true" CodeFile="pr23.aspx.cs" Inherits="pr23" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    Employee Id :
    <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
    <asp:Button ID="Button1" runat="server" onclick="Button1_Click" Text="Get" />
    <br />
    Employee Name : 
    <asp:TextBox ID="TextBox2" runat="server"></asp:TextBox>
    <br />
    Employee City :
    <asp:TextBox ID="TextBox3" runat="server"></asp:TextBox>
    <br />
    Employee Age :
    <asp:TextBox ID="TextBox4" runat="server"></asp:TextBox>
    <br />
   Employee Sex :
    <asp:RadioButton ID="RadioButton1" runat="server" GroupName="a" Text="male" />
    <asp:RadioButton ID="RadioButton2" runat="server" GroupName="a" Text="female" />
    <br />
    Joining Date : 
    <asp:TextBox ID="TextBox6" runat="server"></asp:TextBox>
    <br />
    Contact :
    <asp:TextBox ID="TextBox7" runat="server"></asp:TextBox>
    <br />
    <br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
    <asp:Button ID="Button2" runat="server" onclick="Button2_Click" Text="Insert" />
&nbsp;<asp:Button ID="Button3" runat="server" Text="Update" 
        onclick="Button3_Click" />
&nbsp;<asp:Button ID="Button4" runat="server" Text="Delete" 
        onclick="Button4_Click" />
&nbsp;<asp:Button ID="Button5" runat="server" Text="Load" onclick="Button5_Click" />
    <br />
    <br />
&nbsp;
    <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" 
        DataKeyNames="id" >
        <Columns>
            <asp:BoundField DataField="id" HeaderText="id" ReadOnly="True" 
                SortExpression="id" />
            <asp:BoundField DataField="name" HeaderText="name" SortExpression="name" />
            <asp:BoundField DataField="city" HeaderText="city" SortExpression="city" />
            <asp:BoundField DataField="age" HeaderText="age" SortExpression="age" />
            <asp:BoundField DataField="gen" HeaderText="gen" SortExpression="gen" />
            <asp:BoundField DataField="doj" HeaderText="doj" SortExpression="doj" />
            <asp:BoundField DataField="phone" HeaderText="phone" SortExpression="phone" />
        </Columns>
    </asp:GridView>
    <asp:SqlDataSource ID="SqlDataSource1" runat="server" 
        ConnectionString="<%$ ConnectionStrings:ConnectionString %>" 
        SelectCommand="SELECT * FROM [emp23]"></asp:SqlDataSource>
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
    </form>
</body>
</html>
