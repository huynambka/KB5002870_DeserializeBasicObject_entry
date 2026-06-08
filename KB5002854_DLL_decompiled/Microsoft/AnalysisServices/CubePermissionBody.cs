namespace Microsoft.AnalysisServices;

internal class CubePermissionBody : PermissionBody
{
	public ReadSourceDataAccess readSourceData;

	public CubeDimensionPermissionCollection dimensionPermissions;

	public CellPermissionCollection cellPermissions;

	public CubePermissionBody(CubePermission parent)
		: base(parent)
	{
		dimensionPermissions = new CubeDimensionPermissionCollection(parent);
		cellPermissions = new CellPermissionCollection(parent);
	}
}
