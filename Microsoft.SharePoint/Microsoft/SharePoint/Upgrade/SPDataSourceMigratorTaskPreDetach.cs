using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200337B RID: 13179
	internal class SPDataSourceMigratorTaskPreDetach : SPDataSourceMigratorTask
	{
		// Token: 0x0601EE81 RID: 126593 RVA: 0x00AA649C File Offset: 0x00AA469C
		internal SPDataSourceMigratorTaskPreDetach(ISPDataSourceMigrator migrator, string databaseName)
			: base(false, "PreDetach")
		{
			string text = base.GetType().Name + " constructor";
			SPDataSourceMigratorException.ThrowExIfNullArg(migrator, "migrator", text);
			SPDataSourceMigratorException.ThrowExIfNullArg(databaseName, "databaseName", text);
			this.migrator = migrator;
			this.databaseName = databaseName;
		}

		// Token: 0x0601EE82 RID: 126594 RVA: 0x00AA64F1 File Offset: 0x00AA46F1
		protected override void _DoTask()
		{
			this.migrator.PreDetach(this.databaseName);
		}

		// Token: 0x0601EE83 RID: 126595 RVA: 0x00AA6504 File Offset: 0x00AA4704
		protected override void _UndoTask()
		{
		}

		// Token: 0x04019644 RID: 104004
		private ISPDataSourceMigrator migrator;

		// Token: 0x04019645 RID: 104005
		private string databaseName;
	}
}
