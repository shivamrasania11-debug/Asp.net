using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class pr8 : System.Web.UI.Page
{
    
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void Button1_Click(object sender, EventArgs e)
    {

        int n,fact=1;
        n = Convert.ToInt32(TextBox1.Text);
        if (RadioButtonList1.SelectedIndex == 0)
        {
            if (n % 2 == 0)
            {
                TextBox2.Text = "Number is Even";
            }
            else
            {
                TextBox2.Text = "Number is odd";
            }
        }

        else if (RadioButtonList1.SelectedIndex == 1)
        {
            if (n > 0)
            {
                TextBox2.Text = "number is positive";
            }
            else if (n < 0)
            {
                TextBox2.Text = "number is negative";
            }
            else
            {
                TextBox2.Text = "number is zero";
            }
        }
        else if (RadioButtonList1.SelectedIndex == 2)
        {
            TextBox2.Text = "square of"+ n+" is" + n * n;
        }
        else
            if (RadioButtonList1.SelectedIndex == 3)
            {
                for (int i = 1; i <= n;i++ )
                {
                    fact = fact * i;

                }
                TextBox2.Text = "factorial is" + fact;
            }
    }
}