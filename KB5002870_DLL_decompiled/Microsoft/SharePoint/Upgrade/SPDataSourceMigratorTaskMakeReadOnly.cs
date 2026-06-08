using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

internal class SPDataSourceMigratorTaskMakeReadOnly : SPDataSourceMigratorTask
{
	private SqlSession sessionSafe;

	private string databaseName;

	internal SPDataSourceMigratorTaskMakeReadOnly(SqlSession sessionSafe, string databaseName)
		: base(undoNeeded: false, "MakeReadOnly")
	{
		this.sessionSafe = sessionSafe;
		this.databaseName = databaseName;
	}

	protected override void _DoTask()
	{
		log.DebugLog("Make database {0} read-only", databaseName);
		SPDataSourceMigratorUtilitiesForTasks.ChangeDatabaseAccess(sessionSafe, databaseName, "READ_ONLY");
		undoNeeded = true;
	}

	protected override void _UndoTask()
	{
		log.DebugLog("UndoMakeReadOnly");
		if (sessionSafe != null)
		{
			SPDataSourceMigratorUtilitiesForTasks.ChangeDatabaseAccess(sessionSafe, databaseName, "READ_WRITE");
		}
	}
}
