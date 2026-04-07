using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;

public partial class pr20 : System.Web.UI.Page
{
    SqlConnection con = new SqlConnection(@"Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\shivam\OneDrive\Documents\Visual Studio 2010\WebSites\WebSite1\App_Data\Database.mdf;Integrated Security=True;User Instance=True");

    protected void Page_Load(object sender, EventArgs e)
    {
        con.Open();
    }
    protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        SqlCommand cmd = new SqlCommand("insert into dept values('"+Convert.ToInt32(TextBox1.Text)+"','"+TextBox2.Text+"','"+TextBox3.Text+"','"+Convert.ToInt32(TextBox4.Text)+"')",con);
        cmd.ExecuteNonQuery();
       
        GridView1.DataBind();
        Label1.Text = "user added";
        con.Close();
    }
}