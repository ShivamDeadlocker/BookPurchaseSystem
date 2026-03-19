<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Customer.aspx.cs" Inherits="Customer" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Customer</title>
</head>

<body style="font-family: Arial;">

    <form id="form1" runat="server">

        <div>

            <div style="display: flex; justify-content: center;">
                <h1>Inogic Customers Details</h1>
            </div>

            <br />

            <div style="display: flex; justify-content: center; gap: 40px; font-size: 20px;">
                <asp:HyperLink ID="CustomerHome" runat="server" NavigateUrl="Home.aspx">Home</asp:HyperLink>
                <asp:HyperLink ID="CustomerPageIn" runat="server" NavigateUrl="Inventory.aspx">Inventory</asp:HyperLink>
                <asp:HyperLink ID="Order" runat="server" NavigateUrl="Order.aspx">Order</asp:HyperLink>
                <asp:HyperLink ID="Report" runat="server" NavigateUrl="Report.aspx">Report</asp:HyperLink>
            </div>

            <br />
            <br />

            <div style="display: flex; justify-content: center;">

                <table style="border: 1px solid #aaa; border-radius: 8px; padding: 20px;">

                    <tr>
                        <td style="padding: 10px;">Customer ID :</td>
                        <td style="padding: 10px;">
                            <asp:DropDownList ID="ddl_CustId" runat="server" AutoPostBack="True"
                                OnSelectedIndexChanged="ddl_CustId_SelectedIndexChanged">
                            </asp:DropDownList>
                        </td>
                    </tr>

                    <tr>
                        <td style="padding: 10px;">Customer Name :</td>
                        <td style="padding: 10px;">
                            <asp:TextBox ID="txt_Name" runat="server"></asp:TextBox>
                        </td>
                    </tr>

                    <tr>
                        <td style="padding: 10px;">Customer Address :</td>
                        <td style="padding: 10px;">
                            <asp:TextBox ID="txt_Address" runat="server"></asp:TextBox>
                        </td>
                    </tr>

                    <tr>
                        <td style="padding: 10px;">Mobile Number :</td>
                        <td style="padding: 10px;">
                            <asp:TextBox ID="txt_MNumber" runat="server"></asp:TextBox>
                        </td>
                    </tr>

                    <tr>
                        <td style="padding: 10px; vertical-align: top;">Operations :</td>
                        <td style="padding: 10px;">

                            <asp:Button ID="btn_Add" runat="server" Text="Add" OnClick="btn_Add_Click" />
                            &nbsp;
                            <asp:Button ID="btn_Save" runat="server" Text="Save" OnClick="btn_Save_Click" />

                            <br />
                            <br />

                            <asp:Button ID="btn_Edit" runat="server" Text="Edit" OnClick="btn_Edit_Click" />
                            &nbsp;
                            <asp:Button ID="btn_Update" runat="server" Text="Update" OnClick="btn_Update_Click" />

                            <br />
                            <br />

                            <asp:Button ID="btn_Delete" runat="server" Text="Delete" OnClick="btn_Delete_Click" />

                        </td>
                    </tr>

                    <tr>
                        <td style="padding: 10px;">Message :</td>
                        <td style="padding: 10px;">
                            <asp:Label ID="lbl_Msg" runat="server"></asp:Label>

                            <br />
                            <br />

                            <asp:Button ID="btn_ResetMsg" runat="server" Text="Reset"
                                OnClick="btn_ResetMsg_Click" />
                        </td>
                    </tr>

                </table>

            </div>

        </div>

    </form>

</body>
</html>
