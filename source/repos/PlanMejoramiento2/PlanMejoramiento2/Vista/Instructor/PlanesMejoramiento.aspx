<%@ Page Language="C#" MasterPageFile="~/Vista/SiteAdmin.Master"
AutoEventWireup="true"
CodeBehind="PlanesMejoramiento.aspx.cs"
Inherits="PlanMejoramiento2.Vista.Instructor.PlanesMejoramiento" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<div class="container-fluid">

    <h2 class="mb-4">Gestión de Planes de Mejoramiento</h2>

    <div class="card shadow p-4 mb-4">

        <div class="row">

            <div class="col-md-4">
                <label>Aprendiz</label>
                <asp:DropDownList ID="ddlAprendiz"
                    runat="server"
                    CssClass="form-select">
                </asp:DropDownList>
            </div>

            <div class="col-md-4">
                <label>Resultado de Aprendizaje</label>
                <asp:DropDownList ID="ddlResultado"
                    runat="server"
                    CssClass="form-select">
                </asp:DropDownList>
            </div>

            <div class="col-md-4">
                <label>Tipo Plan</label>
                <asp:DropDownList ID="ddlTipoPlan"
                    runat="server"
                    CssClass="form-select">

                    <asp:ListItem>Interno</asp:ListItem>
                    <asp:ListItem>Comité</asp:ListItem>

                </asp:DropDownList>
            </div>

        </div>

        <div class="row mt-3">

            <div class="col-md-4">
                <label>Fecha Asignación</label>
                <asp:TextBox ID="txtFechaAsignacion"
                    runat="server"
                    TextMode="Date"
                    CssClass="form-control">
                </asp:TextBox>
            </div>

            <div class="col-md-4">
                <label>Fecha Límite</label>
                <asp:TextBox ID="txtFechaLimite"
                    runat="server"
                    TextMode="Date"
                    CssClass="form-control">
                </asp:TextBox>
            </div>

            <div class="col-md-4">
                <label>Estado</label>
                <asp:DropDownList ID="ddlEstado"
                    runat="server"
                    CssClass="form-select">

                    <asp:ListItem>Pendiente</asp:ListItem>
                    <asp:ListItem>En Proceso</asp:ListItem>
                    <asp:ListItem>Aprobado</asp:ListItem>
                    <asp:ListItem>No Aprobado</asp:ListItem>

                </asp:DropDownList>
            </div>

        </div>

        <div class="row mt-3">

            <div class="col-md-12">
                <label>Observaciones / Actividades</label>
                <asp:TextBox ID="txtObservaciones"
                    runat="server"
                    CssClass="form-control"
                    Rows="4"
                    TextMode="MultiLine">
                </asp:TextBox>
            </div>

        </div>

        <div class="mt-4">

            <asp:Button ID="btnGuardar"
                runat="server"
                Text="Guardar Plan"
                CssClass="btn btn-success me-2" />

            <asp:Button ID="btnModificar"
                runat="server"
                Text="Modificar"
                CssClass="btn btn-warning me-2" />

            <asp:Button ID="btnEliminar"
                runat="server"
                Text="Eliminar"
                CssClass="btn btn-danger me-2" />

        </div>

    </div>

    <div class="card shadow p-3">

        <h5>Planes Registrados</h5>

        <asp:GridView ID="gvPlanes"
            runat="server"
            CssClass="table table-bordered table-hover"
            AutoGenerateColumns="False">

            <Columns>

                <asp:BoundField DataField="Id"
                    HeaderText="ID" />

                <asp:BoundField DataField="Aprendiz"
                    HeaderText="Aprendiz" />

                <asp:BoundField DataField="TipoPlan"
                    HeaderText="Tipo Plan" />

                <asp:BoundField DataField="FechaAsignacion"
                    HeaderText="Fecha Asignación" />

                <asp:BoundField DataField="FechaLimite"
                    HeaderText="Fecha Límite" />

                <asp:BoundField DataField="EstadoPlan"
                    HeaderText="Estado" />

            </Columns>

        </asp:GridView>

    </div>

</div>

</asp:Content>