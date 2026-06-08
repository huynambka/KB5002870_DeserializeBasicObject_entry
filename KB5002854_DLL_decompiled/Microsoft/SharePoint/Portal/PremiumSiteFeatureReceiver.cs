using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Portal;

internal sealed class PremiumSiteFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties receiverProperties)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull((object)receiverProperties, "receiverProperties");
		CommonUtilities.ConfirmNotNull((object)receiverProperties.Feature, "receiverProperties.Feature");
		SPSite currentSite = default(SPSite);
		ref SPSite reference = ref currentSite;
		object parent = receiverProperties.Feature.Parent;
		reference = (SPSite)((parent is SPSite) ? parent : null);
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			ActivateSearchDrivenContentIfApplicable(currentSite);
		});
	}

	private static void ActivateSearchDrivenContentIfApplicable(SPSite site)
	{
		CommonUtilities.ConfirmNotNull((object)site, "site");
		ULS.SendTraceTag(1974611u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Medium, "Try activating SearchDrivenContent Feature on Site at '{0}'.", site.Url);
		try
		{
			if (site != null && (SPPersistedObject)(object)site.WebApplication != (SPPersistedObject)null && (SPPersistedObject)(object)((SPPersistedObject)site.WebApplication).Farm != (SPPersistedObject)null && (SPPersistedObject)(object)((SPPersistedObject)site.WebApplication).Farm.FeatureDefinitions[SearchFeatureIds.SearchDrivenContent] != (SPPersistedObject)null)
			{
				try
				{
					CommonUtilities.ActivateFeature(site.Features, SearchFeatureIds.SearchDrivenContent, "search");
					ULS.SendTraceTag(1974612u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Medium, "SearchDrivenContent Feature activated on Site at '{0}'.", site.Url);
					return;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1974613u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Unexpected, "PremiumSite could not activate SearchDrivenContent.  Site {0}, Error was {1}.", site.ID, ex.Message);
					return;
				}
			}
			ULS.SendTraceTag(1974614u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Verbose, "PremiumSite could not activate SearchDrivenContent. FeatureDefinition not on the farm.");
		}
		catch (UnauthorizedAccessException)
		{
			ULS.SendTraceTag(1974615u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "PremiumSite Feature unable to activate SearchDrivenContent. The web application was inaccessible.");
		}
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties receiverProperties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull((object)receiverProperties, "receiverProperties");
		if (string.Equals(upgradeActionName, "V14ToV15Upgrade", StringComparison.Ordinal))
		{
			ULS.SendTraceTag(2160464u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Verbose, "Begin V14 to V15 upgrade for Premium site feature");
			SPSite currentSite = default(SPSite);
			ref SPSite reference = ref currentSite;
			object parent = receiverProperties.Feature.Parent;
			reference = (SPSite)((parent is SPSite) ? parent : null);
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				ActivateSearchDrivenContentIfApplicable(currentSite);
			});
			ULS.SendTraceTag(2160465u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Verbose, "End V14 to V15 upgrade for Premium site feature");
		}
	}
}
