using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

/// <summary>
/// Summary description for DBConnection
/// </summary>
public static class DBConnection
{
    public static SqlConnection GetConnection(string ConnectionString)
    {
        SqlConnection con = new SqlConnection(ConnectionString);
        return con;
    }

}