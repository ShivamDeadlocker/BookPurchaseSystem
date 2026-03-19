using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AbstarctClassAndMethod : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void btn_Abstract_Click(object sender, EventArgs e)
    {
        try
        {
            //Runtime Polymorphism using abstract class
            Employee sal = new SalaryEmp() {Name = "Shivam", BaseSalary = 10000};
            sal.CalculateSalary();

            Employee con = new ContarctEmp() { Name = "Ved", BaseSalary = 10000 };
            con.CalculateSalary();

            SalaryEmp salemp = new SalaryEmp() { Name = "Raj", BaseSalary = 10000 };
            salemp.CalculateSalary();
        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
        }
    }
}

//Abstract class with abstract method
public abstract class Employee
{
    public abstract void CalculateSalary();
}

//SalaryEmp class extends the abstract Employee Class
public class SalaryEmp : Employee
{
    public string Name { get; set; }
    public int BaseSalary { get; set; }
    public const int Bonus = 5;

    //implementing the abstract method
    public override void CalculateSalary()
    {
        var result = BaseSalary * Bonus;
        HttpContext.Current.Response.Write("Name:" + Name + " " + "Salary: " + result + "<br/>");
    }
}

//ContarctEmp class extends the abstract Employee Class
public class ContarctEmp : Employee
{
    public string Name { get; set; }
    public int BaseSalary { get; set; }
    public const int Bonus = 10;

    //Implementing the abstract method
    public override void CalculateSalary()
    {
        var result = BaseSalary * Bonus;
        HttpContext.Current.Response.Write("Name:" + Name + " " + "Salary: " + result + "<br/>");
    }
}
