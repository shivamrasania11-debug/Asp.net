<%@ Page Language="C#" AutoEventWireup="true" CodeFile="pr4.aspx.cs" Inherits="pr4" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
        Enter Name :
        <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
        <br />
        <br />
&nbsp;
        <asp:CheckBox ID="CheckBox1" runat="server" Text="BOLD" />
&nbsp;<asp:CheckBox ID="CheckBox2" runat="server" Text="ITALIC" />
&nbsp;<asp:CheckBox ID="CheckBox3" runat="server" Text="UNDERLINE" />
        <br />
        <br />
&nbsp;
        <asp:RadioButton ID="RadioButton1" runat="server" GroupName="a" Text="RED" />
        <asp:RadioButton ID="RadioButton2" runat="server" GroupName="a" Text="GREEN" />
        <asp:RadioButton ID="RadioButton3" runat="server" GroupName="a" Text="PINK" />
        <br />
        <br />
&nbsp;Enter Message :
        <asp:TextBox ID="TextBox2" runat="server" TextMode="MultiLine"></asp:TextBox>
        <br />
        <br />
        <asp:Label ID="Label1" runat="server" Text="Label"></asp:Label>
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:Button ID="Button1" runat="server" onclick="Button1_Click" 
            Text="DISPLAY" />
&nbsp;
    
    </div>
    </form>
</body>
</html>
