namespace Microsoft.Office.Project.Server.BusinessLayer;

internal sealed class PSIWebMethodAttribute : ProjectWebMethodAttribute
{
	private string asmxPageName = string.Empty;

	public string AsmxPage
	{
		get
		{
			return asmxPageName;
		}
		set
		{
			asmxPageName = value;
		}
	}

	public PSIWebMethodAttribute(string Description)
		: base(Description)
	{
	}

	public PSIWebMethodAttribute(string Description, string SecurityPermission)
		: base(Description, SecurityPermission)
	{
	}

	public PSIWebMethodAttribute(string Description, bool AnyPermissionAllows, params string[] SecurityPermissions)
		: base(Description, AnyPermissionAllows, SecurityPermissions)
	{
	}
}
