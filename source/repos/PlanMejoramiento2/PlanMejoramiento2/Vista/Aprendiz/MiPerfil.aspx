<%@ Page Title="Mi Perfil" Language="C#" MasterPageFile="~/Vista/SiteMaster.Master" AutoEventWireup="true" CodeBehind="MiPerfil.aspx.cs" Inherits="PlanMejoramiento2.Vista.Aprendiz.MiPerfil" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    </asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-fluid mt-3">
        <div class="row justify-content-center">
            <div class="col-md-8">
                <div class="card shadow">
                    <div class="card-header bg-primary text-white d-flex align-items-center">
                        <i class="bi bi-person-circle me-2" style="font-size: 1.5rem;"></i>
                        <h4 class="mb-0">Mi Perfil de Aprendiz</h4>
                    </div>
                    <div class="card-body bg-white p-4">
                        
                        <asp:Label ID="lblMensaje" runat="server" Visible="false"></asp:Label>

                        <h5 class="text-secondary border-bottom pb-2 mb-3">Información del Usuario</h5>
                        
                        <div class="row mb-3">
                            <div class="col-md-6">
                                <label class="form-label fw-bold text-dark">Documento de Identidad:</label>
                                <asp:TextBox ID="txtDocumento" runat="server" CssClass="form-control bg-light" Enabled="false"></asp:TextBox>
                            </div>
                            <div class="col-md-6">
                                <label class="form-label fw-bold text-dark">Nombre Completo:</label>
                                <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control bg-light" Enabled="false"></asp:TextBox>
                            </div>
                        </div>

                        <div class="row mb-4">
                            <div class="col-md-6">
                                <label class="form-label fw-bold text-dark">Correo Electrónico:</label>
                                <asp:TextBox ID="txtCorreo" runat="server" CssClass="form-control bg-light" Enabled="false"></asp:TextBox>
                            </div>
                            <div class="col-md-6">
                                <label class="form-label fw-bold text-dark">Código de Ficha:</label>
                                <asp:TextBox ID="txtFicha" runat="server" CssClass="form-control bg-light" Enabled="false"></asp:TextBox>
                            </div>
                        </div>

                        <h5 class="text-secondary border-bottom pb-2 mb-3">Seguridad y Cuenta</h5>

                        <div class="row mb-4">
                            <div class="col-md-6">
                                <label class="form-label fw-semibold">Nueva Contraseña:</label>
                                <asp:TextBox ID="txtNuevaClave" runat="server" CssClass="form-control" TextMode="Password" placeholder="Mínimo 4 caracteres"></asp:TextBox>
                            </div>
                            <div class="col-md-6">
                                <label class="form-label fw-semibold">Confirmar Nueva Contraseña:</label>
                                <asp:TextBox ID="txtConfirmarClave" runat="server" CssClass="form-control" TextMode="Password" placeholder="Repite la contraseña"></asp:TextBox>
                            </div>
                        </div>

                        <div class="d-flex justify-content-end gap-2 border-top pt-3">
                            <asp:Button ID="btnGuardar" runat="server" Text="Actualizar Contraseña" CssClass="btn btn-success px-4" OnClick="btnGuardar_Click" />
                        </div>

                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>