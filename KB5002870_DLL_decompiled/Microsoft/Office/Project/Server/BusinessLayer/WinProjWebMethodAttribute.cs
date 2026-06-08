namespace Microsoft.Office.Project.Server.BusinessLayer;

internal sealed class WinProjWebMethodAttribute : ProjectWebMethodAttribute
{
	public WinProjWebMethodAttribute(string Description)
		: base(Description)
	{
	}

	public WinProjWebMethodAttribute(string Description, string SecurityPermission)
		: base(Description, SecurityPermission)
	{
	}

	public WinProjWebMethodAttribute(string Description, bool AnyPermissionAllows, params string[] SecurityPermissions)
		: base(Description, AnyPermissionAllows, SecurityPermissions)
	{
	}
}
