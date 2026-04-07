using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;

public partial class pr23 : System.Web.UI.Page
{
    SqlConnection con = new SqlConnection(@"Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\shivam\OneDrive\Documents\Visual Studio 2010\WebSites\WebSite1\App_Data\Database.mdf;Integrated Security=True;User Instance=True");

    protected void Page_Load(object sender, EventArgs e)
    {
        con.Open();
    }
    void hh()
    {
        SqlCommand cmd = new SqlCommand("select * from emp23",con);
        SqlDataAdapter dap = new SqlDataAdapter();
        dap.SelectCommand = cmd;
        DataSet ds = new DataSet();
        dap.Fill(ds);
        GridView1.DataSource = ds;
        GridView1.DataBind();
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        hh();
    }
    protected void Button2_Click(object sender, EventArgs e)
    {
        SqlCommand cmd = new SqlCommand("insert into emp23 values(@id,@name,@city,@age,@gen,@doj,@phone)", con);
        cmd.Parameters.AddWithValue("@id", Convert.ToInt32(TextBox1.Text));
        cmd.Parameters.AddWithValue("@name", TextBox2.Text);
        cmd.Parameters.AddWithValue("@city", TextBox3.Text);
        cmd.Parameters.AddWithValue("@age", TextBox4.Text);
        if (RadioButton1.Checked == true)
        {
            cmd.Parameters.AddWithValue("@gen",RadioButton1.Text);
        }
        if (RadioButton2.Checked == true)
        {
            cmd.Parameters.AddWithValue("@gen", RadioButton2.Text);
        }
        cmd.Parameters.AddWithValue("@doj", TextBox6.Text);
        cmd.Parameters.AddWithValue("@phone", TextBox7.Text);
        cmd.ExecuteNonQuery();
        hh();
    }
    protected void Button3_Click(object sender, EventArgs e)
    {
        SqlCommand cmd = new SqlCommand("update emp23 set name=@name,city=@city,age=@age,doj=@doj,gen=@gen,phone=@phone where id=@id", con);
        cmd.Parameters.AddWithValue("@id", Convert.ToInt32(TextBox1.Text));
        cmd.Parameters.AddWithValue("@name", TextBox2.Text);
        cmd.Parameters.AddWithValue("@city", TextBox3.Text);
        cmd.Parameters.AddWithValue("@age", TextBox4.Text);
        if (RadioButton1.Checked == true)
        {
            cmd.Parameters.AddWithValue("@gen", RadioButton1.Text);
        }
        if (RadioButton2.Checked == true)
        {
            cmd.Parameters.AddWithValue("@gen", RadioButton2.Text);
        }
        cmd.Parameters.AddWithValue("@doj", TextBox6.Text);
        cmd.Parameters.AddWithValue("@phone", TextBox7.Text);
       
        cmd.ExecuteNonQuery();
        hh();
    }
    protected void Button4_Click(object sender, EventArgs e)
    {
        SqlCommand cmd = new SqlCommand("delete emp23 where id=@id", con);
        cmd.Parameters.AddWithValue("@id", Convert.ToInt32(TextBox1.Text));
        cmd.ExecuteNonQuery();
        hh();
    }
    protected void Button5_Click(object sender, EventArgs e)
    {
        SqlCommand cmd = new SqlCommand("select * from emp23 where id=@id", con);
        cmd.Parameters.AddWithValue("@id", Convert.ToInt32(TextBox1.Text));
        SqlDataAdapter dap = new SqlDataAdapter();
        dap.SelectCommand = cmd;
        DataSet ds = new DataSet();
        dap.Fill(ds);
        GridView1.DataSource = ds;
        GridView1.DataBind();
    }
}