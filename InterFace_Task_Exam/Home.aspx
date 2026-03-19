<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Home.aspx.cs" Inherits="Home" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            Select Your Payment Methods:
            <br />
            <br />
            <asp:Button ID="btn_Credit_Card" runat="server" Text="Credit Card" OnClick="btn_Credit_Card_Click" />
            <br />
            <br />
            <asp:Button ID="btn_UPI" runat="server" Text="UPI" OnClick="btn_UPI_Click" />
            <br />
            <br />
            Select Your Notification Type:
            <br />
            <br />
            <asp:Button ID="btn_Email" runat="server" Text="Email Notification" OnClick="btn_Email_Click" />
            <br />
            <br />
            <asp:Button ID="btn_SMS" runat="server" Text="SMS" OnClick="btn_SMS_Click" />
            <br />
            <br />
            Select Your Logging Methods:
            <br />
            <br />
            <asp:Button ID="btn_File" runat="server" Text="File Loggs" OnClick="btn_FileLogs_Click" />
            <br />
            <br />
            <asp:Button ID="btn_Cloud" runat="server" Text="Cloud Loggs" OnClick="btn_CloudLoggs_Click" />
            <br />
            <br />
            <asp:Label ID="lbl_Payment" runat="server" Text="Payment Type"></asp:Label>
            <br />
            <br />
            <asp:Label ID="lbl_Notification" runat="server" Text="Notification Type"></asp:Label>
            <br />
            <br />
            <asp:Label ID="lbl_Logging" runat="server" Text="Logging Type"></asp:Label>
        </div>
    </form>
</body>
</html>
