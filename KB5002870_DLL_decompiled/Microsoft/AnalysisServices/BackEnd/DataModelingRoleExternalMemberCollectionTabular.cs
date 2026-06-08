using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class DataModelingRoleExternalMemberCollectionTabular : DataModelingRoleExternalMemberCollection
{
	internal DataModelingRoleExternalMemberCollectionTabular(DataModelingSandbox inputSandbox, DataModelingRoleTabular parentRole)
		: base(inputSandbox, parentRole)
	{
	}

	public void Add(ExternalModelRoleMember item)
	{
		DataModelingRoleExternalMemberTabular item2 = new DataModelingRoleExternalMemberTabular(item);
		base.Add((DataModelingRoleExternalMember)item2);
	}
}
