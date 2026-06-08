namespace Microsoft.AnalysisServices;

internal class DatabasePermissionBody : PermissionBody
{
	public bool administer;

	public DatabasePermissionBody(DatabasePermission parent)
		: base(parent)
	{
	}
}
