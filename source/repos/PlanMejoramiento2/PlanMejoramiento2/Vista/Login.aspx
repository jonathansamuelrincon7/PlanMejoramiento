<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="PlanMejoramiento2.Vista.Login" %>

<!DOCTYPE html>

<html>
<head runat="server">
    <title>Login</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body>

    <form id="form1" runat="server">

        <div class="container mt-5" style="max-width: 400px">

            <h3>Iniciar Sesión</h3>

            <asp:Label ID="lblError" runat="server" CssClass="text-danger"></asp:Label>

            <div class="mb-3">
                <asp:TextBox ID="txtCorreo" runat="server" CssClass="form-control" placeholder="Correo"></asp:TextBox>
            </div>

            <div class="mb-3">
                <asp:TextBox ID="txtContrasena" runat="server" CssClass="form-control" TextMode="Password" placeholder="Contraseña"></asp:TextBox>
            </div>

            <asp:Button ID="btnIngresar"
                runat="server"
                Text="Ingresar"
                CssClass="btn btn-primary"
                OnClick="btnIngresar_Click" />

        </div>

    </form>

</body>
</html>
