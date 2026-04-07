using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;

public partial class pr19 : System.Web.UI.Page
{
    SqlConnection con = new SqlConnection(@"Data Source=.\SQLEXPRESS;AttachDbFilename=C:\Users\shivam\OneDrive\Documents\Visual Studio 2010\WebSites\WebSite1\App_Data\Database.mdf;Integrated Security=True;User Instance=True");

    protected void Page_Load(object sender, EventArgs e)
    {
        con.Open();
    }
    protected void Button4_Click(object sender, EventArgs e)
    {
        SqlCommand cmd = new SqlCommand("insert into d19 values(@author,@id,@fname,@lname,@phone,@address,@city,@state,@zip,@cont)",con);

        cmd.Parameters.AddWithValue("@author",DropDownList1.SelectedItem.ToString());
        cmd.Parameters.AddWithValue("@id",TextBox1.Text);
        cmd.Parameters.AddWithValue("@fname", TextBox2.Text);
        cmd.Parameters.AddWithValue("@lname", TextBox3.Text);
        cmd.Parameters.AddWithValue("@phone", TextBox4.Text);
        cmd.Parameters.AddWithValue("@address", TextBox5.Text);
        cmd.Parameters.AddWithValue("@city", TextBox6.Text);
        cmd.Parameters.AddWithValue("@state", TextBox7.Text);
        cmd.Parameters.AddWithValue("@zip", TextBox8.Text);

        if (CheckBox1.Checked)
        {
            cmd.Parameters.AddWithValue("@cont",true);

        }
        else
        {
            cmd.Parameters.AddWithValue("@cont", false);
        }
        cmd.ExecuteNonQuery();
        Label1.Text = "Data Inserted";
        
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
        SqlCommand cmd = new SqlCommand("delete d19 where id=@id",con);
        cmd.Parameters.AddWithValue("@id",TextBox1.Text);
        cmd.ExecuteNonQuery();
        Label1.Text = "Data Deleted";
       
    }
    protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
    {
        SqlCommand cmd = new SqlCommand("select * from d19 where author=@author", con);
        cmd.Parameters.AddWithValue("@author", DropDownList1.SelectedItem.ToString());
        SqlDataAdapter dap = new SqlDataAdapter();
        dap.SelectCommand = cmd;
        DataSet ds = new DataSet();
        dap.Fill(ds);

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
            CheckBox1.Checked = ds.Tables[0].Rows[0]["cont"].ToString() == "1";


            Label1.Text = "Data Selected";
        }
           
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        SqlCommand cmd = new SqlCommand("update d19 set fname=@fname,lname=@lname,phone=@phone,address=@address,city=@city,state=@state,zip=@zip,cont=@cont  where id=@id",con);

        cmd.Parameters.AddWithValue("@id", TextBox1.Text);
        cmd.Parameters.AddWithValue("@fname", TextBox2.Text);
        cmd.Parameters.AddWithValue("@lname", TextBox3.Text);
        cmd.Parameters.AddWithValue("@phone", TextBox4.Text);
        cmd.Parameters.AddWithValue("@address", TextBox5.Text);
        cmd.Parameters.AddWithValue("@city", TextBox6.Text);
        cmd.Parameters.AddWithValue("@state", TextBox7.Text);
        cmd.Parameters.AddWithValue("@zip", TextBox8.Text);
        cmd.Parameters.AddWithValue("@cont",DropDownList1.SelectedItem.ToString());
        cmd.ExecuteNonQuery();
        Label1.Text = "Data Updated";
        con.Close();
    }
}