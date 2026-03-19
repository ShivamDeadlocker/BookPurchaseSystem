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

public partial class Inventory : System.Web.UI.Page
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
                FetchBookId();
                Disable();
                //LoadData(Grid_Books);
                ddl_BookId_SelectedIndexChanged(this, EventArgs.Empty);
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

    //Method for Inseting Data 
    public bool InsertBookData()
    {
        if (txt_Name.Text == "" || txt_Price.Text == "" || txt_Quantity.Text == "")
        {
            lbl_Msg.Text = "Please Enter a Valid Data!!!";
            return false;
        }
        else
        {
            string name = txt_Name.Text;
            int price = Convert.ToInt32(txt_Price.Text);
            int qty = Convert.ToInt32(txt_Quantity.Text);

            if (price <= 0 || qty < 0) throw new Exception("Please Enter Valid Price Or Quantity!!!!!!");

            //Creating a SqlConnection Object
            con = DBConnection.GetConnection(str);

            //Opening the Connection
            con.Open();

            //Sql Query
            string query = "Insert into ProductMaster (ProdName, Price, Qty) Values(@Name, @Price, @Qty)";
            cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Name", name);
            cmd.Parameters.AddWithValue("@Price", price);
            cmd.Parameters.AddWithValue("@Qty", qty);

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
        if (txt_Name.Text == "" || txt_Price.Text == "" || txt_Quantity.Text == "")
        {
            lbl_Msg.Text = "Please Enter a Valid Data!!!";
            return false;
        }
        else
        {
            //int pid = Convert.ToInt32(txt_ID.Text);
            int pid = Convert.ToInt32(ddl_BookId.SelectedValue);
            string name = txt_Name.Text;
            int price = Convert.ToInt32(txt_Price.Text);
            int qty = Convert.ToInt32(txt_Quantity.Text);

            if (price <= 0 || qty < 0) throw new Exception("Please Enter Valid Price Or Quantity!!!");

            //Creating a SqlConnection Object
            con = DBConnection.GetConnection(str);

            //Opening the Connection
            con.Open();

            //Sql Query
            string query = "Update ProductMaster Set ProdName = @Name, Price = @Price, Qty = @Qty where ProdID = @ProdID";
            cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@ProdID", pid);
            cmd.Parameters.AddWithValue("@Name", name);
            cmd.Parameters.AddWithValue("@Price", price);
            cmd.Parameters.AddWithValue("@Qty", qty);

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
        if (ddl_BookId.SelectedValue != "")
        {
            //int pid = Convert.ToInt32(txt_ID.Text);

            int pid = Convert.ToInt32(ddl_BookId.SelectedValue);

            //Creating a SqlConnection Object
            con = DBConnection.GetConnection(str);

            //Opening the Connection
            con.Open();

            //Sql Query
            string query = "Delete from ProductMaster where ProdID = @ProdID";
            cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@ProdID", pid);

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

    //Method for Fetching Single Cell value
    public object FetchSingleData(string uquery)
    {
        //Creating a SqlConnection Object
        con = DBConnection.GetConnection(str);

        //Sql Query
        string query = uquery;
        cmd = new SqlCommand(query, con);

        //Opening the Connection
        con.Open();

        //Reading the query output only single value is return in the form of object
        object obj = cmd.ExecuteScalar();

        return obj;
    }

    //Load Data in the Grid 
    //public void LoadData(GridView gd)
    //{
    //    rdr = FetchReaderData("Select * from ProductMaster");
    //    dt = new DataTable();
    //    dt.Load(rdr);
    //    gd.DataSource = dt;
    //    gd.DataBind();
    //}

    //Method for Fetching Data From user Query

    public SqlDataReader FetchReaderData(string uquery)
    {
        //Creating a SqlConnection Object
        con = DBConnection.GetConnection(str);

        //Sql Query
        string query = uquery;
        cmd = new SqlCommand(query, con);

        //Opening the Connection
        con.Open();

        //Reading the query output
        rdr = cmd.ExecuteReader();

        return rdr;
    }

    //Method for Fetching Book ID in Book Drop Down List
    public void FetchBookId()
    {
        #region method 1
        //rdr = FetchReaderData("Select ProdID from ProductMaster");

        //while (rdr.Read())
        //{
        //    ddl_BookId.Items.Add(rdr[0].ToString());
        //}
        #endregion

        #region method 2
        MySqlFunctions.LoadDDL(ddl_BookId, "Select ProdID from ProductMaster", str);
        #endregion
    }

    ////Method for Disabling the input fields
    public void Disable()
    {
        //txt_ID.Enabled = false;
        txt_Name.Enabled = false;
        txt_Price.Enabled = false;
        txt_Quantity.Enabled = false;
    }

    ////Method for resetting the input fields
    public void Reset()
    {
        //txt_ID.Text = "";
        txt_Name.Text = "";
        txt_Price.Text = "";
        txt_Quantity.Text = "";
    }

    //Method for Enabling the input fields
    public void Enable()
    {
        //txt_ID.Enabled = false;
        txt_Name.Enabled = true;
        txt_Price.Enabled = true;
        txt_Quantity.Enabled = true;
    }

    //Enabling input fields for entering the new data
    protected void btn_Add_Click(object sender, EventArgs e)
    {
        try
        {
            Reset();
            Enable();
            ddl_BookId.Enabled = false;
            btn_Save.Enabled = true;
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
            if (InsertBookData())
            {
                lbl_Msg.Text = "Record Inserted!!!";
                ddl_BookId.Items.Clear();
                FetchBookId();
                //LoadData(Grid_Books);
                Reset();
                Disable();
                ddl_BookId.Enabled = true;
                ddl_BookId_SelectedIndexChanged(this, EventArgs.Empty);
                btn_Save.Enabled = false;
                btn_Add.Enabled = true;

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
            ddl_BookId.Enabled = true;
            ddl_BookId_SelectedIndexChanged(this, EventArgs.Empty);
            Enable();
            btn_Update.Enabled = true;
            lbl_Msg.Text = "";
            btn_Add.Enabled = true;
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
                ddl_BookId.Items.Clear();
                FetchBookId();
                //LoadData(Grid_Books);
                Disable();
                btn_Update.Enabled = false;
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
                ddl_BookId.Items.Clear();
                FetchBookId();
                //LoadData(Grid_Books);
                Reset();
                Disable();
                ddl_BookId_SelectedIndexChanged(this, EventArgs.Empty);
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
            FetchBookId();
            ddl_BookId_SelectedIndexChanged(this,EventArgs.Empty);
            btn_Add.Enabled = true;
        }
        catch (Exception ex)
        {
            //Response.Write(ex.Message);
            lbl_Msg.Text = ex.Message;
        }
    }

    //Populating the input fields according to the drop down list selected value
    protected void ddl_BookId_SelectedIndexChanged(object sender, EventArgs e)
    {

            try
            {
                Disable();
                btn_Save.Enabled = false;
                btn_Update.Enabled = false;
                btn_Edit.Enabled = true;
                btn_Delete.Enabled = true;
                string query = String.Format("Select * from ProductMaster where ProdID = {0}", ddl_BookId.SelectedItem.ToString());

                rdr = FetchReaderData(query);

                //Reading the Data from Reader is important
                while (rdr.Read())
                {
                    //txt_ID.Text = rdr[0].ToString();
                    txt_Name.Text = rdr[1].ToString();
                    txt_Quantity.Text = rdr[3].ToString();

                    if (rdr[2].ToString() == "")
                    {
                        txt_Price.Text = "NULL";
                    }
                    else
                    {
                        txt_Price.Text = rdr[2].ToString();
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