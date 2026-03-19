using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class InterfaceDI : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void btn_Pay_Click(object sender, EventArgs e)
    {
        try
        {
            IPaymentMode upi = new Upi();
            IPaymentMode cre = new Credit();

            PaymentService papi = new PaymentService(upi, "Sahil", 1000);

            PaymentService pucre = new PaymentService(cre, "Sahil", 1000);

            papi.Pay();
            //pucre.Pay();

            pucre.Pay2(cre);








        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
        }

    }

    //Interface
    public interface IPaymentMode
    {
        void Pay(double amount);
    }

    //Class implementing the IPaymentMode
    public class Upi : IPaymentMode
    {
        public void Pay(double amount)
        {
            HttpContext.Current.Response.Write("Payment through UPI: " + amount + "<br/>");
        }
    }

    //Class implementing the IPaymentMode
    public class Credit : IPaymentMode
    {
        public void Pay(double amount)
        {
            HttpContext.Current.Response.Write("Payment through Credit: " + amount + "<br/>");
        }
    }

    public class PaymentService
    {
        public string Name { get; set; }
        public double Amount { get; set; }


        IPaymentMode Ipayment;

       public PaymentService(IPaymentMode ipayment, string name, double amount)
        {
            this.Name = name;
            this.Amount = amount;
            this.Ipayment = ipayment;
        }

        public void Pay()
        {
            Ipayment.Pay(Amount);
        }

        public void Pay2(IPaymentMode Ipayment2)
        {
            Ipayment2.Pay(Amount);
        }

    }

}