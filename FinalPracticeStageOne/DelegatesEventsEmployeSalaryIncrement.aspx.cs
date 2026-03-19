using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class DelegatesEventsEmployeSalaryIncrement : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void btn_Increment_Click(object sender, EventArgs e)
    {
        try
        {
            Publisher p = new Publisher();
            Subscriber s = new Subscriber();
            p.OnSalaryIncrement += s.Sendemail;
            p.OnSalaryIncrement += s.Updatepayroll;
            p.OnSalaryIncrement += s.GenerateNotification;

            p.OnSalaryIncrease("Shivam", 10000, 2000);
            int TotalSalary =  p.TotalSalary;

        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
        }

    }
}

public class Publisher
{
    public int TotalSalary { get; set; }

    public event EventHandler<SalaryArgs> OnSalaryIncrement;

    public void OnSalaryIncrease(string name, int salary, int incr)
    {
        if (OnSalaryIncrement != null)
        {
            SalaryArgs arg = new SalaryArgs() { Name = name, Salary = salary, IncrementSalary = incr };
            TotalSalary = salary + incr;
            HttpContext.Current.Response.Write("Salary Incremented!!! And Total Salary Becomes: " + TotalSalary + "<br/>");
            OnSalaryIncrement(this, arg);
        }
    }
}

public class SalaryArgs : EventArgs
{
    public string Name { get; set; }
    public int Salary { get; set; }
    public int IncrementSalary { get; set; }
}

public class Subscriber
{
//    Send email
//Update payroll
//Generate notification
    public void Sendemail(object send, SalaryArgs slrg)
    {
        HttpContext.Current.Response.Write( "Email Notification " + slrg.Name +" " + slrg.Salary + slrg.IncrementSalary + "<br/>");
    }

    public void Updatepayroll(object send, SalaryArgs slrg)
    {
        HttpContext.Current.Response.Write("Update Payroll Notification!!!"+ "<br/>");
    }

    public void GenerateNotification(object send, SalaryArgs slrg)
    {
        HttpContext.Current.Response.Write("Notification Generated!!!" + "<br/>");
    }
}