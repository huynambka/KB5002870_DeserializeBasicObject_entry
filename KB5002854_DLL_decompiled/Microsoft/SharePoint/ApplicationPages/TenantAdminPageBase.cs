using System;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class TenantAdminPageBase : LayoutsPageBase
{
	protected override void OnLoad(EventArgs e)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Invalid comparison between I4 and Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		((LayoutsPageBase)this).OnLoad(e);
		SPContext current = SPContext.Current;
		if (current == null)
		{
			throw new InvalidOperationException();
		}
		if (current.SiteSubscription == null)
		{
			throw new SPException(SPResource.GetString("TenantAdminNoSiteSubscription", new object[0]));
		}
		if (1 != (int)current.Site.AdministrationSiteType)
		{
			throw new SPException(SPResource.GetString("NonTenantAdministrationSite", new object[0]));
		}
		if (SPUtility.IsUserAnonymous)
		{
			SPUtility.SendAccessDeniedHeader((Exception)new UnauthorizedAccessException(SPResource.GetString("TenantAdminAnonUsersAreNotAllowed", new object[0])));
		}
	}

	protected void RedirectToErrorPage(string errorMessage)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		throw new SPException(errorMessage);
	}

	internal void ValidateTargetSite(SPSite site)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		if (site == null || SPContext.Current.SiteSubscription.Id != site.SiteSubscription.Id)
		{
			throw new SPException(SPResource.GetString("TenantAdmin_Dialogs_NoMatchingSite", new object[0]));
		}
		if (site.ID == SPContext.Current.Site.ID)
		{
			throw new SPException(SPResource.GetString("TenantAdmin_Dialogs_TargettingCurrentSite", new object[0]));
		}
	}

	internal string ParseSiteUrl(string siteUrl)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		string text = SPEncode.UrlEncodeAsUrl(siteUrl, true, true);
		if (!string.IsNullOrEmpty(text) && !Uri.IsWellFormedUriString(text, UriKind.Absolute))
		{
			throw new SPException(SPResource.GetString("TenantAdmin_Dialogs_InvalidURL", new object[0]));
		}
		return text;
	}

	internal bool TryParseSiteUrl(string inputSiteUrl, out string parsedSiteUrl)
	{
		bool result = false;
		string text = SPEncode.UrlEncodeAsUrl(inputSiteUrl, true);
		parsedSiteUrl = null;
		if (!string.IsNullOrEmpty(text) && Uri.IsWellFormedUriString(text, UriKind.Absolute))
		{
			result = true;
			parsedSiteUrl = text;
		}
		return result;
	}
}
