namespace Microsoft.AnalysisServices.BackEnd;

public sealed class DataModelingRoleExternalMemberAmo : DataModelingRoleExternalMember
{
	public DataModelingRoleExternalMemberAmo(ExternalRoleMember roleExternalMember)
		: this(roleExternalMember.IdentityProvider, roleExternalMember.ID, roleExternalMember.Name)
	{
	}

	private DataModelingRoleExternalMemberAmo(string identityProvider, string id, string name)
		: base(identityProvider, id, name)
	{
	}

	public override object Clone()
	{
		return new DataModelingRoleExternalMemberAmo(base.IdentityProvider, base.ID, base.Name);
	}
}
