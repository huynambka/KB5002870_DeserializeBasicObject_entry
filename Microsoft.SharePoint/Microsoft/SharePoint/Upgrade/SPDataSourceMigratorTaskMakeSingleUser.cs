using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003373 RID: 13171
	internal class SPDataSourceMigratorTaskMakeSingleUser : SPDataSourceMigratorTask
	{
		// Token: 0x0601EE6A RID: 126570 RVA: 0x00AA57D3 File Offset: 0x00AA39D3
		internal SPDataSourceMigratorTaskMakeSingleUser(SqlSession sessionSafe, string databaseName)
			: base(false, "MakeSingleUser")
		{
			this.sessionSafe = sessionSafe;
			this.databaseName = databaseName;
		}

		// Token: 0x0601EE6B RID: 126571 RVA: 0x00AA57F0 File Offset: 0x00AA39F0
		protected override void _DoTask()
		{
			this.log.DebugLog("Make database {0} single user", new object[] { this.databaseName });
			SPDataSourceMigratorUtilitiesForTasks.ChangeDatabaseAccess(this.sessionSafe, this.databaseName, "SINGLE_USER");
			this.undoNeeded = true;
		}

		// Token: 0x0601EE6C RID: 126572 RVA: 0x00AA583B File Offset: 0x00AA3A3B
		protected override void _UndoTask()
		{
			this.log.DebugLog("UndoMakeSingleUser", new object[0]);
			if (this.sessionSafe != null)
			{
				SPDataSourceMigratorUtilitiesForTasks.ChangeDatabaseAccess(this.sessionSafe, this.databaseName, "MULTI_USER");
			}
		}

		// Token: 0x0401962D RID: 103981
		private SqlSession sessionSafe;

		// Token: 0x0401962E RID: 103982
		private string databaseName;
	}
}
