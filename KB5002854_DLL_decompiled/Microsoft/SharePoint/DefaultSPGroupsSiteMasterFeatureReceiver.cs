using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class DefaultSPGroupsSiteMasterFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties receiverProperties)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DefaultSPGroupsSiteMasterFeatureActivation", TaggingUtilities.ReserveTag(34628354u), TaggingUtilities.ReserveTag(34628355u), TaggingUtilities.ReserveTag(34628356u), SPComponentId.STS, SPFeatureId.STS_SPSite, SPOperationId.STS_SPSite_DefaultSPGroupsSiteMasterFeatureActivation);
		SPUtility.CheckForNull(receiverProperties, "receiverProperties");
		SPUtility.CheckForNull(receiverProperties.Feature, "receiverProperties.Feature");
		SPUtility.CheckForNull(receiverProperties.Feature.Parent, "receiverProperties.Feature.Parent");
		SPWeb sPWeb = null;
		try
		{
			sPWeb = (SPWeb)receiverProperties.Feature.Parent;
			if (sPWeb.IsRootWeb)
			{
				sPWeb.CreateDefaultAssociatedGroups(null, null, SPUtility.GetLocalizedString("$Resources:core,defaultAssociatedGroupName", null, sPWeb.Language), currentUserIsBackupOwner: false);
			}
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(34628357u), ex);
			ULS.SendTraceTag(34628358u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "DefaultSPGroupsSiteMaster feature activation failed. Exception: {0}.", ex.ToString());
			throw;
		}
	}
}
