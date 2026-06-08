using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003374 RID: 13172
	internal class SPDataSourceMigratorTaskMakeReadOnly : SPDataSourceMigratorTask
	{
		// Token: 0x0601EE6D RID: 126573 RVA: 0x00AA5871 File Offset: 0x00AA3A71
		internal SPDataSourceMigratorTaskMakeReadOnly(SqlSession sessionSafe, string databaseName)
			: base(false, "MakeReadOnly")
		{
			this.sessionSafe = sessionSafe;
			this.databaseName = databaseName;
		}

		// Token: 0x0601EE6E RID: 126574 RVA: 0x00AA5890 File Offset: 0x00AA3A90
		protected override void _DoTask()
		{
			this.log.DebugLog("Make database {0} read-only", new object[] { this.databaseName });
			SPDataSourceMigratorUtilitiesForTasks.ChangeDatabaseAccess(this.sessionSafe, this.databaseName, "READ_ONLY");
			this.undoNeeded = true;
		}

		// Token: 0x0601EE6F RID: 126575 RVA: 0x00AA58DB File Offset: 0x00AA3ADB
		protected override void _UndoTask()
		{
			this.log.DebugLog("UndoMakeReadOnly", new object[0]);
			if (this.sessionSafe != null)
			{
				SPDataSourceMigratorUtilitiesForTasks.ChangeDatabaseAccess(this.sessionSafe, this.databaseName, "READ_WRITE");
			}
		}

		// Token: 0x0401962F RID: 103983
		private SqlSession sessionSafe;

		// Token: 0x04019630 RID: 103984
		private string databaseName;
	}
}
