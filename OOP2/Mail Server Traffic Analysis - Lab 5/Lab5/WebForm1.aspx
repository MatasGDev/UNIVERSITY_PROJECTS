<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="Lab5.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link rel="stylesheet" type="text/css" href="Styles/styles.css" />
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
</head>
<body>
    <form id="form2" runat="server">

        <div id="valdymas">
            <asp:Label ID="LabelError" runat="server" Visible="false" />

            <div class="card">
                <asp:Label ID="Label1" runat="server" class="H2" Text="1. Serverių neaktyvios valandos"></asp:Label>
                <br />
                <asp:Label ID="Label2" runat="server" Text="Sąrašas serverių ir valandų, kuriomis nebuvo perduota nei vieno baito."></asp:Label>
                <br />
                <asp:Button ID="Button1" runat="server" Text="Ieškoti neaktyvių valandų" CssClass="btn btn-primary" OnClick="Button1_Click" />
                <asp:Panel ID="ResultsPanel1" runat="server" Visible="false">
                    <br /><asp:Label ID="LabelResult1" runat="server" CssClass="result-label" /><br /><br />
                    <asp:Table ID="Table1" runat="server" />
                </asp:Panel>
            </div>

            <div class="card">
                <asp:Label ID="Label3" runat="server" CssClass="H2" Text="2. Mažiausiai laiškų siuntęs siuntėjas"></asp:Label>
                <br />
                <asp:Label ID="Label4" runat="server" Text="Pasirinkite dieną ir sužinokite, kuris siuntėjas išsiuntė mažiausiai laiškų."></asp:Label>
                <br />
                <asp:DropDownList ID="DropDownListDates" runat="server" />
                <asp:Button ID="Button2" runat="server" Text="Ieškoti" CssClass="btn btn-success" OnClick="Button2_Click" />
                <asp:Panel ID="ResultsPanel2" runat="server" Visible="false">
                    <br /><asp:Label ID="LabelResult2" runat="server" CssClass="result-label" /><br /><br />
                    <asp:Table ID="Table2" runat="server" />
                </asp:Panel>
            </div>
        </div>

        <div id="pradiniai">
            <div class="card">
                <asp:Label ID="Label5" runat="server" class="H2" Text="Pradiniai duomenys"></asp:Label>
                <br />
                <br />
                <asp:Label ID="Label6" runat="server" class="H3" Text="Serveriai"></asp:Label>
                <br />
                <br />
                <asp:Label ID="LabelServersInfo" runat="server" CssClass="error-box" Visible="false" />
                <asp:Table ID="TableServers" runat="server" />
                <br />
                <asp:Label ID="Label7" runat="server" class="H3" Text="Visos dienos"></asp:Label>
                <br />
                <br />
                <asp:Label ID="LabelLogsInfo" runat="server" CssClass="error-box" Visible="false" />
                <br /><br />
                <asp:PlaceHolder ID="PlaceHolderLogs" runat="server" />
            </div>
        </div>

    </form>
</body>
</html>