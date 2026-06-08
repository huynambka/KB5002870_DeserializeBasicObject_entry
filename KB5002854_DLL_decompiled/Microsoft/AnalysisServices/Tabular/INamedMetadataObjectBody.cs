namespace Microsoft.AnalysisServices.Tabular;

internal interface INamedMetadataObjectBody : IMetadataObjectBody, ITxObjectBody
{
	bool RenameRequestedThroughAPI { get; set; }
}
