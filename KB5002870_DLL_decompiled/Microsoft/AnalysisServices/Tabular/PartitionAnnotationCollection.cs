namespace Microsoft.AnalysisServices.Tabular;

public sealed class PartitionAnnotationCollection : NamedMetadataObjectCollection<Annotation, Partition>
{
	public PartitionAnnotationCollection(Partition parent)
		: base(ObjectType.Annotation, parent)
	{
	}

	internal PartitionAnnotationCollection(Partition parent, StringComparerInfo comparerInfo)
		: base(ObjectType.Annotation, parent, comparerInfo)
	{
	}
}
