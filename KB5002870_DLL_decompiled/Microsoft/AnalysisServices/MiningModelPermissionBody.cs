namespace Microsoft.AnalysisServices;

internal class MiningModelPermissionBody : PermissionBody
{
	public bool allowDrillThrough;

	public bool allowBrowsing = true;

	public MiningModelPermissionBody(MiningModelPermission parent)
		: base(parent)
	{
	}
}
