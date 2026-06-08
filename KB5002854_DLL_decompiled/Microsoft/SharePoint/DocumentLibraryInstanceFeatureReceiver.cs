using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal sealed class DocumentLibraryInstanceFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DocumentLibraryInstanceFeatureReceiver.FeatureActivated", TaggingUtilities.ReserveTag(20059349u), TaggingUtilities.ReserveTag(20059350u), TaggingUtilities.ReserveTag(20059351u));
		if (!(properties.Feature.Parent is SPWeb web))
		{
			SPException ex = new SPException(SPResource.GetString("FeatureIsNotWebScope"));
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20059352u), ex);
			throw ex;
		}
		SPList sharedDocumentsList = SPUtility.GetSharedDocumentsList(web);
		sharedDocumentsList.OnQuickLaunch = true;
		sharedDocumentsList.Update();
		sPReliabilityMonitor.Success();
	}
}
