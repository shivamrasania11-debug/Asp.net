<%@ Page Language="C#" AutoEventWireup="true" CodeFile="p12.aspx.cs" Inherits="p12" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
        username :
        <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
&nbsp;&nbsp;
        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" 
            ControlToValidate="TextBox1" ErrorMessage="RequiredFieldValidator"></asp:RequiredFieldValidator>
&nbsp;<asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" 
            ControlToValidate="TextBox1" ErrorMessage="min 5 " 
            ValidationExpression="[a-z A-Z 0-9]{5,}$"></asp:RegularExpressionValidator>
        <br />
        mobile number:
        <asp:TextBox ID="TextBox2" runat="server"></asp:TextBox>
&nbsp;&nbsp;
        <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" 
            ControlToValidate="TextBox2" ErrorMessage="must be 10" 
            ValidationExpression="[a-zA-Z0-9]{10,}$"></asp:RegularExpressionValidator>
        <br />
        date of birth: 
        <asp:TextBox ID="TextBox3" runat="server" TextMode="Date"></asp:TextBox>
&nbsp;
        <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" 
            ControlToValidate="TextBox3" ErrorMessage="1980 to 2010" 
            ValidationExpression="^(198[0-9] | 199[0-9] | 200[0-9] |2010)-(0[1-9] | 1[0-2]) - (0[1-9][12][0-9] | 3[01])$"></asp:RegularExpressionValidator>
        <br />
        pin code: :
        <asp:TextBox ID="TextBox4" runat="server"></asp:TextBox>
        &nbsp;&nbsp;&nbsp;
        <asp:RegularExpressionValidator ID="RegularExpressionValidator4" runat="server" 
            ControlToValidate="TextBox4" ErrorMessage="must 6 digit" 
            ValidationExpression="[0-9]{6}"></asp:RegularExpressionValidator>
        <br />
        salary :
        <asp:TextBox ID="TextBox5" runat="server"></asp:TextBox>
        &nbsp;
        <asp:RangeValidator ID="RangeValidator1" runat="server" 
            ControlToValidate="TextBox5" ErrorMessage="must be 10000 to 100000" 
            MaximumValue="100000" MinimumValue="10000" Type="Integer"></asp:RangeValidator>
        <br />
        website url :
        <asp:TextBox ID="TextBox6" runat="server"></asp:TextBox>
        &nbsp;
        <asp:RegularExpressionValidator ID="RegularExpressionValidator5" runat="server" 
            ControlToValidate="TextBox6" ErrorMessage="RegularExpressionValidator" 
            ValidationExpression="http(s)?://([\w-]+\.)+[\w-]+(/[\w- ./?%&amp;=]*)?"></asp:RegularExpressionValidator>
        <br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:Button ID="Button1" runat="server" Text="submit" />
    
    </div>
    </form>
</body>
</html>
