namespace Microsoft.AnalysisServices.Tabular;

public class RemovedSubtreeEntry
{
	public MetadataObject RemovedObject { get; internal set; }

	public MetadataObject LastParent { get; internal set; }

	internal RemovedSubtreeEntry()
	{
	}
}
