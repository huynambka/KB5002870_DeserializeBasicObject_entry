namespace Microsoft.SharePoint.Upgrade;

internal class SPDataSourceMigratorTaskPreDetach : SPDataSourceMigratorTask
{
	private ISPDataSourceMigrator migrator;

	private string databaseName;

	internal SPDataSourceMigratorTaskPreDetach(ISPDataSourceMigrator migrator, string databaseName)
		: base(undoNeeded: false, "PreDetach")
	{
		string functionName = GetType().Name + " constructor";
		SPDataSourceMigratorException.ThrowExIfNullArg(migrator, "migrator", functionName);
		SPDataSourceMigratorException.ThrowExIfNullArg(databaseName, "databaseName", functionName);
		this.migrator = migrator;
		this.databaseName = databaseName;
	}

	protected override void _DoTask()
	{
		migrator.PreDetach(databaseName);
	}

	protected override void _UndoTask()
	{
	}
}
