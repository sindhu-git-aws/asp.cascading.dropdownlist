using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace asp.cascading.dropdownlist
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack )
            {
                ddlcountry.Items.Add("--selected country--");
                ddlcountry.Items.Add("USA");
                ddlcountry.Items.Add("INDIA");
                ddlcountry.Items.Add("UK");

            }

        }

        protected void ddlcountry_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlstate.Items.Clear();
            if(ddlcountry.SelectedValue =="USA")
            {
                ddlstate.Items.Add("----selected state---");
                ddlstate.Items.Add("california");
                ddlstate.Items.Add("newyork");
                ddlstate.Items.Add("texas");

            }
            else if(ddlcountry.SelectedValue =="INDIA")
            {
                ddlstate.Items.Add("----selected state---");
                ddlstate.Items.Add("maharastra");
                ddlstate.Items.Add("gujarat");
                ddlstate.Items.Add("punjab");
                ddlstate.Items.Add("telangana");


            }
            else if (ddlcountry.SelectedValue == "UK")
            {
                ddlstate.Items.Add("----selected state---");
                ddlstate.Items.Add("england");
                ddlstate.Items.Add("scotland");
                ddlstate.Items.Add("wales");


            }

        }
    }
}