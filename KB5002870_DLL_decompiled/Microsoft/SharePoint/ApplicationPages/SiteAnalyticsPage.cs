using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class SiteAnalyticsPage : LayoutsPageBase
{
	private static Guid s_guidSiteAnalyticsProofTokens = new Guid("{E5286391-DD1E-4F76-88F2-1837A842CB12}");

	protected override bool ShouldClientRender(out string manifestName, out string scenarioName)
	{
		manifestName = "SiteHub";
		scenarioName = "SiteAnalytics";
		return true;
	}

	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
	}

	protected override void Render(HtmlTextWriter writer)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected O, but got Unknown
		((UnsecuredLayoutsPageBase)this).Render(writer);
		if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SiteAnalyticsUseHashedProofToken) || SPKillSwitch.IsActivated(s_guidSiteAnalyticsProofTokens, "7/26/2017", "Inject experimental Vroom proof tokens on site analytics page") || SPContext.Current == null || SPContext.Current.Web == null)
		{
			return;
		}
		SPMonitoredScope val = new SPMonitoredScope("RenderSiteAnalyticsProofToken", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			DateTime dateTime = DateTime.UtcNow.AddHours(6.0);
			string text = string.Empty;
			SPWeb web = SPContext.Current.Web;
			Uri uri = new Uri(web.Url);
			string leftPart = uri.GetLeftPart(UriPartial.Authority);
			ULS.SendTraceTag(24388757u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "Obtaining proof token for web URL at '{0}'", new object[1] { leftPart });
			try
			{
				SPSite val2 = new SPSite(leftPart);
				try
				{
					SPWeb rootWeb = val2.RootWeb;
					text = ProofTokenUtility.GetHashedProofToken(rootWeb, new Uri(rootWeb.Url), dateTime, false, false, false);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24388758u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "Site analytics page failed to get proof token for root signing web. '{0}'", new object[1] { ex.ToString() });
			}
			string value = string.Format(CultureInfo.InvariantCulture, "_siteAnalyticsAccessToken='{0}'; if(typeof(define)=='function'){{define('SiteAnalyticsAccessToken',[],function(){{return _siteAnalyticsAccessToken;}});}}", new object[1] { SPHttpUtility.EcmaScriptStringLiteralEncode(text) });
			writer.AddAttribute("type", "text/javascript");
			if (!SPKillSwitch.IsActivated(CSPHelpers.SPFXCSPKillSwitch, "2018/04/02", "SPFX CSP"))
			{
				CSPHelpers.AddCSPNonceAttribute(writer);
			}
			else
			{
				string value2 = SPThreadContext.Items[DeltaPage.s_CSPKey] as string;
				if (!string.IsNullOrEmpty(value2))
				{
					writer.AddAttribute("nonce", value2);
				}
			}
			writer.RenderBeginTag("script");
			writer.Write(value);
			writer.RenderEndTag();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
