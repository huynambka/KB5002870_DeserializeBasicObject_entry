using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Sharing;

internal class SPShareObjectDeletionModule : ISPShareOperationsModule
{
	public string Name => "SPShareObjectDeletionModule";

	public bool Process(SPSharePipelineWorkingObject pipelineWorkingObject)
	{
		if (pipelineWorkingObject.Share != null)
		{
			return pipelineWorkingObject.Share.Delete(pipelineWorkingObject.SystemWeb);
		}
		return false;
	}

	public bool RollBack(SPSharePipelineWorkingObject pipelineWorkingObject)
	{
		ULS.SendTraceTag(19522974u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Rollback of share deletion is not possible. Share has been deleted permenantly.");
		return true;
	}
}
