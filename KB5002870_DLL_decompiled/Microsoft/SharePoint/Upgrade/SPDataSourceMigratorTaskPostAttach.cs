namespace Microsoft.SharePoint.Upgrade;

internal class SPDataSourceMigratorTaskPostAttach : SPDataSourceMigratorTask
{
	private ISPDataSourceMigrator migrator;

	internal SPDataSourceMigratorTaskPostAttach(ISPDataSourceMigrator migrator)
		: base(undoNeeded: false, "PostAttach")
	{
		string functionName = GetType().Name + " constructor";
		SPDataSourceMigratorException.ThrowExIfNullArg(migrator, "migrator", functionName);
		this.migrator = migrator;
	}

	protected override void _DoTask()
	{
		migrator.PostAttach();
	}

	protected override void _UndoTask()
	{
	}
}
