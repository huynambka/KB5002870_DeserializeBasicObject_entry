using System;
using Microsoft.Office.CompliancePolicy.SharePoint;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Discovery;

internal class SiteRetentionAdminFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		if (properties != null && properties.Feature != null)
		{
			SPSite val = (SPSite)properties.Feature.Parent;
			if (!SPComplianceUtility.IsSiteLevelPolicyFlightEnabled(val))
			{
				throw new InvalidOperationException("Cannot activate feature: SiteLevelPolicyFlight is not enabled");
			}
			if (SPComplianceUtility.GetPolicyCenterUrl(val.RootWeb) == null)
			{
				throw new InvalidOperationException("Cannot activate feature: Policy center not found for: " + val.Url);
			}
		}
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
	}
}
