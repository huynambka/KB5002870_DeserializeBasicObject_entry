using System;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal static class GetTaskAssignmentResNamesOrInitialsOrEmailsWithNoDataLimitDatabaseUpgrade
{
	private static readonly Version s_upgraderVersion = new Version("17.0.288.0");

	public static bool IsInstalled(IProjectServerSqlSession session)
	{
		return DatabaseVersionManager.IsUpgradeInstalled(session, s_upgraderVersion);
	}

	public static bool IsInstalled(IProjectServerSqlSessionProvider sessionProvider)
	{
		return DatabaseVersionManager.IsUpgradeInstalled(sessionProvider, s_upgraderVersion);
	}
}
