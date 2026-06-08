using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class SearchTemplatesFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1951836u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchTemplatesFeatureReceiver FeatureActivating: start");
		SPSite siteFromFeatureProperties = SearchTemplatesUtility.GetSiteFromFeatureProperties(properties);
		SearchTemplatesRenditionsUtility.ProvisionImageRenditions(siteFromFeatureProperties, remove: false);
		ULS.SendTraceTag(1951837u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchTemplatesFeatureReceiver FeatureActivating: end");
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		if (string.IsNullOrEmpty(upgradeActionName))
		{
			throw new ArgumentNullException("upgradeActionName");
		}
		ULS.SendTraceTag(1951840u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchTemplatesFeatureReceiver FeatureUpgrading: start for {0}", upgradeActionName);
		try
		{
			if (string.Equals(upgradeActionName, "ProvisionImageRenditions", StringComparison.Ordinal))
			{
				SPSite siteFromFeatureProperties = SearchTemplatesUtility.GetSiteFromFeatureProperties(properties);
				SearchTemplatesRenditionsUtility.ProvisionImageRenditions(siteFromFeatureProperties, remove: false);
			}
			else if (string.Equals(upgradeActionName, "UpdateImageRenditionForVideo", StringComparison.Ordinal))
			{
				SPSite siteFromFeatureProperties2 = SearchTemplatesUtility.GetSiteFromFeatureProperties(properties);
				SearchTemplatesRenditionsUtility.UpdateImageRenditionForVideo(siteFromFeatureProperties2);
			}
			else if (string.Equals(upgradeActionName, "SyncTemplates", StringComparison.Ordinal))
			{
				SearchTemplatesUtility.ReprovisionDisplayTemplateFilesForFeature(properties, parameters, removeOnlyIfGhosted: true);
			}
			else
			{
				ULS.SendTraceTag(1951841u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "SearchTemplatesFeatureReceiver FeatureUpgrading: no action found matching {0}", upgradeActionName);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1951842u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "SearchTemplatesFeatureReceiver FeatureUpgrading: failed for {0} with: {1}-{2}", upgradeActionName, ex.GetType(), ex.StackTrace);
		}
		ULS.SendTraceTag(1951843u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchTemplatesFeatureReceiver FeatureUpgrading: end for {0}", upgradeActionName);
	}
}
