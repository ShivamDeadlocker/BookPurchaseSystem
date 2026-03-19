using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class NormalInheritance : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void btn_Normal_Click(object sender, EventArgs e)
    {
        try
        {
            //SalaryBasedEmp semp = new SalaryBasedEmp(1000,100,"Shivam",892412345);

            //Runtime polymorphism Parent class reference child class object
            Employee emp = new SalaryBasedEmp(1000, 100, "Shivam", 892412345);

            Employee emp2 = new Employee(100, "Shivam", 892412345);


            //Object as function argument
            emp.DisplayName(emp);

            //Method Overloading
            emp.DisplayNameParameter("Vikhroli");

            //Method is overriding in the child class then child class method is runnig 
            emp.Display();

            //Parent class method
            emp2.Display();

        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
        }

    }
}

//Single level inheritance 
//Use of override, base, virtual
//Object as function argument

public  class Employee
{
    public int Id { get; set; }
    public string Name { get; set; }
    public readonly int Number;
    public string Address { get; set; }

    public Employee(int id, string name, int number)
    {
        this.Id = id;
        this.Name = name;
        this.Number = 892412345;
    }

    public virtual void Display()
    {
        HttpContext.Current.Response.Write(Id + " " + Name + " " + Number + "<br/>");
    }

    public void DisplayName(Employee emp)
    {
        HttpContext.Current.Response.Write( emp.Number + "<br/>");
    }

    public void DisplayNameParameter( string address)
    {
        this.Address = address;
        HttpContext.Current.Response.Write(this.Name + " " + this.Address+ "<br/>");
    }
}


public class SalaryBasedEmp : Employee
{
    public double Salary { get; set; }

    public SalaryBasedEmp(double salary, int id, string name, int num) : base(id, name, num)
    {
        this.Salary = salary;
        Display();
        HttpContext.Current.Response.Write("<br/>" + Salary + "<br/>");
    }

    public sealed override void Display()
    {
        HttpContext.Current.Response.Write("<br/>" + Salary + "<br/>");
    }
}