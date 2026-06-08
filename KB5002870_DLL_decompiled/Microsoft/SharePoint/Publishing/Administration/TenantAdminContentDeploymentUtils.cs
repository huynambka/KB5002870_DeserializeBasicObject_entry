using System;
using System.Globalization;

namespace Microsoft.SharePoint.Publishing.Administration;

internal static class TenantAdminContentDeploymentUtils
{
	private const string EnabledForContentDeploymentKey = "EnabledForCD";

	internal const string Separator = ";";

	internal static readonly Guid TenantAdminLinksFeatureGuid = new Guid("98311581-29C5-40E8-9347-BD5732F0CB3E");

	internal static bool IsContentDeploymentEnabled(ContentDeploymentPath path)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		bool result = false;
		if (path != null && !string.IsNullOrEmpty(path.SourceSiteUrl))
		{
			SPSite val = new SPSite(path.SourceSiteUrl);
			try
			{
				SPServiceContext context = SPServiceContext.GetContext(val);
				result = IsContentDeploymentEnabledForSite(val, GetSitesWithEnabledContentDeployment(context));
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		return result;
	}

	internal static void SetSitesWithEnabledContentDeployment(SPSiteSubscription subscription, string sites)
	{
		if (subscription == null)
		{
			return;
		}
		SPSiteSubscriptionSettingsManager local = SPSiteSubscriptionSettingsManager.Local;
		if (local != null)
		{
			if (sites == null)
			{
				sites = string.Empty;
			}
			SPSiteSubscriptionPropertyCollection properties = local.GetProperties(subscription);
			properties.SetValue("EnabledForCD", sites);
			((SPSiteSubscriptionSettingsObject)properties).Update();
		}
	}

	internal static string GetSitesWithEnabledContentDeployment(SPServiceContext serviceContext)
	{
		string empty = string.Empty;
		if (serviceContext != (SPServiceContext)null && SPSiteSubscriptionIdentifier.op_Implicit(serviceContext.SiteSubscriptionId) != Guid.Empty)
		{
			SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(serviceContext);
			if (settings.TryGetProperty("EnabledForCD", ref empty))
			{
				if (empty == null)
				{
					empty = string.Empty;
				}
			}
			else
			{
				empty = string.Empty;
			}
		}
		return empty;
	}

	internal static bool IsContentDeploymentEnabledForSite(SPSite site, string sites)
	{
		if (site != null && sites != null)
		{
			return sites.Contains(GetSiteId(site));
		}
		return false;
	}

	internal static string GetSiteId(SPSite site)
	{
		if (site == null)
		{
			return string.Empty;
		}
		return site.ID.ToString("D", CultureInfo.InvariantCulture);
	}
}
