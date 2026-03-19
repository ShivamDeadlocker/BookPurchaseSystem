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

public partial class BookReport : System.Web.UI.Page
{
    static string str = ConfigurationManager.ConnectionStrings["BookConStr"].ConnectionString;

    //Created a refrence variable of required classes 
    SqlConnection con = DBConnection.GetConnection(str);
    SqlCommand cmd;
    SqlDataReader rdr;
    DataTable dt;

    //Getting the Connection String From Web Config
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            try
            {
                FetchBookId();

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
    }

    //Method for Fetching Book ID in Book Drop Down List
    public void FetchBookId()
    {
        #region method 1
        MySqlFunctions.LoadDDL(ddl_BookId, "Select ProdID from ProductMaster", str);
        ddl_BookId.Items.Add("All");
        #endregion
    }

    protected void ddl_BookId_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddl_BookId.SelectedValue != "All")
            {
                string query = String.Format("Select * from ProductMaster where ProdID = {0}", ddl_BookId.SelectedValue);
                MySqlFunctions.LoadData(Grid_Books, query, str);
            }
            else
            {
                MySqlFunctions.LoadData(Grid_Books, "Select * from ProductMaster ", str);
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
}