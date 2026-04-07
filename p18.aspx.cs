using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;

public partial class p18 : System.Web.UI.Page
{
    SqlConnection con = new SqlConnection(@"Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\shivam\OneDrive\Documents\Visual Studio 2010\WebSites\WebSite1\App_Data\Database.mdf;Integrated Security=True;User Instance=True");
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void Button4_Click(object sender, EventArgs e)
    {
        con.Open();
        SqlCommand cmd = new SqlCommand("insert into p19 values(@author,@id,@fname,@lname,@phone,@address,@city,@state,@zip,@contract)", con);
        cmd.Parameters.AddWithValue("@author",DropDownList1.SelectedItem.ToString());
        cmd.Parameters.AddWithValue("@id", TextBox1.Text);
        cmd.Parameters.AddWithValue("@fname", TextBox2.Text);
        cmd.Parameters.AddWithValue("@lname", TextBox3.Text);
        cmd.Parameters.AddWithValue("@phone", TextBox4.Text);
        cmd.Parameters.AddWithValue("@address", TextBox5.Text);
        cmd.Parameters.AddWithValue("@city", TextBox6.Text);
        cmd.Parameters.AddWithValue("@state", TextBox7.Text);
        cmd.Parameters.AddWithValue("@zip", TextBox8.Text);

        if (CheckBox1.Checked)
        {
            cmd.Parameters.AddWithValue("@contract",true);
        }
        else
        {
            cmd.Parameters.AddWithValue("@contract", false);
        }
        cmd.ExecuteNonQuery();
        Label1.Text = "record inserted";
        con.Close();
    }
    protected void Button3_Click(object sender, EventArgs e)
    {
        TextBox1.Text = " ";
        TextBox2.Text = " ";
        TextBox3.Text = " ";
        TextBox4.Text = " ";
        TextBox5.Text = " ";
        TextBox6.Text = " ";
        TextBox7.Text = " ";
        TextBox8.Text = " ";
    }
    protected void Button2_Click(object sender, EventArgs e)
    {
        con.Open();
        SqlCommand cmd1 = new SqlCommand("delete p19 where id=@id", con);
        cmd1.Parameters.AddWithValue("@id", TextBox1.Text);
        cmd1.ExecuteNonQuery();
        Label1.Text = "record deleted";
        con.Close();
    }
    protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
    {
        con.Open();
        SqlCommand cmd = new SqlCommand("select * from p19 where author=@author", con);
        cmd.Parameters.AddWithValue("@author", DropDownList1.SelectedItem.ToString());
        SqlDataAdapter da = new SqlDataAdapter();
        da.SelectCommand = cmd;
        DataSet ds = new DataSet();
        da.Fill(ds);
        if (ds.Tables[0].Rows.Count > 0)
        {
            TextBox1.Text = ds.Tables[0].Rows[0]["id"].ToString();
            TextBox2.Text = ds.Tables[0].Rows[0]["fname"].ToString();
            TextBox3.Text = ds.Tables[0].Rows[0]["lname"].ToString();
            TextBox4.Text = ds.Tables[0].Rows[0]["phone"].ToString();
            TextBox5.Text = ds.Tables[0].Rows[0]["address"].ToString();
            TextBox6.Text = ds.Tables[0].Rows[0]["city"].ToString();
            TextBox7.Text = ds.Tables[0].Rows[0]["state"].ToString();
            TextBox8.Text = ds.Tables[0].Rows[0]["zip"].ToString();
        }
        con.Close();
    }
    protected void Button1_Click(object sender, EventArgs e)
    {

        con.Open();
        SqlCommand cmd=new SqlCommand("update p19 set fname=@fname,lname=@lname,phone=@phone,address=@address,city=@city,state=@state,zip=@zip where id="+TextBox1.Text,con);

        cmd.Parameters.AddWithValue("@fname", TextBox2.Text);
        cmd.Parameters.AddWithValue("@lname", TextBox3.Text);
        cmd.Parameters.AddWithValue("@phone", TextBox4.Text);
        cmd.Parameters.AddWithValue("@address", TextBox5.Text);
        cmd.Parameters.AddWithValue("@city", TextBox6.Text);
        cmd.Parameters.AddWithValue("@state", TextBox7.Text);
        cmd.Parameters.AddWithValue("@zip", TextBox8.Text);
        cmd.ExecuteNonQuery();
        Label1.Text = "data updated";
        con.Close();   
    }
}