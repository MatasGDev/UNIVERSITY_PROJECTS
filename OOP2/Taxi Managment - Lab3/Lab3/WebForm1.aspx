<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="Lab3.WebForm1" UnobtrusiveValidationMode="None" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="~/Content/styles.css" rel="stylesheet" runat="server" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">

            <div class="top">

                <div class="top-left box">
                    <asp:Label ID="Label12" runat="server" Text="DriverInfo"></asp:Label>
                    <br />
                     <asp:FileUpload ID="FileUpload1" runat="server" />
                     <br />
                     <asp:Label ID="Label13" runat="server" Text="CarInfo"></asp:Label>
                     <br />
                     <asp:FileUpload ID="FileUpload2" runat="server" />
                </div>

                <div class="top-center box">
                    <asp:Label ID="Label1" runat="server" Text="Kiek metų mašinai:"></asp:Label>
                    <br />
                    <asp:Label ID="Label2" runat="server" Text="Nuo:" />
                    <asp:TextBox ID="TextBoxMin" runat="server" Width="50px" />
                    <br />
                    <asp:Label ID="Label3" runat="server" Text="Iki:" />
                    <asp:TextBox ID="TextBoxMax" runat="server" Width="50px" />
                    <br />
                    <br />
                    <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Ieškoti" />
                </div>

                <div class="top-right box">
                    <asp:RequiredFieldValidator ControlToValidate="TextBoxMin" ErrorMessage="Įveskite Min" ForeColor="Red" runat="server" />
                    <br />
                    <asp:RangeValidator ControlToValidate="TextBoxMin" MinimumValue="0" MaximumValue="100" Type="Integer" ErrorMessage="Min 0-100" ForeColor="Red" runat="server" />
                    <br />
                    <asp:RequiredFieldValidator ControlToValidate="TextBoxMax" ErrorMessage="Įveskite Max" ForeColor="Red" runat="server" />
                    <br />
                    <asp:RangeValidator ControlToValidate="TextBoxMax" MinimumValue="0" MaximumValue="100" Type="Integer" ErrorMessage="Max 0-100" ForeColor="Red" runat="server" />
                    <br />
                    <asp:Label ID="Label4" runat="server" ForeColor="Red" Visible="False" />

               </div>

           </div>

           <div class="bottom">
                <div class ="right">
                    <asp:Label ID="Label5" runat="server" Text="Surasta informacija:"></asp:Label>
                    <br />
                    <asp:Table ID="TableNormal" runat="server" GridLines="Both">
                    </asp:Table>
                    <br />
                    <asp:Label ID="Label6" runat="server" Text="Surasta informacija be duplikatų:"></asp:Label>
                    <br />
                    <asp:Table ID="TableNoDuplicated" runat="server" GridLines="Both">
                    </asp:Table>
                    <br />
                    <asp:Label ID="Label7" runat="server" Text="Kurio gamintojo automobilis eksploatuojamas intensyviausiai:"></asp:Label>
                    <br />
                    <asp:Label ID="Label8" runat="server" Visible="False"></asp:Label>
                    <br />
                </div>
                <div class="left">
                    <asp:Label ID="Label9" runat="server" Text="Pradiniai duomenys:"></asp:Label>
                    <br />
                    <asp:Label ID="Label10" runat="server" Text="Drivers"></asp:Label>
                    <br />
                    <asp:Table ID="Table1" runat="server" GridLines="Both">
                    </asp:Table>
                    <br />
                    <asp:Label ID="Label11" runat="server" Text="Cars:"></asp:Label>
                    <br />
                    <asp:Table ID="Table2" runat="server" GridLines="Both">
                    </asp:Table>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
