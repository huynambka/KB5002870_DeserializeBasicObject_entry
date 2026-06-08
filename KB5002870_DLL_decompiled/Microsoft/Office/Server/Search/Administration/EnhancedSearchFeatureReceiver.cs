using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class EnhancedSearchFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1622539u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "ENTER EnhancedSearchFeatureReceiver.FeatureActivated()");
		SPWebApplication featureWebApp = GetFeatureWebApp(properties);
		ULS.SendTraceTag(1622540u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Medium, "EnhancedSearchFeatureReceiver.FeatureActivated() - EnsureVideoQueryRuleProvisioner START");
		PremiumSearchVerticalsUtility.EnsureVideoQueryRuleProvisioner(featureWebApp);
		ULS.SendTraceTag(1622541u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Medium, "EnhancedSearchFeatureReceiver.FeatureActivated() - EnsureVideoQueryRuleProvisioner END");
		ULS.SendTraceTag(1622542u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "EXIT EnhancedSearchFeatureReceiver.FeatureActivated()");
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		ULS.SendTraceTag(1622543u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "ENTER EnhancedSearchFeatureReceiver.FeatureUpgrading()");
		SPWebApplication featureWebApp = GetFeatureWebApp(properties);
		if (string.IsNullOrEmpty(upgradeActionName))
		{
			throw new ArgumentNullException("upgradeActionName");
		}
		if (upgradeActionName.Equals("EnsureVideoQueryRuleProvisioner", StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(1622544u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Medium, "EnhancedSearchFeatureReceiver.FeatureUpgrading() - EnsureVideoQueryRuleProvisioner START");
			PremiumSearchVerticalsUtility.EnsureVideoQueryRuleProvisioner(featureWebApp);
			ULS.SendTraceTag(1622545u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Medium, "EnhancedSearchFeatureReceiver.FeatureUpgrading() - EnsureVideoQueryRuleProvisioner END");
		}
		ULS.SendTraceTag(1622546u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "EXIT EnhancedSearchFeatureReceiver.FeatureUpgrading()");
	}

	private static SPWebApplication GetFeatureWebApp(SPFeatureReceiverProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		if (properties.Feature == null)
		{
			throw new ArgumentNullException("properties.Feature");
		}
		object parent = properties.Feature.Parent;
		SPWebApplication val = (SPWebApplication)((parent is SPWebApplication) ? parent : null);
		if ((SPPersistedObject)null == (SPPersistedObject)(object)val)
		{
			throw new ArgumentNullException("properties.Feature.Parent");
		}
		return val;
	}
}
