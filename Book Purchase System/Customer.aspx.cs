using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CommonSqlClass;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class Customer : System.Web.UI.Page
{
    //Getting the Connection String From Web Config
    static string str = ConfigurationManager.ConnectionStrings["BookConStr"].ConnectionString;

    //Created a refrence variable of required classes 
    SqlConnection con;
    SqlCommand cmd;
    SqlDataReader rdr;
    DataTable dt;



    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            try
            {
                FetchCustId();
                Disable();
                //MySqlFunctions.LoadData(Grid_Customers, "select * from CustomerMaster", str);
                ddl_CustId_SelectedIndexChanged(this, EventArgs.Empty);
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

    //Method for Fetching Employee ID in Employee Drop Down List
    public void FetchCustId()
    {
        #region method 1
        //rdr = MySqlFunctions.FetchReaderData("Select CustID from CustomerMaster", str);

        //while (rdr.Read())
        //{
        //    ddl_CustId.Items.Add(rdr[0].ToString());
        //}
        #endregion

        #region method 2
        MySqlFunctions.LoadDDL(ddl_CustId, "Select CustID from CustomerMaster", str);
        #endregion

    }

    ////Method for Disabling the input fields
    public void Disable()
    {
        //txt_ID.Enabled = false;
        txt_Name.Enabled = false;
        txt_Address.Enabled = false;
        txt_MNumber.Enabled = false;
    }

    ////Method for resetting the input fields
    public void Reset()
    {
        //txt_ID.Text = "";
        txt_Name.Text = "";
        txt_Address.Text = "";
        txt_MNumber.Text = "";
    }

    ////Method for Enabling the input fields
    public void Enable()
    {
        //txt_ID.Enabled = false;
        txt_Name.Enabled = true;
        txt_Address.Enabled = true;
        txt_MNumber.Enabled = true;
    }

    //Method for Inseting Data 
    public bool InsertCustomerData()
    {
        if (txt_Name.Text == "" || txt_Address.Text == "" || txt_MNumber.Text == "")
        {
            lbl_Msg.Text = "Please Enter a Valid Data!!!";
            return false;
        }
        else
        {
            string name = txt_Name.Text;
            string address = txt_Address.Text;

            #region Mobile Number Validation Logic 1 
            //long mnumber = Convert.ToInt64(txt_MNumber.Text);
            //if (mnumber < 0 || mnumber > 9999999999) throw new Exception("Please Enter a valid Mobile Number!!!");
            #endregion

            #region Mobile Number Validation Logic 2
            string mnumber = txt_MNumber.Text.Trim();
            if (mnumber.Length != 10 ) throw new Exception("Please Enter a valid Mobile Number!!!");
            #endregion

            //Creating a SqlConnection Object
            con = DBConnection.GetConnection(str);

            //Opening the Connection
            con.Open();

            //Sql Query
            string query = "Insert into CustomerMaster (CustName, Address, MobileNumber) Values (@CName, @CAddress, @CNumber)";
            cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@CName", name);
            cmd.Parameters.AddWithValue("@CAddress", address);
            cmd.Parameters.AddWithValue("@CNumber", mnumber);

            int count = cmd.ExecuteNonQuery();

            if (count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }

    //Method for Updating Data 
    public bool UpdateData()
    {
        if (txt_Name.Text == "" || txt_Address.Text == "" || txt_MNumber.Text == "")
        {
            lbl_Msg.Text = "Please Enter a Valid Data!!!";
            return false;
        }
        else
        {
            //int cid = Convert.ToInt32(txt_ID.Text);
            int cid = Convert.ToInt32(ddl_CustId.SelectedValue);
            string name = txt_Name.Text;
            string address = txt_Address.Text;

            string mnumber = txt_MNumber.Text.Trim();
            if (mnumber.Length != 10) throw new Exception("Please Enter a valid Mobile Number!!!");

            //Creating a SqlConnection Object
            con = DBConnection.GetConnection(str);

            //Opening the Connection
            con.Open();

            //Sql Query
            string query = "Update CustomerMaster Set CustName = @Name, Address = @Address, MobileNumber = @MobileNumber where CustID = @CustID";
            cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@CustID", cid);
            cmd.Parameters.AddWithValue("@Name", name);
            cmd.Parameters.AddWithValue("@Address", address);
            cmd.Parameters.AddWithValue("@MobileNumber", mnumber);

            int count = cmd.ExecuteNonQuery();

            if (count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }

    //Method for Deleting Data
    public bool DeleteData()
    {
        if (ddl_CustId.SelectedValue != "")
        {
            //int cid = Convert.ToInt32(txt_ID.Text);
            int cid = Convert.ToInt32(ddl_CustId.SelectedValue);


            //Creating a SqlConnection Object
            con = DBConnection.GetConnection(str);

            //Opening the Connection
            con.Open();

            //Sql Query
            string query = "Delete from CustomerMaster where CustID = @CustID";
            cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@CustID", cid);

            int count = cmd.ExecuteNonQuery();

            if (count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        else
        {
            lbl_Msg.Text = "Id Can't be Blank!!!!";
            return false;
        }

    }

    //Enabling input fields for entering the new data
    protected void btn_Add_Click(object sender, EventArgs e)
    {
        try
        {
            Reset();
            Enable();
            btn_Save.Enabled = true;
            ddl_CustId.Enabled = false;
            btn_Add.Enabled = false;
            btn_Update.Enabled = false;
            lbl_Msg.Text = "";

        }
        catch (Exception ex)
        {
            //Response.Write(ex.Message);
            lbl_Msg.Text = ex.Message;
        }
    }

    //Inserting a new data 
    protected void btn_Save_Click(object sender, EventArgs e)
    {
        try
        {
            if (InsertCustomerData())
            {
                lbl_Msg.Text = "Record Inserted!!!";
                ddl_CustId.Items.Clear();
                FetchCustId();
                //MySqlFunctions.LoadData(Grid_Customers, "select * from CustomerMaster", str);
                Reset();
                Disable();
                btn_Save.Enabled = false;
                ddl_CustId.Enabled = true;
                ddl_CustId_SelectedIndexChanged(this, EventArgs.Empty);
                btn_Add.Enabled = true;
                btn_Save.Enabled = false;
            }
            else
            {
                lbl_Msg.Text += "<br/>" + " " + "Something Went Wrong During Record Insertion!!!" + "<br/>";
            }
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

    //Enabling input fields for updating the existing data
    protected void btn_Edit_Click(object sender, EventArgs e)
    {
        try
        {
            ddl_CustId.Enabled = true;
            ddl_CustId_SelectedIndexChanged(this, EventArgs.Empty);
            Enable();
            btn_Update.Enabled = true;
            btn_Add.Enabled = true;
            lbl_Msg.Text = "";
        }
        catch (Exception ex)
        {
            //Response.Write(ex.Message);
            lbl_Msg.Text = ex.Message;

        }
    }

    //Updating a existing data 
    protected void btn_Update_Click(object sender, EventArgs e)
    {
        try
        {
            if (UpdateData())
            {
                lbl_Msg.Text = "Record Updated!!!";
                ddl_CustId.Items.Clear();
                //MySqlFunctions.LoadData(Grid_Customers, "select * from CustomerMaster", str);
                Disable();
                FetchCustId();
                btn_Update.Enabled = false;
                ddl_CustId_SelectedIndexChanged(this, EventArgs.Empty);

            }
            else
            {
                lbl_Msg.Text += "<br/>" + " " + "Something Went Wrong During Record Updation!!!" + "<br/>";
            }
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

    //Deleting a existing data from the table
    protected void btn_Delete_Click(object sender, EventArgs e)
    {
        try
        {
            if (DeleteData())
            {
                lbl_Msg.Text = "Record Deleted!!!";
                ddl_CustId.Items.Clear();
                FetchCustId();
                //MySqlFunctions.LoadData(Grid_Customers, "select * from CustomerMaster", str);
                Reset();
                Disable();
                ddl_CustId_SelectedIndexChanged(this, EventArgs.Empty);
            }
            else
            {
                lbl_Msg.Text += "<br/>" + " " + "Something Went Wrong During Record Deletion!!!" + "<br/>";
            }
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

    //Reseting a opearation related data
    protected void btn_ResetMsg_Click(object sender, EventArgs e)
    {
        try
        {
            lbl_Msg.Text = "";
            FetchCustId();
            ddl_CustId_SelectedIndexChanged(this,EventArgs.Empty);
            btn_Add.Enabled = true;
        }
        catch (Exception ex)
        {
            //Response.Write(ex.Message);
            lbl_Msg.Text = ex.Message;
        }
    }

    //Populating the input fields according to the drop down list selected value
    protected void ddl_CustId_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            Disable();
            btn_Save.Enabled = false;
            btn_Update.Enabled = false;
            btn_Edit.Enabled = true;
            btn_Delete.Enabled = true;
            string query = String.Format("Select * from CustomerMaster where CustID = '{0}'", ddl_CustId.SelectedValue);

            rdr = MySqlFunctions.FetchReaderData(query, str);

            //Reading the Data from Reader is important
            while (rdr.Read())
            {
                //txt_ID.Text = rdr[0].ToString();
                txt_Name.Text = rdr[1].ToString();
                txt_Address.Text = rdr[2].ToString();

                if (rdr[3].ToString() == "")
                {
                    txt_MNumber.Text = "NULL";
                }
                else
                {
                    txt_MNumber.Text = rdr[3].ToString();
                }
            }

        }
        catch (Exception ex)
        {
            //Response.Write(ex.Message);
            lbl_Msg.Text = ex.Message;
        }
    }
}