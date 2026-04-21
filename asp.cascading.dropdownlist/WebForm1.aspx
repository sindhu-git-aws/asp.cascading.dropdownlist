<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="asp.cascading.dropdownlist.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:DropDownList  ID="ddlcountry" runat="server" AutoPostBack ="true" OnSelectedIndexChanged="ddlcountry_SelectedIndexChanged" />
            <asp:DropDownList ID  ="ddlstate" runat="server"  AutoPostBack ="true" />
        </div>
    </form>
</body>
</html>
