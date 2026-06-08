using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.ApplicationPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class MDSStartAppCacheManifestPage : AppCacheManifestPage
{
	private static string[] cachedFiles = new string[4] { "init.js", "blank.js", "start.js", "core.js" };

	private static string[] cachedLocalizableFiles = new string[1] { "initstrings.js" };

	protected override void RenderManifest(HtmlTextWriter writer)
	{
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OneDriveAppCacheVersionWithoutRPR))
		{
			writer.Write("#16.0.10417");
		}
		else
		{
			writer.Write("#16.0.10417.20128");
		}
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OneDriveAppCacheToken))
		{
			string appCacheToken = SPUtility.AppCacheToken;
			if (!string.IsNullOrEmpty(appCacheToken))
			{
				writer.Write(string.Format(CultureInfo.InvariantCulture, "\n#AppCacheToken:[{0}]", new object[1] { appCacheToken }));
			}
		}
		if (SPContext.Current != null)
		{
			writer.Write("\n#");
			writer.Write(VariantConfiguration.GetDefaultSnapshot(SPContext.Current).ClientSnippet);
			HttpCookie httpCookie = HttpContext.Current.Request.Cookies[XsltListViewWebPart.ShowRibbonCookieName];
			if (httpCookie != null)
			{
				writer.Write("\n#ShowRibbon:");
				writer.Write(httpCookie.Value);
			}
		}
		OutputCachedFiles(writer, cachedFiles, localizable: false);
		OutputCachedFiles(writer, cachedLocalizableFiles, localizable: true);
	}

	private void OutputCachedFiles(HtmlTextWriter writer, string[] fileNames, bool localizable)
	{
		if (fileNames != null && writer != null)
		{
			foreach (string text in fileNames)
			{
				writer.Write("\n" + ScriptLink.GetScriptUrl(Page, text, localizable));
			}
		}
	}
}
