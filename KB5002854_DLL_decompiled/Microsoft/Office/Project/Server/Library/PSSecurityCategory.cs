using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Project.Server.Library;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct PSSecurityCategory
{
	public static readonly Guid MyOrganization = new Guid("2FF45C0D-3061-4427-BA95-9DBEA30E9768");

	public static readonly Guid MyDirectReports = new Guid("483598C7-88E0-4FD2-8655-BC90EDC1793E");

	public static readonly Guid MyProjects = new Guid("1CCC9D5C-DC9D-4A72-84BA-CC21636B9161");

	public static readonly Guid MyResources = new Guid("36ACA4AB-7C33-4257-913C-DD7793C1466B");

	public static readonly Guid MyTasks = new Guid("89846132-7657-4DE1-ABA2-F0664657577D");

	public static bool IsDefault(Guid guid)
	{
		if (!MyOrganization.Equals(guid) && !MyDirectReports.Equals(guid) && !MyProjects.Equals(guid) && !MyResources.Equals(guid))
		{
			return MyTasks.Equals(guid);
		}
		return true;
	}
}
