namespace Microsoft.AnalysisServices.Tabular;

public sealed class DataSourceCollection : NamedMetadataObjectCollection<DataSource, Model>
{
	internal DataSourceCollection(Model parent)
		: base(ObjectType.DataSource, parent)
	{
	}

	internal DataSourceCollection(Model parent, StringComparerInfo comparerInfo)
		: base(ObjectType.DataSource, parent, comparerInfo)
	{
	}
}
