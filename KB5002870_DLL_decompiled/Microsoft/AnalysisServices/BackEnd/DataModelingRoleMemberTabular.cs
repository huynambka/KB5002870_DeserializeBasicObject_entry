using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class DataModelingRoleMemberTabular : DataModelingRoleMember
{
	public DataModelingRoleMemberTabular(ModelRoleMember roleMember)
		: this(((NamedMetadataObject)roleMember).Name, roleMember.MemberID)
	{
	}

	internal DataModelingRoleMemberTabular(string name, string sid)
		: base(name, sid)
	{
	}

	public override object Clone()
	{
		return new DataModelingRoleMemberTabular(base.Name, base.Sid);
	}
}
