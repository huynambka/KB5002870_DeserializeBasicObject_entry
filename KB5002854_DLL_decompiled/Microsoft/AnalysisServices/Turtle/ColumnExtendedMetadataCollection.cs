namespace Microsoft.AnalysisServices.Turtle;

public sealed class ColumnExtendedMetadataCollection : NamedObjectCollection<Column, ExtendedMetadata>
{
	internal ColumnExtendedMetadataCollection(Column parent)
		: base(parent)
	{
	}
}
