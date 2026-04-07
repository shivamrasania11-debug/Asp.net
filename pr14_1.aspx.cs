using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class pr14_1 : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["list"] != null)
        {
            Label1.Text = Request.QueryString["list"].ToString();
        }
        if (Request.QueryString["checkbox1"] != null)
        {
            Label2.Text = Request.QueryString["checkbox1"];
        }
    }
}