using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SISTEMA.CITASM.P
{
    public partial class medicosCat : System.Web.UI.Page
    {

        medicosfDataContext medico = new medicosfDataContext();
        protected void Page_Load(object sender, EventArgs e)
        {
            DataList1.DataSource = medico.Medicos;
            DataList1.DataBind();

            if (!Request.IsAuthenticated)
            {
                // Redirigir al Login si no está autenticado
                Response.Redirect("INICIOSESION.aspx");
            }

        }
    }
}