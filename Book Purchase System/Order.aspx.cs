using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using CommonSqlClass;


public partial class Order : System.Web.UI.Page
{
    //Created a refrence variable of required classes 
    SqlConnection con;
    SqlCommand cmd;
    SqlDataReader rdr;
    DataTable dt;

    //Getting the Connection String From Web Config
    static string str = ConfigurationManager.ConnectionStrings["BookConStr"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            try
            {
                //txt_ID.Enabled = false;
                FetchMobile();
                FetchProduct();
                //FetchBill();
                //Disable();
                div_BillGeneration.Visible = false;
                //ddl_BillId_SelectedIndexChanged(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                //Response.Write(ex.Message);
                lbl_Msg.Text = ex.Message;

            }
            finally
            {
                if (rdr != null && !rdr.IsClosed)
                {
                    rdr.Close();
                }

                if (con != null && con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }
    }

    //Fetching Customer Mobile number data in the ddl
    public void FetchMobile()
    {
        #region method 1
        //rdr = MySqlFunctions.FetchReaderData("Select MobileNumber from CustomerMaster", str);

        //while (rdr.Read())
        //{
        //    ddl_MobileNumber.Items.Add(rdr[0].ToString());
        //}
        #endregion

        #region method 2
        MySqlFunctions.LoadDDL(ddl_MobileNumber, "Select MobileNumber from CustomerMaster", str);
        #endregion
    }

    //Fetching Product name data in the ddl
    public void FetchProduct()
    {
        #region method 1
        //rdr = MySqlFunctions.FetchReaderData("Select ProdName from ProductMaster", str);

        //while (rdr.Read())
        //{
        //    ddl_ProductName.Items.Add(rdr[0].ToString());
        //}
        #endregion

        #region method 2
        MySqlFunctions.LoadDDL(ddl_ProductName, "Select ProdName from ProductMaster", str);
        #endregion
    }

    //Fetching Bill Id data in the ddl
    //public void FetchBill()
    //{
    //    #region method 1
    //    //rdr = MySqlFunctions.FetchReaderData("Select BillNo from BillDetails", str);

    //    //while (rdr.Read())
    //    //{
    //    //    ddl_BillId.Items.Add(rdr[0].ToString());
    //    //}
    //    #endregion

    //    #region method 2
    //    MySqlFunctions.LoadDDL(ddl_BillId, "Select BillNo from BillDetails", str);
    //    #endregion
    //}

    //Enabling the input fields, ddl and buttons 

    public void Enable()
    {
        txt_Quantity.Enabled = true;
        ddl_MobileNumber.Enabled = true;
        ddl_ProductName.Enabled = true;
        //btn_Calculate.Enabled = true;
        btn_Generate.Enabled = true;
    }

    //Disabling the input fields, ddl and buttons 
    //public void Disable()
    //{
    //    txt_Quantity.Enabled = false;
    //    ddl_MobileNumber.Enabled = false;
    //    ddl_ProductName.Enabled = false;
    //    //btn_Calculate.Enabled = false;
    //    btn_Generate.Enabled = false;

    //}

    //Disabling the input fields and labels

    public void Reset()
    {
        //txt_ID.Text = "";
        txt_Quantity.Text = "";
        lbl_UPrice.Text = "";
        lbl_TPrice.Text = "";
        lbl_Msg.Text = "";
    }


    //Enabling the fields for generating the bills
    //protected void btn_Add_Click(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        Reset();
    //        Enable();
    //        //ddl_BillId.Enabled = false;
    //        btn_Add.Enabled = false;
    //        div_BillGeneration.Visible = false;
    //    }
    //    catch (Exception ex)
    //    {
    //        Response.Write(ex.Message);
    //    }
    //}


    #region approach 1 - For Calculating the Bills
    //protected void btn_Calculate_Click(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        string query = String.Format("Select Qty from ProductMaster where ProdName = '{0}'", ddl_ProductName.SelectedValue);
    //        object qty = MySqlFunctions.FetchSingleData(query, str);

    //        int uqty = Convert.ToInt32(txt_Quantity.Text);
    //        if (txt_Quantity.Text != "" && uqty > 0)
    //        {
    //            if ((int)qty < Convert.ToInt32(txt_Quantity.Text))
    //            {
    //                lbl_Msg.Text = "Insufficient Product Qantity in the Inventory!!!" + "<br/>" + "Available Quantity: " + qty;
    //                lbl_TPrice.Text = "";
    //            }
    //            else
    //            {
    //                int quantity = Convert.ToInt32(txt_Quantity.Text);
    //                int uprice = Convert.ToInt32(lbl_UPrice.Text);
    //                int tprice = quantity * uprice;
    //                lbl_TPrice.Text = tprice.ToString();
    //                lbl_Msg.Text = "Total Bill Calculated of Amount: " + tprice + "<br/>";
    //            }
    //        }
    //        else
    //        {
    //            lbl_Msg.Text = "Please Enter the Valid Quantity";
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        Response.Write(ex.Message);
    //    }

    //}
    #endregion

    #region approach 2 - For Calculating the Bills
    public bool CalculateBill()
    {
        string query = String.Format("Select Qty from ProductMaster where ProdName = '{0}'", ddl_ProductName.SelectedValue);
        object qty = MySqlFunctions.FetchSingleData(query, str);

        int uqty = Convert.ToInt32(txt_Quantity.Text);
        if (uqty <= 0) throw new Exception("Quantity can't be less then 0 or equals to zero!!!");
        if (txt_Quantity.Text != "" && uqty > 0)
        {
            if ((int)qty < Convert.ToInt32(txt_Quantity.Text))
            {
                lbl_Msg.Text = "Insufficient Product Qantity in the Inventory!!!" + "<br/>" + "Available Quantity: " + qty;
                lbl_TPrice.Text = "";
                return false;
            }
            else
            {
                int quantity = Convert.ToInt32(txt_Quantity.Text);
                int uprice = Convert.ToInt32(lbl_UPrice.Text);
                int tprice = quantity * uprice;
                lbl_TPrice.Text = tprice.ToString();
                lbl_Msg.Text = "Total Bill Calculated of Amount: " + tprice + "<br/>";
                return true;
            }
        }
        else
        {
            lbl_Msg.Text = "Please Check a Quantity, Unit Price Or Total Price Data!!!";
            return false;
        }
    }
    #endregion

    //Generate the Bill
    protected void btn_Generate_Click(object sender, EventArgs e)
    {
        try
        {
            #region related to approach 1
            //if (txt_Quantity.Text == "" || lbl_UPrice.Text == "" || lbl_TPrice.Text == "")
            //{
            //    lbl_Msg.Text = "Please Check a Quantity, Unit Price Or Total Price Data!!!";
            //}
            #endregion

            if (!CalculateBill())
            {
                //No Action Performed here; There is some error while calculating the bill
            }
            else
            {
                #region Generating the bill 
                int qty = Convert.ToInt32(txt_Quantity.Text);
                int totalBill = Convert.ToInt32(lbl_TPrice.Text);
                string mnumber = ddl_MobileNumber.SelectedValue;
                string pname = ddl_ProductName.SelectedValue;

                //Getting the Customer and Product ID 
                string cidQuery = String.Format("Select CustID from CustomerMaster where MobileNumber = '{0}'", mnumber);
                string pidQuery = String.Format("Select ProdID from ProductMaster where ProdName = '{0}'", pname);

                object cid = MySqlFunctions.FetchSingleData(cidQuery, str);
                object pid = MySqlFunctions.FetchSingleData(pidQuery, str);

                if (cid != null && pid != null)
                {
                    //Creating a SqlConnection Object
                    con = DBConnection.GetConnection(str);

                    //Opening the Connection
                    con.Open();

                    //Sql Query
                    string query = "Insert into BillDetails (CustID, ProdID, Qty, Total_Bill) Values (@CustID, @ProdID, @Qty, @Total_Bill)";
                    cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@CustID", (int)cid);
                    cmd.Parameters.AddWithValue("@ProdID", (int)pid);
                    cmd.Parameters.AddWithValue("@Qty", qty);
                    cmd.Parameters.AddWithValue("@Total_Bill", totalBill);

                    int count = cmd.ExecuteNonQuery();

                    if (count > 0)

                        lbl_Msg.Text += "Bill Generated!!!" + "<br/>";
                    //ddl_BillId.Enabled = true;
                    //btn_Add.Enabled = true;
                    #endregion

                    #region Updating the inventory

                    string cnameQuery = String.Format("Select CustName from CustomerMaster where MobileNumber = '{0}'", mnumber);
                    object cname = MySqlFunctions.FetchSingleData(cnameQuery, str);
                    string bidQuery = "Select Top 1 BillNo from BillDetails order by BillNo desc";
                    object cidNew = MySqlFunctions.FetchSingleData(bidQuery, str);
                    div_BillGeneration.Visible = true;
                    lbl_Bid.Text = Convert.ToString((int)cidNew);
                    lbl_Bname.Text = (string)cname;
                    lbl_Bnumber.Text = ddl_MobileNumber.SelectedValue;
                    lbl_Bprod.Text = ddl_ProductName.SelectedValue;
                    lbl_Bqty.Text = txt_Quantity.Text;
                    lbl_Bup.Text = lbl_UPrice.Text;
                    lbl_Btp.Text = lbl_TPrice.Text;
                    //FetchBill();

                    string getQty = String.Format("Select Qty from ProductMaster where ProdID = '{0}'", (int)pid);

                    object pqty = MySqlFunctions.FetchSingleData(getQty, str);

                    //Calculating Quantity
                    int rqty = (int)pqty - qty;

                    if (rqty >= 0)
                    {
                        string setQty = "Update ProductMaster Set Qty = @Qty where ProdID = @ProdID";
                        cmd = new SqlCommand(setQty, con);
                        cmd.Parameters.AddWithValue("@ProdID", (int)pid);
                        cmd.Parameters.AddWithValue("@Qty", rqty);
                        cmd.ExecuteNonQuery();
                        //Disable();
                    }
                    else
                    {
                        lbl_Msg.Text += "Something Went Wrong During Updating Inventory!!!" + "<br/>";
                    }
                }
                #endregion

                else
                {
                    lbl_Msg.Text += "Something Went Wrong During Bill Generation!!!";
                }

            }

        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
        }
        finally
        {
            if (rdr != null && !rdr.IsClosed)
            {
                rdr.Close();
            }

            if (con != null && con.State == ConnectionState.Open)
            {
                con.Close();
            }
        }

    }

    //Populating the fields with the data according to the Bill Id 
    //protected void ddl_BillId_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    string query = String.Format("Select * from BillDetails where BillNo = '{0}' ", ddl_BillId.SelectedValue);
    //    SqlDataReader rdr = MySqlFunctions.FetchReaderData(query, str);

    //    while (rdr.Read())
    //    {
    //        //txt_ID.Text = rdr[0].ToString();
    //        string mquery = String.Format("Select MobileNumber from CustomerMaster where CustID = '{0}'", rdr[1].ToString());
    //        string pquery = String.Format("Select ProdName from ProductMaster where ProdID = '{0}'", rdr[2].ToString());
    //        string uquery = String.Format("Select Price from ProductMaster where ProdID = '{0}'", rdr[2].ToString());

    //        object mnumber = MySqlFunctions.FetchSingleData(mquery, str);
    //        object pname = MySqlFunctions.FetchSingleData(pquery, str);
    //        object uprice = MySqlFunctions.FetchSingleData(uquery, str);


    //        ddl_MobileNumber.Text = (string)mnumber;
    //        ddl_ProductName.Text = (string)pname;
    //        txt_Quantity.Text = rdr[3].ToString();
    //        lbl_UPrice.Text = Convert.ToString((int)uprice);
    //        lbl_TPrice.Text = rdr[4].ToString();
    //        Disable();
    //    }
    //}

    //Setting the unit price label value according to the product name

    protected void ddl_ProductName_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string query = String.Format("Select Price from ProductMaster where ProdName = '{0}'", ddl_ProductName.SelectedValue);
            object price = MySqlFunctions.FetchSingleData(query, str);
            lbl_UPrice.Text = price == null ? "Null" : Convert.ToString((int)price);
        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
        }

    }

    //Resetting the status message and diabling the BillGeneration Div
    protected void btn_ResetMsg_Click(object sender, EventArgs e)
    {
        try
        {
            lbl_Msg.Text = "";
            div_BillGeneration.Visible = false;
            txt_Quantity.Text = "";
            lbl_UPrice.Text = "";
            lbl_TPrice.Text = "";
            //ddl_BillId_SelectedIndexChanged(this,EventArgs.Empty);
        }
        catch (Exception ex)
        {
            //Response.Write(ex.Message);
            lbl_Msg.Text = ex.Message;
        }
    }

    //On Mobile Number Selection Clearing the fields for new bill generation
    protected void ddl_MobileNumber_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            txt_Quantity.Text = "";
            lbl_UPrice.Text = "";
            lbl_TPrice.Text = "";
            lbl_Msg.Text = "";
            div_BillGeneration.Visible = false;
        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
        }

    }
}