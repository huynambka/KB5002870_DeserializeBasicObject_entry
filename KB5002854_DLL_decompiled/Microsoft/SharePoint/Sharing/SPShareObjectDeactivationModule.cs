namespace Microsoft.SharePoint.Sharing;

internal class SPShareObjectDeactivationModule : ISPShareOperationsModule
{
	public string Name => "SPShareObjectDeactivationModule";

	public bool Process(SPSharePipelineWorkingObject pipelineWorkingObject)
	{
		if (pipelineWorkingObject.Share != null)
		{
			return pipelineWorkingObject.Share.Deactivate(pipelineWorkingObject.SystemWeb);
		}
		return false;
	}

	public bool RollBack(SPSharePipelineWorkingObject pipelineWorkingObject)
	{
		if (pipelineWorkingObject.Share != null)
		{
			return pipelineWorkingObject.Share.Activate(pipelineWorkingObject.SystemWeb);
		}
		return false;
	}
}
