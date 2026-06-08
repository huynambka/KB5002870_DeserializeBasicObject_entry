namespace Microsoft.AnalysisServices.Tabular;

public sealed class ModelRoleCollection : NamedMetadataObjectCollection<ModelRole, Model>
{
	internal ModelRoleCollection(Model parent)
		: base(ObjectType.Role, parent)
	{
	}

	internal ModelRoleCollection(Model parent, StringComparerInfo comparerInfo)
		: base(ObjectType.Role, parent, comparerInfo)
	{
	}
}
