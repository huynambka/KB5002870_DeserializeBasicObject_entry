namespace Microsoft.AnalysisServices.Tabular;

public sealed class ModelRoleMemberCollection : NamedMetadataObjectCollection<ModelRoleMember, ModelRole>
{
	internal ModelRoleMemberCollection(ModelRole parent)
		: base(ObjectType.RoleMembership, parent)
	{
	}

	internal ModelRoleMemberCollection(ModelRole parent, StringComparerInfo comparerInfo)
		: base(ObjectType.RoleMembership, parent, comparerInfo)
	{
	}
}
