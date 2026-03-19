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

public partial class CustomerReport : System.Web.UI.Page
{
    static string str = ConfigurationManager.ConnectionStrings["BookConStr"].ConnectionString;

    //Created a refrence variable of required classes 
    SqlConnection con = DBConnection.GetConnection(str);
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

    //Method for Fetching Employee ID in Employee Drop Down List
    public void FetchCustId()
    {
        #region method 1
        MySqlFunctions.LoadDDL(ddl_CustId, "Select CustID from CustomerMaster", str);
        ddl_CustId.Items.Add("All");
        #endregion
    }

    protected void ddl_CustID_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddl_CustId.SelectedValue != "All")
            {
                string query = String.Format("Select * from CustomerMaster where CustID= {0}", ddl_CustId.SelectedValue);
                MySqlFunctions.LoadData(Grid_Customer, query, str);
            }
            else
            {
                MySqlFunctions.LoadData(Grid_Customer, "Select * from CustomerMaster ", str);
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