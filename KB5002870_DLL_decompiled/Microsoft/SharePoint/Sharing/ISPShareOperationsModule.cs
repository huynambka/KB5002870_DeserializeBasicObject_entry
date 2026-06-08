namespace Microsoft.SharePoint.Sharing;

internal interface ISPShareOperationsModule
{
	string Name { get; }

	bool Process(SPSharePipelineWorkingObject pipelineWorkspace);

	bool RollBack(SPSharePipelineWorkingObject pipelineWorkingObject);
}
