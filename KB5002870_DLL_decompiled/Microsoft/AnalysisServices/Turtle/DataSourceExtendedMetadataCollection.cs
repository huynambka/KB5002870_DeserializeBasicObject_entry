namespace Microsoft.AnalysisServices.Turtle;

public sealed class DataSourceExtendedMetadataCollection : NamedObjectCollection<DataSource, ExtendedMetadata>
{
	internal DataSourceExtendedMetadataCollection(DataSource parent)
		: base(parent)
	{
	}
}
