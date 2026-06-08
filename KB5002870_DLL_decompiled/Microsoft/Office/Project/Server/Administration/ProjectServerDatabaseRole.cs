using Microsoft.Office.Project.Server.Data;

namespace Microsoft.Office.Project.Server.Administration;

internal class ProjectServerDatabaseRole : SqlDatabaseRole
{
	public static readonly SqlDatabaseRole PSDataAccessRole = new ProjectServerDatabaseRole("PSDataAccess");

	public static readonly SqlDatabaseRole PSReportingSchemaAdmin = new ProjectServerDatabaseRole("PSReportingSchemaAdmin");

	public static readonly SqlDatabaseRole PSDiagnosticsAccessRole = new ProjectServerDatabaseRole("PSDiagnosticsAccess");

	protected ProjectServerDatabaseRole(string databaseRoleName)
		: base(databaseRoleName)
	{
	}
}
