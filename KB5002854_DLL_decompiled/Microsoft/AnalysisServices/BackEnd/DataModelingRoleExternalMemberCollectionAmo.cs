namespace Microsoft.AnalysisServices.BackEnd;

public sealed class DataModelingRoleExternalMemberCollectionAmo : DataModelingRoleExternalMemberCollection
{
	internal DataModelingRoleExternalMemberCollectionAmo(DataModelingSandbox inputSandbox, DataModelingRoleAmo parentRole)
		: base(inputSandbox, parentRole)
	{
	}

	public void Add(ExternalRoleMember item)
	{
		DataModelingRoleExternalMemberAmo item2 = new DataModelingRoleExternalMemberAmo(item);
		base.Add((DataModelingRoleExternalMember)item2);
	}
}
