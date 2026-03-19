using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public delegate void DicountCheck(int fees);

public partial class DelegatsEventsStudentDiscount : System.Web.UI.Page
{

    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void btn_Check_Click(object sender, EventArgs e)
    {
        #region
        //StudentPublisher sp = new StudentPublisher(10000);
        //DiscountServiceSubscriber dsp = new DiscountServiceSubscriber("Shivam", 1000000);
        //sp.DiscountService += dsp.Discount;
        //sp.CheckEligible(dsp.Amount);
        #endregion

        StudentPublisher sp = new StudentPublisher(10000);
        DiscountService ds = new DiscountService();
        sp.DiscountService += ds.ApplyDiscount;
        sp.OnFeesPaid("Shivam", 100);

    }
}

#region

#endregion

public class DicountEventArgs : EventArgs
{
    public string StudentName { get; set; }
    public int FeesPaid { get; set; }
}

public class StudentPublisher
{
    public int TotalFees { get; set; }

    public event EventHandler<DicountEventArgs> DiscountService;

    public StudentPublisher (int totalFees)
    {
        this.TotalFees = totalFees;
    } 

    public void OnFeesPaid(string name , int fees)
    {
        #region
        //if(Amount == TotalFees)
        //{

        //}else if(TotalFees > (Amount + fees))
        //{

        //}
        //else
        //{
        //    DicountEventArgs evg = new DicountEventArgs();
        //    evg.StudentName = this.Name;
        //    evg.FeesPaid = fees;
        //}
        #endregion

        if (fees >= TotalFees && DiscountService!= null)
        {
            DicountEventArgs evg = new DicountEventArgs();
            evg.StudentName = name;
            evg.FeesPaid = fees;

            HttpContext.Current.Response.Write("Discount is Applied for next year!!!!" + "<br/>");
            DiscountService(this, evg);
        }
        else
        {
            HttpContext.Current.Response.Write("Discount is Not Applied for next year!!!!" + "<br/>");
            HttpContext.Current.Response.Write("Name: " + name + " " + "Amount Paid: " + fees + "<br/>");
        }
    }
}

public class DiscountService
{
    public void ApplyDiscount(object sender, DicountEventArgs dea )
    {
        HttpContext.Current.Response.Write("Name: " + dea.StudentName + " " + "Fees: " + dea.FeesPaid + "<br/>");
    }
}


