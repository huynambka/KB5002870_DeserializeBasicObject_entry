namespace Microsoft.AnalysisServices.Turtle;

public sealed class DataSourceAnnotationCollection : AnnotationCollection<DataSource>
{
	internal DataSourceAnnotationCollection(DataSource parent)
		: base(parent)
	{
	}
}
