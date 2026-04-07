<%@ Page Language="C#" AutoEventWireup="true" CodeFile="pr14.aspx.cs" Inherits="pr9" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
        <br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:ListBox ID="ListBox1" runat="server" AutoPostBack="True">
            <asp:ListItem>monitor</asp:ListItem>
            <asp:ListItem>cpu</asp:ListItem>
            <asp:ListItem>keyborard</asp:ListItem>
            <asp:ListItem>mouse</asp:ListItem>
            <asp:ListItem>gamepad</asp:ListItem>
        </asp:ListBox>
        <br />
        <br />
        <br />
        <asp:CheckBox ID="CheckBox1" runat="server" Text="Show Full Details" />
        <br />
        <br />
&nbsp;&nbsp;&nbsp;
        <asp:Button ID="Button1" runat="server" onclick="Button1_Click" 
            Text="View Information" />
        <br />
    
    </div>
    </form>
</body>
</html>
