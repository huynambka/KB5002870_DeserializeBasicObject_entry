namespace Microsoft.AnalysisServices.Turtle;

public sealed class ModelPerspectiveCollection : NamedObjectCollection<Model, Perspective>
{
	internal ModelPerspectiveCollection(Model parent)
		: base(parent)
	{
	}
}
