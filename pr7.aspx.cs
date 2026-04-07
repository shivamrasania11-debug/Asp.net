using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class pr7 : System.Web.UI.Page
{
    int count = 0;
    protected void Page_Load(object sender, EventArgs e)
    {
        Label1.ForeColor = System.Drawing.Color.Red;
        Label1.Text = "you select " + count + "course";

    }
    protected void CheckBoxList1_SelectedIndexChanged(object sender, EventArgs e)
    {
        ListBox1.Items.Clear();
        foreach (ListItem i in CheckBoxList1.Items)
        {
            if (i.Selected)
            {
                ListBox1.Items.Add(i);
                count = count + 1;
                if (count > 0)
                {
                    Label1.ForeColor = System.Drawing.Color.Green;
                    Label1.Text = "you selected " + count + "course";
                }
            }
        }
    }
}