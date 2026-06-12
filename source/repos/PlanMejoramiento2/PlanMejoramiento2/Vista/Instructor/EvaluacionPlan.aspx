<%@ Page Language="C#" MasterPageFile="~/Vista/SiteAdmin.Master"
AutoEventWireup="true"
CodeBehind="EvaluacionPlan.aspx.cs"
Inherits="PlanMejoramiento2.Vista.Instructor.EvaluacionPlan" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<div class="container-fluid">

    <h2 class="mb-4">Evaluación del Plan de Mejoramiento</h2>

    <div class="card shadow p-4 mb-4">

        <div class="row">

            <div class="col-md-6">
                <label>Plan de Mejoramiento</label>
                <asp:DropDownList ID="ddlPlan"
                    runat="server"
                    CssClass="form-select">
                </asp:DropDownList>
            </div>

            <div class="col-md-6">
                <label>Fecha Evaluación</label>
                <asp:TextBox ID="txtFechaEvaluacion"
                    runat="server"
                    TextMode="Date"
                    CssClass="form-control">
                </asp:TextBox>
            </div>

        </div>

        <div class="row mt-3">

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

            <div class="col-md-4">

                <label>Desempeño</label>

                <asp:DropDownList ID="ddlDesempeno"
                    runat="server"
                    CssClass="form-select">

                    <asp:ListItem>Aprueba</asp:ListItem>
                    <asp:ListItem>No Aprueba</asp:ListItem>

                </asp:DropDownList>

            </div>

        </div>

        <div class="mt-4">

            <asp:Button ID="btnGuardar"
                runat="server"
                Text="Guardar Evaluación"
                CssClass="btn btn-success me-2" />

            <asp:Button ID="btnModificar"
                runat="server"
                Text="Modificar"
                CssClass="btn btn-warning me-2" />

            <asp:Button ID="btnEliminar"
                runat="server"
                Text="Eliminar"
                CssClass="btn btn-danger" />

        </div>

    </div>

    <div class="card shadow p-3">

        <h5>Evaluaciones Registradas</h5>

        <asp:GridView ID="gvEvaluaciones"
            runat="server"
            CssClass="table table-bordered table-hover"
            AutoGenerateColumns="False">

            <Columns>

                <asp:BoundField DataField="Id"
                    HeaderText="ID" />

                <asp:BoundField DataField="Plan"
                    HeaderText="Plan" />

                <asp:BoundField DataField="EvaluacionProducto"
                    HeaderText="Producto" />

                <asp:BoundField DataField="EvaluacionConocimiento"
                    HeaderText="Conocimiento" />

                <asp:BoundField DataField="EvaluacionDesempeño"
                    HeaderText="Desempeño" />

                <asp:BoundField DataField="FechaEvaluacion"
                    HeaderText="Fecha" />

            </Columns>

        </asp:GridView>

    </div>

</div>

</asp:Content>