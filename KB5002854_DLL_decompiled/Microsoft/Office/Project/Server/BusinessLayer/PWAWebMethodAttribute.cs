namespace Microsoft.Office.Project.Server.BusinessLayer;

internal sealed class PWAWebMethodAttribute : ProjectWebMethodAttribute
{
	public PWAWebMethodAttribute()
	{
	}

	public PWAWebMethodAttribute(string Description)
		: base(Description)
	{
	}

	public PWAWebMethodAttribute(string Description, string SecurityPermission)
		: base(Description, SecurityPermission)
	{
	}

	public PWAWebMethodAttribute(string Description, bool AnyPermissionAllows, params string[] SecurityPermissions)
		: base(Description, AnyPermissionAllows, SecurityPermissions)
	{
	}
}
