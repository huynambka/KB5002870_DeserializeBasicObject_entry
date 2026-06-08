namespace Microsoft.AnalysisServices.Turtle;

public sealed class ModelDataSourceCollection : NamedObjectCollection<Model, DataSource>
{
	internal ModelDataSourceCollection(Model parent)
		: base(parent)
	{
	}
}
