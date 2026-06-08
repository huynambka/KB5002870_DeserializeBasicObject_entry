using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200331E RID: 13086
	internal sealed class DocumentLibraryInstanceFeatureReceiver : SPFeatureReceiver
	{
		// Token: 0x0601EBA1 RID: 125857 RVA: 0x00A90134 File Offset: 0x00A8E334
		public override void FeatureActivated(SPFeatureReceiverProperties properties)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("DocumentLibraryInstanceFeatureReceiver.FeatureActivated", TaggingUtilities.ReserveTag(20059349U), TaggingUtilities.ReserveTag(20059350U), TaggingUtilities.ReserveTag(20059351U), SPLogType.Engagement, null))
			{
				SPWeb spweb = properties.Feature.Parent as SPWeb;
				if (spweb == null)
				{
					SPException ex = new SPException(SPResource.GetString("FeatureIsNotWebScope", new object[0]));
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20059352U), ex, null);
					throw ex;
				}
				SPList sharedDocumentsList = SPUtility.GetSharedDocumentsList(spweb);
				sharedDocumentsList.OnQuickLaunch = true;
				sharedDocumentsList.Update();
				spreliabilityMonitor.Success(null);
			}
		}
	}
}
