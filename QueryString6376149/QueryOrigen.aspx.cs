using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QueryString6376149
{
    public partial class QueryOrigen : System.Web.UI.Page
    {
        
            protected void btnEnviar_Click(object sender, EventArgs e)
            {
                string producto = "Herramientas_Ferreteria";
                string precio = "24.50";

                // La guía explica concatenar las variables usando '?' y '&' en el Response.Redirect
                Response.Redirect("QueryDestino.aspx?prod=" + producto + "&precio=" + precio);
            }
        
    }
}