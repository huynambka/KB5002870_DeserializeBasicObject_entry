using System;
using System.Globalization;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.ApplicationPages;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

public class HybridTooltipBar : WebControl
{
	private const string DOWNLOAD_LINK_ANCHOR = "<a href=\"{0}\">";

	private const string HYBRID_DOWNLOAD_CLICKONCE_INSTALLER = "https://go.microsoft.com/fwlink/?linkid=867177";

	private const string HYBRID_DOWNLOAD_STANDALONE_INSTALLER = "https://go.microsoft.com/fwlink/?linkid=867176";

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		try
		{
			if (CentralAdminCommon.IsHybridPrerequisitesMet() && !CentralAdminCommon.IsHybridConfigured())
			{
				HttpContext current = HttpContext.Current;
				string text = "https://go.microsoft.com/fwlink/?linkid=867176";
				if (current != null && current.Request != null && !string.IsNullOrEmpty(current.Request.UserAgent) && (current.Request.UserAgent.Contains("Edge") || current.Request.UserAgent.Contains("Trident")))
				{
					text = "https://go.microsoft.com/fwlink/?linkid=867177";
				}
				string displayText = string.Format(CultureInfo.InvariantCulture, SPHttpUtility.HtmlEncode(AdminUtil.GetResource("CentralAdmin_Hybrid_Text")), new object[2]
				{
					string.Format(CultureInfo.InvariantCulture, "<a href=\"{0}\">", new object[1] { text }),
					"</a>"
				});
				SPPageContentManager.RegisterStartupScript(Page, typeof(HybridTooltipBar), "HybridTooltipBar", GetStatusBarScript(displayText));
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(35456217u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "An exception occured while registering the tooltip bar script: {0}", new object[1] { ex.Message });
		}
	}

	private static string GetStatusBarScript(string displayText)
	{
		string text = "ExecuteOrDelayUntilScriptLoaded(function() { var sid = addHybridTooltipDiv('', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(displayText) + "', 'green', false, true);";
		return text + "}, 'strings.js');";
	}
}
