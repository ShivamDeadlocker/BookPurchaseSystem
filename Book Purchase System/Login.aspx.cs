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

public partial class Login : System.Web.UI.Page
{    
    //Created a refrence variable of required classes 
    SqlConnection con;
    SqlCommand cmd;
    SqlDataReader rdr;

    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void btn_Login_Click(object sender, EventArgs e)
    {
        try
        {
            //Getting the Connection String from the Web Config
            string conStr = ConfigurationManager.ConnectionStrings["BookConStr"].ConnectionString;

            //Getting the user inputs
            string uname = txt_Uname.Text;
            string upwd = txt_Pwd.Text;

            //Checking if the fields are empty
            if (uname == "" || upwd == "") throw new Exception("Please enter your credentials!!!");

            con = new SqlConnection(conStr);
            con.Open();

            #region without helper functions approach
            //string query = String.Format("Select UserName from Admin where UserName = '{0}'", uname);
            //cmd = new SqlCommand(query, con);
            //object user = cmd.ExecuteScalar();
            #endregion

            #region with helper functions approach
            string query1 = String.Format("Select UserName from Admin where UserName = '{0}'", uname);
            object user = MySqlFunctions.FetchSingleData(query1, conStr);
            #endregion

            if (user != null)
            {
                #region without helper functions approach
                //string query2 = String.Format("Select * from Admin where UserName = '{0}'", (string)user);
                //cmd = new SqlCommand(query2, con);
                //rdr = cmd.ExecuteReader();
                #endregion

                #region with helper functions approach
                string query2 = String.Format("Select * from Admin where UserName = '{0}'", (string)user);
                rdr = MySqlFunctions.FetchReaderData(query2, conStr);
                #endregion

                while (rdr.Read())
                {
                    string aUser = rdr[1].ToString();
                    string aPwd = rdr[2].ToString();

                    if (txt_Uname.Text == aUser && txt_Pwd.Text == aPwd)
                    {
                        txt_Uname.Text = "";
                        txt_Pwd.Text = "";
                        Response.Redirect("Home.aspx");
                    }
                    else
                    {
                        lbl_Msg.Text = "Please check your credentials!!! And try again";
                    }
                }
            }
            else
            {
                lbl_Msg.Text = "User is Not found!!!!";
            }   

        }
        catch (Exception ex)
        {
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