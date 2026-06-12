<%@ Page Language="C#" MasterPageFile="~/Vista/SiteAdmin.Master"
AutoEventWireup="true"
CodeBehind="Competencias.aspx.cs"
Inherits="PlanMejoramiento2.Vista.Administrador.Competencias" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<div class="container-fluid">

    <h2 class="mb-4">Gestión de Competencias</h2>

    <div class="card shadow p-4 mb-4">

        <div class="row">

            <div class="col-md-3">
                <label>Código Competencia</label>
                <asp:TextBox ID="txtCodigoCompetencia"
                    runat="server"
                    CssClass="form-control">
                </asp:TextBox>
            </div>

            <div class="col-md-5">
                <label>Descripción</label>
                <asp:TextBox ID="txtDescripcion"
                    runat="server"
                    CssClass="form-control">
                </asp:TextBox>
            </div>

            <div class="col-md-4">
                <label>Programa</label>
                <asp:DropDownList ID="ddlPrograma"
                    runat="server"
                    CssClass="form-select">
                </asp:DropDownList>
            </div>

        </div>

        <div class="mt-4">

            <asp:Button ID="btnGuardar"
                runat="server"
                Text="Guardar"
                CssClass="btn btn-success me-2" />

            <asp:Button ID="btnModificar"
                runat="server"
                Text="Modificar"
                CssClass="btn btn-warning me-2" />

            <asp:Button ID="btnEliminar"
                runat="server"
                Text="Eliminar"
                CssClass="btn btn-danger me-2" />

            <asp:Button ID="btnLimpiar"
                runat="server"
                Text="Limpiar"
                CssClass="btn btn-secondary" />

        </div>

    </div>

    <div class="card shadow p-3">

        <h5>Listado de Competencias</h5>

        <asp:GridView ID="gvCompetencias"
            runat="server"
            CssClass="table table-bordered table-hover"
            AutoGenerateColumns="False">

            <Columns>

                <asp:BoundField DataField="Id"
                    HeaderText="ID" />

                <asp:BoundField DataField="CodigoCompetencia"
                    HeaderText="Código" />

                <asp:BoundField DataField="Descripcion"
                    HeaderText="Descripción" />

                <asp:BoundField DataField="Programa"
                    HeaderText="Programa" />

            </Columns>

        </asp:GridView>

    </div>

</div>

</asp:Content>