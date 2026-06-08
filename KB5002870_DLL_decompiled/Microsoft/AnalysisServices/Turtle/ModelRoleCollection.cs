namespace Microsoft.AnalysisServices.Turtle;

public sealed class ModelRoleCollection : NamedObjectCollection<Model, Role>
{
	internal ModelRoleCollection(Model parent)
		: base(parent)
	{
	}
}
