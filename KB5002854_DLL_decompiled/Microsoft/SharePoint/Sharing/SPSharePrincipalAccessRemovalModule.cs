using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Sharing;

internal class SPSharePrincipalAccessRemovalModule : ISPShareOperationsModule
{
	public string Name => "SPSharePrincipalAccessRemovalModule";

	public bool Process(SPSharePipelineWorkingObject pipelineWorkingObject)
	{
		return true;
	}

	public bool RollBack(SPSharePipelineWorkingObject pipelineWorkingObject)
	{
		ULS.SendTraceTag(22057108u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Rollback of sharing principal access removal is not possible. Sharing link access has been deleted permenantly.");
		return true;
	}
}
