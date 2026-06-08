using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020019E8 RID: 6632
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class DefaultSPGroupsSiteMasterFeatureReceiver : SPFeatureReceiver
	{
		// Token: 0x06010B7C RID: 68476 RVA: 0x00676DC8 File Offset: 0x00674FC8
		public override void FeatureActivated(SPFeatureReceiverProperties receiverProperties)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("DefaultSPGroupsSiteMasterFeatureActivation", TaggingUtilities.ReserveTag(34628354U), TaggingUtilities.ReserveTag(34628355U), TaggingUtilities.ReserveTag(34628356U), SPComponentId.STS, SPFeatureId.STS_SPSite, SPOperationId.STS_SPSite_DefaultSPGroupsSiteMasterFeatureActivation, SPLogType.Engagement, null))
			{
				SPUtility.CheckForNull(receiverProperties, "receiverProperties");
				SPUtility.CheckForNull(receiverProperties.Feature, "receiverProperties.Feature");
				SPUtility.CheckForNull(receiverProperties.Feature.Parent, "receiverProperties.Feature.Parent");
				try
				{
					SPWeb spweb = (SPWeb)receiverProperties.Feature.Parent;
					if (spweb.IsRootWeb)
					{
						spweb.CreateDefaultAssociatedGroups(null, null, SPUtility.GetLocalizedString("$Resources:core,defaultAssociatedGroupName", null, spweb.Language), false);
					}
					spreliabilityMonitor.Success(null);
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(34628357U), ex, null);
					ULS.SendTraceTag(34628358U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "DefaultSPGroupsSiteMaster feature activation failed. Exception: {0}.", new object[] { ex.ToString() });
					throw;
				}
			}
		}
	}
}
