namespace Microsoft.AnalysisServices;

internal class MiningStructurePermissionBody : PermissionBody
{
	public bool allowDrillThrough;

	public MiningStructurePermissionBody(MiningStructurePermission parent)
		: base(parent)
	{
	}
}
