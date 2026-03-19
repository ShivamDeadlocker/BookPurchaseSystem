<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Login Page</title>
</head>

<body style="margin: 0; height: 100vh; display: flex; justify-content: center; align-items: center; font-family: Arial;">

    <form id="form1" runat="server">

        <div style="padding: 30px; border: 1px solid #aaa; border-radius: 8px; box-shadow: 0 2px 8px rgba(0,0,0,0.1);">

            <h2 style="text-align: center; margin-top: 0;">Login</h2>

            <table style="border-collapse: collapse;">

                <tr>
                    <td style="padding: 10px;">User Name :</td>
                    <td style="padding: 10px;">
                        <asp:TextBox ID="txt_Uname" runat="server" Style="width: 200px;"></asp:TextBox>
                    </td>
                </tr>

                <tr>
                    <td style="padding: 10px;">Password :</td>
                    <td style="padding: 10px;">
                        <asp:TextBox ID="txt_Pwd" runat="server" TextMode="Password" Style="width: 200px;"></asp:TextBox>
                    </td>
                </tr>

                <tr>
                    <td></td>
                    <td style="padding: 10px;">
                        <asp:Button ID="btn_Login" runat="server" Text="Login" OnClick="btn_Login_Click" Style="width: 120px;" />
                    </td>
                </tr>

                <tr>
                    <td></td>
                    <td style="padding: 10px;">
                        <asp:Label ID="lbl_Msg" runat="server"></asp:Label>
                    </td>
                </tr>

            </table>

        </div>

    </form>

</body>
</html>
