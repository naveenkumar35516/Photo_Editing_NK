<%@ Page Language="C#" %>
<%@ Register Src="~/OilPaintEditor.ascx"
    TagPrefix="uc"
    TagName="Editor" %>

<!DOCTYPE html>
<html>
<head id="Head1" runat="server">
<title>Photo Editor</title>
</head>
<body>

<form id="Form1" runat="server">

<uc:Editor ID="Editor1"
    runat="server" />

</form>

</body>
</html>
