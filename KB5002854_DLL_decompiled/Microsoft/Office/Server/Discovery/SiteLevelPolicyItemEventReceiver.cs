using System;
using System.Web;
using Microsoft.Office.CompliancePolicy.SharePoint;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Discovery;

internal class SiteLevelPolicyItemEventReceiver : SPItemEventReceiver
{
	public const string ForceDeleteSessionFlagName = "ForceDelete";

	private readonly bool forceDelete;

	public SiteLevelPolicyItemEventReceiver()
	{
		if (HttpContext.Current == null)
		{
			ULS.SendTraceTag(4764550u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "SiteLevelPolicyItemEventReceiver created without current web context, policy deletion will not be forced");
			return;
		}
		if (!HttpContext.Current.Items.Contains("ForceDelete"))
		{
			ULS.SendTraceTag(4764551u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "SiteLevelPolicyItemEventReceiver will not be forced to deletion policy item since flag is not set, item will be successfully deleted only if it has no associations");
			return;
		}
		ULS.SendTraceTag(4764552u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "SiteLevelPolicyItemEventReceiver will be forced to deletion policy item, even if it has associations");
		forceDelete = true;
	}

	public override void ItemDeleting(SPItemEventProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		try
		{
			using SPPolicyStore sPPolicyStore = new SPPolicyStore(properties.Web);
			if (sPPolicyStore.HasPolicyAssociations(properties.ListItemId))
			{
				if (forceDelete)
				{
					ULS.SendTraceTag(4764553u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "SiteLevelPolicyItemEventReceiver.ItemDeleting found that policy itemId:{0} has associations, but deletion is not prevented since it foced by flag", properties.ListItemId);
					return;
				}
				ULS.SendTraceTag(4764554u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "SiteLevelPolicyItemEventReceiver.ItemDeleting canceled policy itemId:{0} deletion", properties.ListItemId);
				((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
				((SPEventPropertiesBase)properties).ErrorMessage = Utility.GetResourceString(PolicyResourceManager.Ids.SiteLevelPolicy_PolicyCenterItemDeletingFailed);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4764555u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Error during SiteLevelPolicyItemEventReceiver ItemDeleting: {0}", ex);
			throw;
		}
	}
}
