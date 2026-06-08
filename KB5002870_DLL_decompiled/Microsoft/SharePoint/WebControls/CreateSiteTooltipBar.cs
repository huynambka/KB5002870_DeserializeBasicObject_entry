using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.ApplicationPages;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class CreateSiteTooltipBar : WebControl
{
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		try
		{
			if (CentralAdminCommon.IsHybridConfigured())
			{
				string text = CentralAdminCommon.HybridGetSpoUrl("AdminSiteCollectionCreation");
				if (!string.IsNullOrEmpty(text))
				{
					string displayText = string.Format(CultureInfo.CurrentUICulture, SPHttpUtility.HtmlEncode(SPResource.GetString("CreateSite_SPOSiteCollection_Text", new object[0])), new object[2]
					{
						string.Format(CultureInfo.InvariantCulture, "<a href=\"{0}\" target='_top'>", new object[1] { SPHttpUtility.HtmlUrlAttributeEncode(text) }),
						"</a>"
					});
					string displayText2 = string.Format(CultureInfo.CurrentUICulture, SPHttpUtility.HtmlEncode(SPResource.GetString("CreateSite_SPOSiteCollection_LearnMoreLink_Text", new object[0])), new object[2]
					{
						string.Format(CultureInfo.InvariantCulture, "<a href=\"https://go.microsoft.com/fwlink/?LinkId={0}\" target='_blank'>", new object[1] { "842778" }),
						"</a>"
					});
					ULS.SendTraceTag(25747873u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WebControls, (ULSTraceLevel)50, "CreateSiteTooltipBar: Registering the script to display the tooltip bar.");
					SPPageContentManager.RegisterStartupScript(Page, typeof(CreateSiteTooltipBar), "CreateSiteTooltipBar", GetStatusBarScript(displayText, displayText2));
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(25747874u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WebControls, (ULSTraceLevel)10, "An exception occured while displaying SPO Site Collection Creation tooltip bar", new object[1] { ex.Message });
		}
	}

	private static string GetStatusBarScript(string displayText1, string displayText2)
	{
		string text = "ExecuteOrDelayUntilScriptLoaded( function() { var sid = addStatus('', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(displayText1 + "<br/>" + displayText2) + "', false, true);";
		text += "setStatusPriColor(sid, 'blue');";
		return text + "}, 'strings.js');";
	}
}
