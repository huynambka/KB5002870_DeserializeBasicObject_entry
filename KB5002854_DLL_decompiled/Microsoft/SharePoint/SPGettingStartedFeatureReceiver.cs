using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal sealed class SPGettingStartedFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		ULS.SendTraceTag(1958917u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SPGettingStartedListUpgradeFeatureReceiver.FeatureUpgrading: begin");
		SPFeature feature = properties.Feature;
		if (!(feature.Parent is SPWeb sPWeb))
		{
			throw new SPException(SPResource.GetString("FeatureIsNotWebScope"));
		}
		if (upgradeActionName.Equals("RemoveListInstance"))
		{
			try
			{
				sPWeb.Lists.GetListByName(SPUtility.GetLocalizedString("$Resources:core,GettingStartedListTitle;", "core", sPWeb.Language), bThrowException: false)?.Delete();
			}
			catch (SPException ex)
			{
				ULS.SendTraceTag(1958918u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "SPGettingStartedListUpgradeFeatureReceiver.FeatureUpgrading: Failed to remove the GettingStarted list instance. {0}.", ex.Message);
			}
		}
		ULS.SendTraceTag(1958919u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SPGettingStartedListUpgradeFeatureReceiver.FeatureUpgrading: end");
	}
}
