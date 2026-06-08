namespace Microsoft.AnalysisServices.BackEnd;

public sealed class DataModelingRoleMemberAmo : DataModelingRoleMember
{
	public DataModelingRoleMemberAmo(RoleMember roleMember)
		: this(roleMember.Name, roleMember.Sid)
	{
	}

	internal DataModelingRoleMemberAmo(string name, string sid)
		: base(name, sid)
	{
	}

	public override object Clone()
	{
		return new DataModelingRoleMemberAmo(base.Name, base.Sid);
	}
}
