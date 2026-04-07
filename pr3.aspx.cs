using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class pr3 : System.Web.UI.Page
{
    int n, rev, r, temp;
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        n = Convert.ToInt32(TextBox1.Text);
        temp = n;
        while (n > 0)
        {
            r = n % 10;
            rev = (rev * 10) + r;
            n = n / 10;

        }
        if (temp == rev)
        {
            Label1.Text = TextBox1.Text + "is palindrome";
        }
        else{
             Label1.Text = TextBox1.Text + "is not palindrome";
        }
        }
    }
