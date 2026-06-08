using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

internal class SPDataSourceMigratorTaskMakeSingleUser : SPDataSourceMigratorTask
{
	private SqlSession sessionSafe;

	private string databaseName;

	internal SPDataSourceMigratorTaskMakeSingleUser(SqlSession sessionSafe, string databaseName)
		: base(undoNeeded: false, "MakeSingleUser")
	{
		this.sessionSafe = sessionSafe;
		this.databaseName = databaseName;
	}

	protected override void _DoTask()
	{
		log.DebugLog("Make database {0} single user", databaseName);
		SPDataSourceMigratorUtilitiesForTasks.ChangeDatabaseAccess(sessionSafe, databaseName, "SINGLE_USER");
		undoNeeded = true;
	}

	protected override void _UndoTask()
	{
		log.DebugLog("UndoMakeSingleUser");
		if (sessionSafe != null)
		{
			SPDataSourceMigratorUtilitiesForTasks.ChangeDatabaseAccess(sessionSafe, databaseName, "MULTI_USER");
		}
	}
}
