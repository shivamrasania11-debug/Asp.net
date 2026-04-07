using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
public partial class _Default : System.Web.UI.Page
{
    SqlConnection con=new SqlConnection(@"Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\shivam\OneDrive\Documents\Visual Studio 2010\WebSites\WebSite1\App_Data\Database.mdf;Integrated Security=True;User Instance=True");
    protected void Page_Load(object sender, EventArgs e)
    {
        con.Open();
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        SqlCommand cmd = new SqlCommand("insert into dept values(@id,@dname,@ename,@sal)", con);
        cmd.Parameters.AddWithValue("@id", TextBox1.Text);
        cmd.Parameters.AddWithValue("@dname", TextBox2.Text);
        cmd.Parameters.AddWithValue("@ename", TextBox3.Text);
        cmd.Parameters.AddWithValue("@sal", TextBox4.Text);
        cmd.ExecuteNonQuery();
        GridView1.DataBind();
        con.Close();

    }
}