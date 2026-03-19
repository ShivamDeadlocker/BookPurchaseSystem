using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public delegate int SingleCast(int a, int b);
public delegate void MultiCast(int a, int b);


public partial class DelegatesAndEvents : System.Web.UI.Page
{

    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void btn_MultiCast_Click(object sender, EventArgs e)
    {
        Calculation sc = new Calculation();
        MultiCast cm = sc.Sub;
        cm += sc.Mul;
        cm += sc.Div;
        cm.Invoke(4, 5);
        Response.Write("Multicast Delegate completed " + "<br/>");
    }

    protected void btn_SingleCast_Click(object sender, EventArgs e)
    {
        Calculation sc = new Calculation();
        SingleCast s = sc.Sum;
        int result = s.Invoke(4, 6);
        Response.Write("" + result + "<br/>");
    }
}

public class Calculation
{
    public int Sum(int a, int b)
    {
        return a + b;
    }

    public void Sub(int a, int b)
    {
         int result = a + b; 
        HttpContext.Current.Response.Write(" " + result + "<br/>");

    }

    public void Mul(int a, int b)
    {
        int result = a * b;
        HttpContext.Current.Response.Write(" " + result + "<br/>");

    }

    public void Div(int a, int b)
    {
        int result = a / b;
        HttpContext.Current.Response.Write(" " + result + "<br/>");

    }

}