using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class pr16_1 : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Response.Cookies["name"] != null)
        {
            Label1.Text = Request.Cookies["name"].Value.ToString();
            Label2.Text = Request.Cookies["add"].Value.ToString();
            Label3.Text = Request.Cookies["dob"].Value.ToString();
            Label4.Text = Request.Cookies["nat"].Value.ToString();
            Label5.Text = Request.Cookies["country"].Value.ToString();
            Label6.Text = Request.Cookies["skills"].Value.ToString();
        }
    }
}