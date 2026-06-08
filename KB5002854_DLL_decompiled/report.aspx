<%@ Register Tagprefix="AccSrv" Namespace="Microsoft.Office.Access.Server.UI" Assembly="Microsoft.Office.Access.Server.UI, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Page Language="C#" Inherits="Microsoft.Office.Access.Server.UI.ReportPage,Microsoft.Office.Access.Server.UI,Version=16.0.0.0,Culture=neutral,PublicKeyToken=71e9bce111e9429c"       %>
<%@ Register Tagprefix="SharePoint" Namespace="Microsoft.SharePoint.WebControls" Assembly="Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %> <%@ Register Tagprefix="Utilities" Namespace="Microsoft.SharePoint.Utilities" Assembly="Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %> <%@ Import Namespace="Microsoft.SharePoint" %> <%@ Assembly Name="Microsoft.Web.CommandUI, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Strict//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-strict.dtd">
<html dir="<%$Resources:wss,multipages_direction_dir_value%>" runat="server" style="overflow:hidden;width:100%;height:100%">
<head runat="server">
<SharePoint:CssLink runat="server"/>
<SharePoint:Theme runat="server"/>
<SharePoint:ScriptLink id="m_coreScriptLink" language="javascript" name="core.js" runat="server"/>
<title>{0}</title>
</head>

<body style="width:100%;height:100%;" onresize="ResizeRSViewerPage();">
<form id="Form1" runat="server" style="width:100%;height:100%;" >

<asp:ScriptManager ID="AjaxScriptManager" AsyncPostBackTimeout="0" runat="server" />
<div id="m_content" style="width:100%;height:100%;" >
<AccSrv:RSSettings runat="server" id="m_rsSettings" visible="false" RdlPath="{1}" />
<asp:Placeholder runat="server" id="m_reportPlaceHolder" />
</div>

<script type="text/javascript" language="javascript">
var previousWindowHeight = -1;
function ResizeRSViewerPage() {{
if (previousWindowHeight === document.body.clientHeight || document.body.clientHeight == 0)
return;

var contentBlock = $get("m_content");

if (contentBlock != null) {{
contentBlock.style.display = "none";

var targetHeight = document.body.clientHeight;
if (targetHeight < 0)
targetHeight = 0;
contentBlock.style.height = targetHeight + "px";

contentBlock.style.display = "";
}}

previousWindowHeight = document.body.clientHeight;
}}
ResizeRSViewerPage();
</script>

</form>
</body>
</html>
