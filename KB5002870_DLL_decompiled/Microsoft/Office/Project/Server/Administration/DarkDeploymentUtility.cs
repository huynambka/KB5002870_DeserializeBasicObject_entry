using System;
using System.Collections.Generic;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.Office.Project.Server.Administration;

internal class DarkDeploymentUtility
{
	internal static bool IsFeatureEnabled(ExpFeatureId featureId, SPWeb web = null)
	{
		return IsFeatureEnabled(featureId, SPContext.Current, web);
	}

	internal static bool IsFeatureEnabled(ExpFeatureId featureId, Guid tenantId)
	{
		return IsFeatureEnabled(featureId, SPContext.Current, tenantId);
	}

	internal static bool IsFeatureEnabledForSite(ExpFeatureId featureId, SPContext context, SPSite site)
	{
		Guid tenantId = Guid.Empty;
		if (site != null && site.SiteSubscription != null)
		{
			tenantId = site.SiteSubscription.Id.Id;
		}
		return IsFeatureEnabled(featureId, context, tenantId);
	}

	internal static bool IsFeatureEnabled(ExpFeatureId featureId, SPContext context, SPWeb web = null)
	{
		Guid tenantId = Guid.Empty;
		if (web != null && web.Site != null && web.Site.SiteSubscription != null)
		{
			tenantId = web.Site.SiteSubscription.Id.Id;
		}
		return IsFeatureEnabled(featureId, context, tenantId);
	}

	internal static bool IsFeatureEnabled(ExpFeatureId featureId, SPContext context, Guid tenantId)
	{
		if (context != null)
		{
			return VariantConfiguration.IsExpFeatureToggleEnabled(context, featureId);
		}
		VariantConfigurationSnapshot val = ((!(tenantId != Guid.Empty)) ? VariantConfiguration.GetGlobalSnapshot() : VariantConfiguration.GetNewSnapshot(VariantConfiguration.GetGlobalContext(), new KeyValuePair<string, string>[1]
		{
			new KeyValuePair<string, string>("tenant", tenantId.ToString())
		}));
		if (val != null)
		{
			IExpFeatureToggle expFeature = val.GetExpFeature<IExpFeatureToggle>(featureId, new KeyValuePair<string, string>[0]);
			if (expFeature != null)
			{
				return expFeature.Enabled;
			}
		}
		return false;
	}

	internal static bool TryGetIsFeatureEnabled(ExpFeatureId featureId, SPContext context, Guid tenantId, out bool isEnabled)
	{
		bool result = false;
		isEnabled = false;
		try
		{
			isEnabled = IsFeatureEnabled(featureId, context, tenantId);
			result = true;
		}
		catch
		{
		}
		return result;
	}

	internal static bool IsFeatureEnabledEx(ExpFeatureId featureId, SPWeb web = null)
	{
		if (SPContext.IsCurrentContextInitialized)
		{
			return IsFeatureEnabled(featureId, SPContext.Current, web);
		}
		return IsFeatureEnabled(featureId, null, web);
	}

	internal static bool IsFeatureEnabledEx(ExpFeatureId featureId, Guid tenantId)
	{
		if (SPContext.IsCurrentContextInitialized)
		{
			return IsFeatureEnabled(featureId, SPContext.Current, tenantId);
		}
		return IsFeatureEnabled(featureId, null, tenantId);
	}
}
