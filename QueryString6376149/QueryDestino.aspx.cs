using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QueryString6376149
{
    public partial class QueryDestino : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Extraer las variables desde Request.QueryString
            if (Request.QueryString["prod"] != null && Request.QueryString["precio"] != null)
            {
                string p = Request.QueryString["prod"];
                string pr = Request.QueryString["precio"];
                lblInformacion.Text = "Producto: " + p + " | Precio: $" + pr;
            }
        }
    }
}