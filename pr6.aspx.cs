using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class pr6 : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void ListBox1_SelectedIndexChanged(object sender, EventArgs e)
    {
        int url = ListBox1.SelectedIndex;

        if (url == 0)
        {
            Image1.ImageUrl = "~/img/project1.png";
        }
        else if (url == 1)
        {
            Image1.ImageUrl = "~/img/project2.png";
        }
        else if (url == 2)
        {
            Image1.ImageUrl = "~/img/project3.png";
        }
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        Label1.Text = "you have choose" + ListBox1.SelectedItem + "and cost is rs." + ListBox1.SelectedValue;
    }
    protected void Button2_Click(object sender, EventArgs e)
    {
        int ans = Convert.ToInt32(ListBox1.SelectedValue) * Convert.ToInt32(TextBox1.Text);
        Label2.Text = "you have to pay " + ans.ToString();
    }
}