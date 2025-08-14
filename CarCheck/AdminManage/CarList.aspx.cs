using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLL;

namespace CarCheck.AdminManage
{
    public partial class CarList : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindCars();
            }
        }

        private void BindCars()
        {
            List<Car> list = Car.GetAll();
            RptCars.DataSource = list;
            RptCars.DataBind();
        }

        protected void RptCars_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "del")
            {
                int id;
                if (int.TryParse(e.CommandArgument.ToString(), out id))
                {
                    Car.DeleteById(id);
                    BindCars();
                }
            }
        }
    }
}