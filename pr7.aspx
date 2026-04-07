<%@ Page Language="C#" AutoEventWireup="true" CodeFile="pr7.aspx.cs" Inherits="pr7" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
        Select Courses :<br />
        <br />
        <asp:CheckBoxList ID="CheckBoxList1" runat="server" AutoPostBack="True" 
            onselectedindexchanged="CheckBoxList1_SelectedIndexChanged" 
            RepeatDirection="Horizontal">
            <asp:ListItem>java</asp:ListItem>
            <asp:ListItem>php</asp:ListItem>
            <asp:ListItem>c++</asp:ListItem>
        </asp:CheckBoxList>
        <br />
        <br />
        Select Courses :
        <br />
&nbsp;&nbsp;&nbsp;
        <br />
&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:ListBox ID="ListBox1" runat="server" AutoPostBack="True" 
            SelectionMode="Multiple">
        </asp:ListBox>
        <br />
        <br />
        <asp:Label ID="Label1" runat="server" Text="Label"></asp:Label>
    
    </div>
    </form>
</body>
</html>
