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

public partial class BillReport : System.Web.UI.Page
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
                FetchBill();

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


    //Fetching Bill Id data in the ddl
    public void FetchBill()
    {
        #region method 1
        MySqlFunctions.LoadDDL(ddl_BillId, "Select BillNo from BillDetails", str);
        ddl_BillId.Items.Add("All");
        #endregion
    }

    protected void ddl_BillId_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddl_BillId.SelectedValue != "All")
            {
                string query = String.Format("Select * from BillDetails where BillNo = {0}", ddl_BillId.SelectedValue);
                MySqlFunctions.LoadData(Grid_Bill, query, str);
            }
            else
            {
                MySqlFunctions.LoadData(Grid_Bill, "Select * from BillDetails ", str);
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