using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class DataModelingRoleExternalMemberTabular : DataModelingRoleExternalMember
{
	public DataModelingRoleExternalMemberTabular(ExternalModelRoleMember roleExternalMember)
		: this(roleExternalMember.IdentityProvider, ((ModelRoleMember)roleExternalMember).MemberID, ((ModelRoleMember)roleExternalMember).MemberName)
	{
	}

	private DataModelingRoleExternalMemberTabular(string identityProvider, string id, string name)
		: base(identityProvider, id, name)
	{
	}

	public override object Clone()
	{
		return new DataModelingRoleExternalMemberTabular(base.IdentityProvider, base.ID, base.Name);
	}
}
