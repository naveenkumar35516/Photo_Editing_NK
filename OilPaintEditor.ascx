<%@ Control Language="C#" AutoEventWireup="true"
    CodeFile="OilPaintEditor.ascx.cs"
    Inherits="OilPaintEditor" %>

<style>
.editorBox{
    width:580px;
    padding:20px;
    border:3px solid #333;
    background:#f2f2f2;
    font-family:Arial;
}
.preview{
    border:3px solid black;
    margin-top:10px;
}
</style>

<div class="editorBox">

<h2>🎨 Integrated Photo Editor</h2>

Upload Photo<br />
<asp:FileUpload ID="fileUpload" runat="server" />
<br /><br />

Strength (1–20 Integer)<br />
<asp:TextBox ID="txtStrength"
    runat="server" Text="5" Width="60"/>

<br /><br />

Background Color<br />
<asp:DropDownList ID="ddlBgColor" runat="server">
    <asp:ListItem>White</asp:ListItem>
    <asp:ListItem>Black</asp:ListItem>
    <asp:ListItem>Red</asp:ListItem>
    <asp:ListItem>Blue</asp:ListItem>
    <asp:ListItem>Green</asp:ListItem>
    <asp:ListItem>Yellow</asp:ListItem>
</asp:DropDownList>

<br /><br />

<asp:Button ID="btnOil" runat="server"
    Text="Oil Paint"
    OnClick="btnOil_Click" />

<asp:Button ID="btnSketch" runat="server"
    Text="Pencil Sketch"
    OnClick="btnSketch_Click" />

<asp:Button ID="btnCartoon" runat="server"
    Text="Cartoon"
    OnClick="btnCartoon_Click" />

<asp:Button ID="btnBlur" runat="server"
    Text="Blur"
    OnClick="btnBlur_Click" />

<asp:Button ID="btnBg" runat="server"
    Text="BG Remove + Merge"
    OnClick="btnBg_Click" />

<br /><br />

<asp:Image ID="imgPreview"
    runat="server"
    Width="480"
    CssClass="preview"/>

<br /><br />

<asp:Button ID="btnSave"
    runat="server"
    Text="💾 Save Image"
    OnClick="btnSave_Click" />

<br /><br />

<asp:Label ID="lblMsg"
    runat="server"
    Font-Bold="true"
    ForeColor="Green"/>

<br />

<asp:Label ID="lblSave"
    runat="server"
    Font-Bold="true"
    ForeColor="Blue"/>

</div>
