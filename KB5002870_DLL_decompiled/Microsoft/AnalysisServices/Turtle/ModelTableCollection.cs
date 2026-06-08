namespace Microsoft.AnalysisServices.Turtle;

public sealed class ModelTableCollection : NamedObjectCollection<Model, Table>
{
	internal ModelTableCollection(Model parent)
		: base(parent)
	{
	}
}
