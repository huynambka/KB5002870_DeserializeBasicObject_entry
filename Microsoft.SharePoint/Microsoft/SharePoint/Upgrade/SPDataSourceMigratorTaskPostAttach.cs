using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200337C RID: 13180
	internal class SPDataSourceMigratorTaskPostAttach : SPDataSourceMigratorTask
	{
		// Token: 0x0601EE84 RID: 126596 RVA: 0x00AA6508 File Offset: 0x00AA4708
		internal SPDataSourceMigratorTaskPostAttach(ISPDataSourceMigrator migrator)
			: base(false, "PostAttach")
		{
			string text = base.GetType().Name + " constructor";
			SPDataSourceMigratorException.ThrowExIfNullArg(migrator, "migrator", text);
			this.migrator = migrator;
		}

		// Token: 0x0601EE85 RID: 126597 RVA: 0x00AA654A File Offset: 0x00AA474A
		protected override void _DoTask()
		{
			this.migrator.PostAttach();
		}

		// Token: 0x0601EE86 RID: 126598 RVA: 0x00AA6557 File Offset: 0x00AA4757
		protected override void _UndoTask()
		{
		}

		// Token: 0x04019646 RID: 104006
		private ISPDataSourceMigrator migrator;
	}
}
