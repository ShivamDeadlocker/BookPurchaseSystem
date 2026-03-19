using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using OrderProcessingSystem;

public partial class Home : System.Web.UI.Page
{
    OrderService ord1, ord2;

    protected void Page_Load(object sender, EventArgs e)
    {

    }

    public void Feature1()
    {
        
        IPayment payment1 = new CreditCard();
        INotification notification1 = new EmailNotification();
        ILogger logger1 = new FileLogger();

        ord1 = new OrderService(payment1, notification1, logger1);
    }

    public void Feature2()
    {
        IPayment payment2 = new UpiPayment();
        INotification notification2 = new SmsNotification();
        ILogger logger2 = new CloudLogger();

        ord2 = new OrderService(payment2, notification2, logger2);
    }

    protected void btn_Credit_Card_Click(object sender, EventArgs e)
    {
        try
        {
            Feature1();
            lbl_Payment.Text = ord1.Payment("Credit Card Payment Mode");

        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
        }

    }

    protected void btn_UPI_Click(object sender, EventArgs e)
    {
        try
        {
            Feature2();
            lbl_Payment.Text = ord2.Payment("UPI Payment Mode");

        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
        }
    }

    protected void btn_Email_Click(object sender, EventArgs e)
    {
        try
        {
            Feature1();
            lbl_Notification.Text = ord1.Notification("Email Notification Mode");

        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
        }
    }

    protected void btn_SMS_Click(object sender, EventArgs e)
    {
        try
        {
            Feature2();
            lbl_Notification.Text = ord2.Notification("SMS Notification Mode");

        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
        }
    }

    protected void btn_FileLogs_Click(object sender, EventArgs e)
    {
        try
        {
            Feature1();
            lbl_Logging.Text = ord1.Logs("File Loggs Mode");

        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
        }
    }

    protected void btn_CloudLoggs_Click(object sender, EventArgs e)
    {
        try
        {
            Feature2();
            lbl_Logging.Text = ord2.Logs("Cloud Loggs Mode");

        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
        }
    }
}



