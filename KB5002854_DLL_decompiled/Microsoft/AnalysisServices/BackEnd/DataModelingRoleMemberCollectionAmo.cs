namespace Microsoft.AnalysisServices.BackEnd;

public sealed class DataModelingRoleMemberCollectionAmo : DataModelingRoleMemberCollection
{
	internal DataModelingRoleMemberCollectionAmo(DataModelingSandbox inputSandbox, DataModelingRoleAmo parentRole)
		: base(inputSandbox, parentRole)
	{
	}
}
