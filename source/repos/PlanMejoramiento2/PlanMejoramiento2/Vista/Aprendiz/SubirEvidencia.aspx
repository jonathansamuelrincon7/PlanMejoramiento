<%@ Page Title="Subir Evidencia" Language="C#" MasterPageFile="~/Vista/SiteMaster.Master" AutoEventWireup="true" CodeBehind="SubirEvidencia.aspx.cs" Inherits="PlanMejoramiento2.Vista.Aprendiz.SubirEvidencia" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    </asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-fluid mt-3">
        <div class="row justify-content-center">
            <div class="col-md-8">
                <div class="card shadow">
                    <div class="card-header bg-success text-white d-flex align-items-center">
                        <i class="bi bi-cloud-arrow-up-fill me-2" style="font-size: 1.5rem;"></i>
                        <h4 class="mb-0">Subir Evidencia de Plan de Mejoramiento</h4>
                    </div>
                    <div class="card-body bg-white p-4">

                        <asp:Label ID="lblMensaje" runat="server" Visible="false"></asp:Label>

                        <div class="mb-3">
                            <label class="form-label fw-bold text-dark">1. Seleccione el Plan de Mejoramiento Asignado:</label>
                            <asp:DropDownList ID="ddlPlanes" runat="server" CssClass="form-select">
                                <asp:ListItem Text="-- Seleccione un plan activo --" Value="0"></asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <div class="mb-3">
                            <label class="form-label fw-bold text-dark">2. Comentarios u Observaciones de la Entrega:</label>
                            <asp:TextBox ID="txtObservaciones" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4" 
                                placeholder="Escribe aquí una breve descripción o detalles sobre las evidencias que estás adjuntando..."></asp:TextBox>
                        </div>

                        <div class="mb-4">
                            <label class="form-label fw-bold text-dark">3. Adjuntar Archivo de Evidencia:</label>
                            <div class="input-group">
                                <asp:FileUpload ID="fileEvidencia" runat="server" CssClass="form-control" />
                            </div>
                            <div class="form-text text-muted mt-1">
                                <i class="bi bi-info-circle"></i> Formatos sugeridos: <strong>PDF, ZIP, RAR o DOCX</strong>. Tamaño máximo recomendado: 10MB.
                            </div>
                        </div>

                        <div class="d-flex justify-content-end gap-2 border-top pt-3">
                            <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="btn btn-secondary px-4" 
                                PostBackUrl="~/Vista/Aprendiz/DashboardAprendiz.aspx" />
                            <asp:Button ID="btnEnviar" runat="server" Text="Enviar Evidencia" CssClass="btn btn-primary px-4 fw-bold" 
                                OnClick="btnEnviar_Click" />
                        </div>

                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>