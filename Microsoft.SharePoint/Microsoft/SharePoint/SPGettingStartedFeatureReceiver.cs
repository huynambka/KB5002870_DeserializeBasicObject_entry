using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02003323 RID: 13091
	internal sealed class SPGettingStartedFeatureReceiver : SPFeatureReceiver
	{
		// Token: 0x0601EBCC RID: 125900 RVA: 0x00A93A90 File Offset: 0x00A91C90
		public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
		{
			ULS.SendTraceTag(1958917U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SPGettingStartedListUpgradeFeatureReceiver.FeatureUpgrading: begin");
			SPFeature feature = properties.Feature;
			SPWeb spweb = feature.Parent as SPWeb;
			if (spweb == null)
			{
				throw new SPException(SPResource.GetString("FeatureIsNotWebScope", new object[0]));
			}
			if (upgradeActionName.Equals("RemoveListInstance"))
			{
				try
				{
					SPList listByName = spweb.Lists.GetListByName(SPUtility.GetLocalizedString("$Resources:core,GettingStartedListTitle;", "core", spweb.Language), false);
					if (listByName != null)
					{
						listByName.Delete();
					}
				}
				catch (SPException ex)
				{
					ULS.SendTraceTag(1958918U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "SPGettingStartedListUpgradeFeatureReceiver.FeatureUpgrading: Failed to remove the GettingStarted list instance. {0}.", new object[] { ex.Message });
				}
			}
			ULS.SendTraceTag(1958919U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SPGettingStartedListUpgradeFeatureReceiver.FeatureUpgrading: end");
		}
	}
}
