<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="Lab4.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="Styles/Styles.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">

        <div>
            <asp:Label ID="Label2" class="main-title" runat="server" Text="Pasirinkite failus:"></asp:Label>
            <br />
            <asp:FileUpload ID="FileUpload1" runat="server" AllowMultiple="True" />
            <asp:Label ID="Label3" runat="server"></asp:Label>
            <br />
            <br />
            <asp:Button ID="Button2" runat="server" Text="Ieškoti" OnClick="Button1_Click" Height="24px" Width="147px" />
            <br />
            <asp:Label ID="ErrorLabel" runat="server" ForeColor="Red" Visible="False"></asp:Label>
            <br />
        </div>

        <div class="layout">

            <div class="left box">
                <asp:Label ID="Label1" class="main-title" runat="server" Text="Pradiniai Duomenys:"></asp:Label>
                <asp:Panel ID="Panel1" runat="server"></asp:Panel>
            </div>

            <div class="right box">
                <asp:Label ID="Label4" class="main-title" runat="server" Text="Rezultatai:"></asp:Label>
                <asp:Panel ID="Panel2" runat="server"></asp:Panel>
            </div>

        </div>

    </form>
</body>
</html>
