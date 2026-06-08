namespace Microsoft.AnalysisServices.Turtle;

public sealed class ModelCultureCollection : NamedObjectCollection<Model, Culture>
{
	internal ModelCultureCollection(Model parent)
		: base(parent)
	{
	}
}
