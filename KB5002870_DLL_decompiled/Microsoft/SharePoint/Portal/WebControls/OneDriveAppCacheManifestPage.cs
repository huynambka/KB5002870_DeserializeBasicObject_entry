using System;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.ApplicationPages;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Portal.UserProfiles;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class OneDriveAppCacheManifestPage : AppCacheManifestPage
{
	protected override void RenderManifest(HtmlTextWriter writer)
	{
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OneDriveAspxRedirect))
		{
			if (!string.Equals(SPContext.Current.Web.WebTemplate, "SPSPERS", StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(17334545u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "OneDriveAppCacheManifestPage should only be rendered under a personal site. Return 404 for manifest request to force any unexpected appCache entries to be cleared.");
				((AppCacheManifestPage)this).Send404(HttpContext.Current);
				return;
			}
			string text = string.Empty;
			if (SPContext.Current.Web != null)
			{
				text = MySiteDocumentLibraryUtil.GetMySiteDocumentLibraryFullUrl(SPContext.Current.Web);
			}
			writer.Write("# OneDriveRedirectUrl=" + (string.IsNullOrEmpty(text) ? "null" : text) + "\n");
		}
		if (SPContext.Current != null && SPContext.Current.Web != null)
		{
			AppCacheManifestPage.RenderODBListSettingsForManifest((TextWriter)writer, SPContext.Current.Web);
		}
		((AppCacheManifestPage)this).RenderManifest(writer);
	}
}
