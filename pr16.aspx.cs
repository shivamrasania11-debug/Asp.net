using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class pr16 : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        Response.Cookies["name"].Value = TextBox1.Text;
        Response.Cookies["name"].Expires = DateTime.Now.AddDays(10);
        Response.Cookies["add"].Value = TextBox2.Text;
        Response.Cookies["dob"].Value = TextBox3.Text;
        Response.Cookies["nat"].Value = TextBox4.Text;
        Response.Cookies["country"].Value = DropDownList1.SelectedValue;
        Response.Cookies["skills"].Value = TextBox6.Text;
        Response.Redirect("pr16_1.aspx");
    }
}