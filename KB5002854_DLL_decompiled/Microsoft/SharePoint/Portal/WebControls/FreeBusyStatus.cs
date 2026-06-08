using System;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class FreeBusyStatus : WebControl
{
	private string DivId => ClientID + "_div";

	protected override void OnPreRender(EventArgs e)
	{
		SPSCommon.StopProcessingRequestIfNotNeeded(Page);
		string text = null;
		ProfilePropertyLoader profilePropertyLoader = ProfilePropertyLoader.FindLoader(Page);
		if (profilePropertyLoader != null && profilePropertyLoader.ProfileLoaded != null)
		{
			text = (string)profilePropertyLoader.ProfileLoaded["WorkEmail"].Value;
		}
		if (string.IsNullOrEmpty(text))
		{
			Visible = false;
			return;
		}
		ScriptManager.GetCurrent(Page)?.Services.Add(new ServiceReference("~/_vti_bin/asynchronouswebpartservice.json"));
		SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "__CallbackHandler__" + ClientID, GenerateScriptForWebServiceHandler());
		SPPageContentManager.RegisterStartupScript(Page, GetType(), "__CallbackInvocation__" + ClientID, "Microsoft.SharePoint.Portal.Internal.AsynchronousWebPartService.GetFreeBusyStatusForOneUser('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "', freeBusyForOneUserOnSuccess, null);");
		CssRegistration.Register("Themable/portal.css");
		base.OnPreRender(e);
	}

	private string GenerateScriptForWebServiceHandler()
	{
		StringBuilder stringBuilder = new StringBuilder(2048);
		stringBuilder.AppendLine("function freeBusyForOneUserOnSuccess(status) {");
		stringBuilder.AppendLine(" if (!status.CurrentEventType) return;");
		stringBuilder.AppendLine(" if (status.CurrentEventType == status.NextEventType) {");
		stringBuilder.Append(" var msg = '");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)7149)));
		stringBuilder.AppendLine("';");
		stringBuilder.AppendLine("     msg = msg.replace('{0}', status.CurrentEventType);");
		stringBuilder.AppendLine(" }");
		stringBuilder.AppendLine(" else {");
		stringBuilder.Append(" var msg = '");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)7150)));
		stringBuilder.AppendLine("';");
		stringBuilder.AppendLine("     msg = msg.replace('{0}', status.CurrentEventType);");
		stringBuilder.AppendLine("     msg = msg.replace('{1}', status.NextEventType);");
		stringBuilder.AppendLine("     msg = msg.replace('{2}', status.NextEventTime);");
		stringBuilder.AppendLine(" }");
		stringBuilder.Append("     var outerDiv = document.getElementById('").Append(DivId).AppendLine("');");
		stringBuilder.AppendLine("     outerDiv.appendChild(document.createTextNode(' '+msg));");
		stringBuilder.AppendLine("     outerDiv.style.display = '';");
		stringBuilder.AppendLine("}");
		return stringBuilder.ToString();
	}

	public override void RenderControl(HtmlTextWriter writer)
	{
		if (writer != null)
		{
			writer.Write("<div id=\"");
			writer.Write(DivId);
			writer.Write("\" style=\"display:none\"></div>");
		}
	}
}
