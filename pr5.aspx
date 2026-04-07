<%@ Page Language="C#" AutoEventWireup="true" CodeFile="pr5.aspx.cs" Inherits="pr5" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <p>
        <br />
&nbsp;
        <asp:ListBox ID="ListBox1" runat="server"  Height="146px" 
            SelectionMode="Multiple" Width="130px">
            <asp:ListItem>max</asp:ListItem>
            <asp:ListItem>lucas</asp:ListItem>
            <asp:ListItem>dustin</asp:ListItem>
            <asp:ListItem>will</asp:ListItem>
            <asp:ListItem>joyce</asp:ListItem>
            <asp:ListItem>steve</asp:ListItem>
        </asp:ListBox>
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:TextBox ID="TextBox1" runat="server" Enabled="False" Height="110px" 
            TextMode="MultiLine" Width="261px"></asp:TextBox>
    </p>
    <p>
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:Button ID="Button1" runat="server" onclick="Button1_Click" Text="ADD" />
    </p>
    </form>
</body>
</html>
