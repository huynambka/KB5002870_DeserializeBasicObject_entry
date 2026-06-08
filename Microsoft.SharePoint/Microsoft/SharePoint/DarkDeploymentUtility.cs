using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.SharePoint
{
	// Token: 0x02000187 RID: 391
	internal class DarkDeploymentUtility
	{
		// Token: 0x06001752 RID: 5970 RVA: 0x001985BB File Offset: 0x001967BB
		internal static bool IsFeatureEnabled(ExpFeatureId featureId, SPWeb web = null)
		{
			return DarkDeploymentUtility.IsFeatureEnabled(featureId, SPContext.Current, web);
		}

		// Token: 0x06001753 RID: 5971 RVA: 0x001985C9 File Offset: 0x001967C9
		internal static bool IsFeatureEnabled(ExpFeatureId featureId, Guid tenantId)
		{
			return DarkDeploymentUtility.IsFeatureEnabled(featureId, SPContext.Current, tenantId);
		}

		// Token: 0x06001754 RID: 5972 RVA: 0x001985D8 File Offset: 0x001967D8
		internal static bool IsFeatureEnabledForSite(ExpFeatureId featureId, SPContext context, SPSite site)
		{
			Guid guid = Guid.Empty;
			if (site != null && site.SiteSubscription != null)
			{
				guid = site.SiteSubscription.Id.Id;
			}
			return DarkDeploymentUtility.IsFeatureEnabled(featureId, context, guid);
		}

		// Token: 0x06001755 RID: 5973 RVA: 0x00198610 File Offset: 0x00196810
		internal static bool IsFeatureEnabled(ExpFeatureId featureId, SPContext context, SPWeb web = null)
		{
			Guid guid = Guid.Empty;
			if (web != null && web.Site != null && web.Site.SiteSubscription != null)
			{
				guid = web.Site.SiteSubscription.Id.Id;
			}
			return DarkDeploymentUtility.IsFeatureEnabled(featureId, context, guid);
		}

		// Token: 0x06001756 RID: 5974 RVA: 0x0019865C File Offset: 0x0019685C
		internal static bool IsFeatureEnabled(ExpFeatureId featureId, SPContext context, Guid tenantId)
		{
			if (context != null)
			{
				return VariantConfiguration.IsExpFeatureToggleEnabled(context, featureId);
			}
			VariantConfigurationSnapshot variantConfigurationSnapshot;
			if (tenantId != Guid.Empty)
			{
				variantConfigurationSnapshot = VariantConfiguration.GetNewSnapshot(VariantConfiguration.GetGlobalContext(), new KeyValuePair<string, string>[]
				{
					new KeyValuePair<string, string>("tenant", tenantId.ToString())
				});
			}
			else
			{
				variantConfigurationSnapshot = VariantConfiguration.GetGlobalSnapshot();
			}
			if (variantConfigurationSnapshot != null)
			{
				IExpFeatureToggle expFeature = variantConfigurationSnapshot.GetExpFeature<IExpFeatureToggle>(featureId, new KeyValuePair<string, string>[0]);
				if (expFeature != null)
				{
					return expFeature.Enabled;
				}
			}
			return false;
		}

		// Token: 0x06001757 RID: 5975 RVA: 0x001986DC File Offset: 0x001968DC
		internal static bool TryGetIsFeatureEnabled(ExpFeatureId featureId, SPContext context, Guid tenantId, out bool isEnabled)
		{
			bool flag = false;
			isEnabled = false;
			try
			{
				isEnabled = DarkDeploymentUtility.IsFeatureEnabled(featureId, context, tenantId);
				flag = true;
			}
			catch
			{
			}
			return flag;
		}

		// Token: 0x06001758 RID: 5976 RVA: 0x00198710 File Offset: 0x00196910
		internal static bool IsFeatureEnabledEx(ExpFeatureId featureId, SPWeb web = null)
		{
			if (SPContext.IsCurrentContextInitialized)
			{
				return DarkDeploymentUtility.IsFeatureEnabled(featureId, SPContext.Current, web);
			}
			return DarkDeploymentUtility.IsFeatureEnabled(featureId, null, web);
		}

		// Token: 0x06001759 RID: 5977 RVA: 0x0019872E File Offset: 0x0019692E
		internal static bool IsFeatureEnabledEx(ExpFeatureId featureId, Guid tenantId)
		{
			if (SPContext.IsCurrentContextInitialized)
			{
				return DarkDeploymentUtility.IsFeatureEnabled(featureId, SPContext.Current, tenantId);
			}
			return DarkDeploymentUtility.IsFeatureEnabled(featureId, null, tenantId);
		}
	}
}
