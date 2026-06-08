using System;
using System.Globalization;
using Microsoft.Office.CompliancePolicy.SharePoint;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.SharePoint;

namespace Microsoft.Office.RecordsManagement.Preservation;

public class TenantHoldFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		((SPFeatureReceiver)this).FeatureActivated(properties);
		SPFeature feature = properties.Feature;
		object parent = feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		SPWeb rootWeb = val.RootWeb;
		if (val == null)
		{
			throw new InvalidOperationException();
		}
		if (!SPComplianceUtility.IsGlobalHoldFlightEnabled(val))
		{
			return;
		}
		SPSiteSubscription siteSubscription = val.SiteSubscription;
		if (siteSubscription != null)
		{
			TenantHoldSettings tenantHoldSettings = new TenantHoldSettings(siteSubscription);
			if (tenantHoldSettings.HasHold(val))
			{
				TenantHoldSettings.EnsureTenantHoldEventReceivers(val, forTags: false, force: true);
			}
			else if (rootWeb.WebTemplateId == 21 && Utility.TenantTagPolicyEnabled(rootWeb))
			{
				TenantHoldSettings.EnsureTenantHoldEventReceivers(val, forTags: true, force: true);
			}
		}
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		((SPFeatureReceiver)this).FeatureDeactivating(properties);
		SPFeature feature = properties.Feature;
		object parent = feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		SPWeb rootWeb = val.RootWeb;
		if (val == null)
		{
			throw new InvalidOperationException();
		}
		if (!SPComplianceUtility.IsGlobalHoldFlightEnabled(val))
		{
			return;
		}
		SPSiteSubscription siteSubscription = val.SiteSubscription;
		if (siteSubscription != null)
		{
			TenantHoldSettings tenantHoldSettings = new TenantHoldSettings(siteSubscription);
			if (tenantHoldSettings.HasHold(val))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Feature deactivation in site {0} has failed. There are tenant holds in tenant {1}", new object[2] { val.Url, siteSubscription.Id }));
			}
			if (rootWeb.WebTemplateId == 21 && Utility.TenantTagPolicyEnabled(rootWeb))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Feature deactivation in site {0} has failed. There is a tenant tag policy enabled on this site", new object[1] { val.Url }));
			}
		}
		TenantHoldSettings.UnregisterTenantHoldEventReceivers(val);
	}
}
