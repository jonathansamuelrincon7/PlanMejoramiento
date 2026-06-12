<%@ Page Language="C#" MasterPageFile="~/Vista/SiteAdmin.Master"
AutoEventWireup="true"
CodeBehind="CargaMasivaAprendices.aspx.cs"
Inherits="PlanMejoramiento2.Vista.Administrador.CargaMasivaAprendices" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<div class="container-fluid">

    <h2 class="mb-4">Carga Masiva de Aprendices</h2>

    <div class="card shadow p-4 mb-4">

        <div class="row">

            <div class="col-md-12">

                <label class="form-label">
                    Seleccione archivo Excel (.xlsx)
                </label>

                <asp:FileUpload ID="fuExcel"
                    runat="server"
                    CssClass="form-control" />

            </div>

        </div>

        <div class="mt-4">

            <asp:Button ID="btnCargar"
                runat="server"
                Text="Procesar Archivo"
                CssClass="btn btn-success" />

        </div>

        <div class="mt-3">

            <asp:Label ID="lblMensaje"
                runat="server"
                CssClass="alert alert-info d-block"
                Visible="false">
            </asp:Label>

        </div>

    </div>

    <div class="card shadow p-3">

        <h5>Vista Previa</h5>

        <asp:GridView ID="gvExcel"
            runat="server"
            CssClass="table table-bordered table-hover"
            AutoGenerateColumns="True">
        </asp:GridView>

    </div>

    <div class="card shadow p-3 mt-4">

        <h5>Errores Encontrados</h5>

        <asp:GridView ID="gvErrores"
            runat="server"
            CssClass="table table-bordered table-danger"
            AutoGenerateColumns="True">
        </asp:GridView>

    </div>

</div>

</asp:Content>