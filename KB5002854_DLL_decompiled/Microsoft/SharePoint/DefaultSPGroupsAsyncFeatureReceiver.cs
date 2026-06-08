using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class DefaultSPGroupsAsyncFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties receiverProperties)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DefaultSPGroupsAsyncFeatureActivation", TaggingUtilities.ReserveTag(34628321u), TaggingUtilities.ReserveTag(34628322u), TaggingUtilities.ReserveTag(34628323u), SPComponentId.STS, SPFeatureId.STS_SPSite, SPOperationId.STS_SPSite_DefaultSPGroupsAsyncFeatureActivation);
		SPUtility.CheckForNull(receiverProperties, "receiverProperties");
		SPUtility.CheckForNull(receiverProperties.Feature, "receiverProperties.Feature");
		SPUtility.CheckForNull(receiverProperties.Feature.Parent, "receiverProperties.Feature.Parent");
		SPWeb sPWeb = null;
		try
		{
			sPWeb = (SPWeb)receiverProperties.Feature.Parent;
			if (sPWeb.IsRootWeb)
			{
				sPWeb.RenameDefaultAssociatedGroups(null);
				sPWeb.AssociatedOwnerGroup.AddUser(sPWeb.Site.Owner);
			}
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(34628352u), ex);
			ULS.SendTraceTag(34628353u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "DefaultSPGroupsAsync feature activation failed. Exception: {0}.", ex.ToString());
			throw;
		}
	}
}
