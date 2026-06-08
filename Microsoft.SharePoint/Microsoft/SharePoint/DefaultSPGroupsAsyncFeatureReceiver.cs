using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020019E7 RID: 6631
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class DefaultSPGroupsAsyncFeatureReceiver : SPFeatureReceiver
	{
		// Token: 0x06010B7A RID: 68474 RVA: 0x00676C98 File Offset: 0x00674E98
		public override void FeatureActivated(SPFeatureReceiverProperties receiverProperties)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("DefaultSPGroupsAsyncFeatureActivation", TaggingUtilities.ReserveTag(34628321U), TaggingUtilities.ReserveTag(34628322U), TaggingUtilities.ReserveTag(34628323U), SPComponentId.STS, SPFeatureId.STS_SPSite, SPOperationId.STS_SPSite_DefaultSPGroupsAsyncFeatureActivation, SPLogType.Engagement, null))
			{
				SPUtility.CheckForNull(receiverProperties, "receiverProperties");
				SPUtility.CheckForNull(receiverProperties.Feature, "receiverProperties.Feature");
				SPUtility.CheckForNull(receiverProperties.Feature.Parent, "receiverProperties.Feature.Parent");
				try
				{
					SPWeb spweb = (SPWeb)receiverProperties.Feature.Parent;
					if (spweb.IsRootWeb)
					{
						spweb.RenameDefaultAssociatedGroups(null);
						spweb.AssociatedOwnerGroup.AddUser(spweb.Site.Owner);
					}
					spreliabilityMonitor.Success(null);
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(34628352U), ex, null);
					ULS.SendTraceTag(34628353U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "DefaultSPGroupsAsync feature activation failed. Exception: {0}.", new object[] { ex.ToString() });
					throw;
				}
			}
		}
	}
}
