namespace Microsoft.AnalysisServices.Turtle;

public sealed class TableExtendedMetadataCollection : NamedObjectCollection<Table, ExtendedMetadata>
{
	internal TableExtendedMetadataCollection(Table parent)
		: base(parent)
	{
	}
}
