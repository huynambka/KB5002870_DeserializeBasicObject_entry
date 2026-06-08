namespace Microsoft.AnalysisServices.BackEnd;

public sealed class DataModelingRoleMemberCollectionTabular : DataModelingRoleMemberCollection
{
	internal DataModelingRoleMemberCollectionTabular(DataModelingSandbox inputSandbox, DataModelingRoleTabular parentRole)
		: base(inputSandbox, parentRole)
	{
	}
}
