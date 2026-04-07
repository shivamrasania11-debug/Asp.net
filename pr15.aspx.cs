using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class pr15 : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        Session["name"] = TextBox1.Text;
        Session["add"] = TextBox2.Text;
        Session["con"] = TextBox3.Text;
        Session["email"] = TextBox4.Text;
        Response.Redirect("pr15_1.aspx");
    }
}