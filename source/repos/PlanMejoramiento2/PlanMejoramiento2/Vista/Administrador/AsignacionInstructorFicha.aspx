<%@ Page Language="C#" MasterPageFile="~/Vista/SiteAdmin.Master"
AutoEventWireup="true"
CodeBehind="AsignacionInstructorFicha.aspx.cs"
Inherits="PlanMejoramiento2.Vista.Administrador.AsignacionInstructorFicha" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<div class="container-fluid">

    <h2 class="mb-4">Asignación Instructor - Ficha</h2>

    <div class="card shadow p-4 mb-4">

        <div class="row">

            <div class="col-md-6">
                <label>Instructor</label>
                <asp:DropDownList ID="ddlInstructor"
                    runat="server"
                    CssClass="form-select">
                </asp:DropDownList>
            </div>

            <div class="col-md-6">
                <label>Ficha</label>
                <asp:DropDownList ID="ddlFicha"
                    runat="server"
                    CssClass="form-select">
                </asp:DropDownList>
            </div>

        </div>

        <div class="mt-4">

            <asp:Button ID="btnAsignar"
                runat="server"
                Text="Asignar Instructor"
                CssClass="btn btn-success" />

        </div>

    </div>

    <div class="card shadow p-3">

        <h5>Asignaciones Registradas</h5>

        <asp:GridView ID="gvAsignaciones"
            runat="server"
            CssClass="table table-bordered table-hover"
            AutoGenerateColumns="False">

            <Columns>

                <asp:BoundField DataField="Id"
                    HeaderText="ID" />

                <asp:BoundField DataField="Instructor"
                    HeaderText="Instructor" />

                <asp:BoundField DataField="Ficha"
                    HeaderText="Ficha" />

            </Columns>

        </asp:GridView>

    </div>

</div>

</asp:Content>