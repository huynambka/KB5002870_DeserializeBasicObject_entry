namespace Microsoft.AnalysisServices.Tabular;

public sealed class DataSourceAnnotationCollection : NamedMetadataObjectCollection<Annotation, DataSource>
{
	public DataSourceAnnotationCollection(DataSource parent)
		: base(ObjectType.Annotation, parent)
	{
	}

	internal DataSourceAnnotationCollection(DataSource parent, StringComparerInfo comparerInfo)
		: base(ObjectType.Annotation, parent, comparerInfo)
	{
	}
}
