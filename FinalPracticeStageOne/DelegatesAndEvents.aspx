<%@ Page Language="C#" AutoEventWireup="true" CodeFile="DelegatesAndEvents.aspx.cs" Inherits="DelegatesAndEvents" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <asp:Button ID="btn_SingleCast" runat="server" Text="Single Cast Delegates" OnClick="btn_SingleCast_Click" />
        <br />
        <br />
        <asp:Button ID="btn_MultiCast" runat="server" Text="Multicast Delegate" OnClick="btn_MultiCast_Click" />
    </div>
    </form>
</body>
</html>
