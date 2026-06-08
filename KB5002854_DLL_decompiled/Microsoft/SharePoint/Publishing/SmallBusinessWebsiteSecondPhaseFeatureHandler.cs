using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SmallBusinessWebsiteSecondPhaseFeatureHandler : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(4466511u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "SmallBusinessWebsiteSecondPhase Feature activation event handled.");
		try
		{
			SmallBusinessWebsiteFeatureActions actions = new SmallBusinessWebsiteFeatureActions();
			actions.ExecuteActions(properties, enableTaxonomyActions: true, delegate
			{
				actions.DeleteWebParts();
				actions.DeleteExistingTerms();
				actions.CreatePages();
				actions.UpdateBlogToPublishing();
			});
			ULS.SendTraceTag(4466512u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "SmallBusinessWebsiteSecondPhase Feature activation completed successfully.");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4466513u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "SmallBusinessWebsiteSecondPhase Feature activation failed. Exception: {0}.", ex.ToString());
			throw;
		}
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
	}
}
