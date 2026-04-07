using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class pr4 : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        String t1, t2;

        t1 = TextBox1.Text;
        t2 = TextBox2.Text;

        if (t1 == " " && t2 == " ")
        {
            Label1.Text = "enter your name first";
        }
        else
        {
            if (CheckBox1.Checked)
            {
                Label1.Font.Bold = true;
            }
            else
            {
                Label1.Font.Bold = false;
            }

            if (CheckBox2.Checked)
            {
                Label1.Font.Italic = true;
            }
            else
            {
                Label1.Font.Italic = false;
            }

            if (CheckBox3.Checked)
            {
                Label1.Font.Underline = true;
            }
            else
            {
                Label1.Font.Underline = false;
            }

            if (RadioButton1.Checked)
            {
                Label1.ForeColor = System.Drawing.Color.Red;
            }
            else if (RadioButton2.Checked)
            {
                Label1.ForeColor = System.Drawing.Color.Green;
            }
            else if (RadioButton3.Checked)
            {
                Label1.ForeColor = System.Drawing.Color.Pink;
            }

        }
        Label1.Text = "name:" + t1 + "<br/> message:" + t2;
    }
}