using Microsoft.Office.Project.Server.Data;

namespace Microsoft.Office.Project.Server.Administration;

internal class ContentDatabaseRole : SqlDatabaseRole
{
	public static readonly ContentDatabaseRole SPDataAccessRole = new ContentDatabaseRole("SPDataAccess");

	protected ContentDatabaseRole(string databaseRoleName)
		: base(databaseRoleName)
	{
	}
}
