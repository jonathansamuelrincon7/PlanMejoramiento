using System;
using System.Web;
using System.Web.UI;

namespace PlanMejoramiento2.Vista
{
    public partial class SiteAdmin : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["IdUsuario"] == null || Session["IdRol"] == null)
            {
                Response.Redirect("~/Login.aspx", false);
                HttpContext.Current.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!IsPostBack)
            {
                lblUsuario.Text = "Bienvenido, " + Session["NombreCompleto"].ToString();

                string idRol = Session["IdRol"].ToString();

                switch (idRol)
                {
                    case "1": // Administrador de Centro
                        lblNombreRol.Text = "Administrador";
                        pnlMenuAdmin.Visible = true;
                        break;

                    case "2": // Instructor
                        lblNombreRol.Text = "Instructor";
                        pnlMenuInstructor.Visible = true;
                        break;

                    case "3": // Aprendiz
                        lblNombreRol.Text = "Aprendiz";
                        pnlMenuAprendiz.Visible = true;
                        break;

                    default:
                        MtCerrarSesionCompleta();
                        break;
                }
            }
        }

        protected void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            MtCerrarSesionCompleta();
        }

        private void MtCerrarSesionCompleta()
        {
            Session.Clear();
            Session.Abandon();

         

            Response.Redirect("~/Login.aspx", false);
            HttpContext.Current.ApplicationInstance.CompleteRequest();
        }
    }
}