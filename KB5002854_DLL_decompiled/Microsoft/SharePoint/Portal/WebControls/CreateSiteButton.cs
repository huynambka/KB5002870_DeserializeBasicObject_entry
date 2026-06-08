using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Portal.SiteAdmin;
using Microsoft.SharePoint.Portal.SiteDirectory;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class CreateSiteButton : SPLinkButton
{
	private string GetHrefString()
	{
		bool allowSiteCollectionCreation = false;
		bool enforceListingForSite = false;
		SiteDirectoryEntryRequirements siteDirectoryEntryRequiements = SiteDirectoryEntryRequirements.SiteDirectoryCatsOptional;
		string currentWebServerRelativeUrl = string.Empty;
		SiteDirectoryUtil.GetCreateSiteLinkInformation(out currentWebServerRelativeUrl, out allowSiteCollectionCreation, out enforceListingForSite, out siteDirectoryEntryRequiements);
		string empty = string.Empty;
		if (allowSiteCollectionCreation)
		{
			StringBuilder stringBuilder = new StringBuilder("/_layouts/scsignup.aspx");
			if (!string.IsNullOrEmpty(currentWebServerRelativeUrl))
			{
				SPSite contextSite = SPControl.GetContextSite(HttpContext.Current);
				string text = string.Empty;
				if (contextSite != null)
				{
					text = contextSite.MakeFullUrl(currentWebServerRelativeUrl);
				}
				if (!string.IsNullOrEmpty(text))
				{
					stringBuilder.Append("?SiteDirectory=");
					stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(text));
					stringBuilder.Append("&EnforceListing=");
					stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(Convert.ToString(enforceListingForSite, CultureInfo.InvariantCulture)));
					if (enforceListingForSite)
					{
						int num = (int)siteDirectoryEntryRequiements;
						stringBuilder.Append("&EntryReq=");
						stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(Convert.ToString(num, CultureInfo.InvariantCulture)));
					}
				}
			}
			return stringBuilder.ToString();
		}
		return UrlUtility.EnsureTrailingSlash(currentWebServerRelativeUrl) + "_layouts/newsbweb.aspx";
	}

	protected override void OnInit(EventArgs e)
	{
		if (((SPLinkButton)this).InDesign)
		{
			((SPLinkButton)this).NavigateUrl = GetHrefString();
			((SPLinkButton)this).Text = StringResourceManager.GetString((LocStringId)3946);
		}
		((Control)this).OnInit(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		if (!((SPLinkButton)this).InDesign && ((Control)(object)this).Visible)
		{
			((SPLinkButton)this).NavigateUrl = GetHrefString();
			((SPLinkButton)this).Text = StringResourceManager.GetString((LocStringId)3946);
		}
		((SPLinkButton)this).OnPreRender(e);
	}
}
