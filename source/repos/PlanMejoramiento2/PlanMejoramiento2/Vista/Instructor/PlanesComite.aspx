<%@ Page Language="C#" MasterPageFile="~/Vista/SiteAdmin.Master"
AutoEventWireup="true"
CodeBehind="PlanesComite.aspx.cs"
Inherits="PlanMejoramiento2.Vista.Instructor.PlanesComite" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<div class="container-fluid">

    <h2 class="mb-4">Planes de Mejoramiento por Comité</h2>

    <div class="card shadow p-4 mb-4">

        <div class="row">

            <div class="col-md-4">
                <label>Plan Comité</label>
                <asp:DropDownList ID="ddlPlanComite"
                    runat="server"
                    CssClass="form-select">
                </asp:DropDownList>
            </div>

            <div class="col-md-4">
                <label>Producto</label>
                <asp:DropDownList ID="ddlProducto"
                    runat="server"
                    CssClass="form-select">

                    <asp:ListItem>Aprueba</asp:ListItem>
                    <asp:ListItem>No Aprueba</asp:ListItem>

                </asp:DropDownList>
            </div>

            <div class="col-md-4">
                <label>Conocimiento</label>
                <asp:DropDownList ID="ddlConocimiento"
                    runat="server"
                    CssClass="form-select">

                    <asp:ListItem>Aprueba</asp:ListItem>
                    <asp:ListItem>No Aprueba</asp:ListItem>

                </asp:DropDownList>
            </div>

        </div>

        <div class="row mt-3">

            <div class="col-md-4">
                <label>Desempeño</label>
                <asp:DropDownList ID="ddlDesempeno"
                    runat="server"
                    CssClass="form-select">

                    <asp:ListItem>Aprueba</asp:ListItem>
                    <asp:ListItem>No Aprueba</asp:ListItem>

                </asp:DropDownList>
            </div>

            <div class="col-md-8">
                <label>Observaciones</label>

                <asp:TextBox ID="txtObservaciones"
                    runat="server"
                    CssClass="form-control"
                    Rows="3"
                    TextMode="MultiLine">
                </asp:TextBox>
            </div>

        </div>

        <div class="mt-4">

            <asp:Button ID="btnGuardar"
                runat="server"
                Text="Guardar Evaluación Comité"
                CssClass="btn btn-success" />

        </div>

    </div>

    <div class="card shadow p-3">

        <h5>Planes Comité Registrados</h5>

        <asp:GridView ID="gvPlanesComite"
            runat="server"
            CssClass="table table-bordered table-hover"
            AutoGenerateColumns="False">

            <Columns>

                <asp:BoundField DataField="Id"
                    HeaderText="ID" />

                <asp:BoundField DataField="Aprendiz"
                    HeaderText="Aprendiz" />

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