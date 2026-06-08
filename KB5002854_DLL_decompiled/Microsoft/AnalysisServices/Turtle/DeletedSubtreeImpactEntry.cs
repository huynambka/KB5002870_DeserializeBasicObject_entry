namespace Microsoft.AnalysisServices.Turtle;

public class DeletedSubtreeImpactEntry
{
	public MetadataObject DeletedObject { get; private set; }

	public MetadataObject ParentObject { get; private set; }

	public DeletedSubtreeImpactEntry(MetadataObject deletedObj)
	{
		DeletedObject = deletedObj;
		ParentObject = deletedObj.Parent;
	}
}
