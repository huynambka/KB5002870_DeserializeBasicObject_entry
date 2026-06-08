using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003372 RID: 13170
	internal abstract class SPDataSourceMigratorTask
	{
		// Token: 0x17009FC7 RID: 40903
		// (get) Token: 0x0601EE64 RID: 126564 RVA: 0x00AA570D File Offset: 0x00AA390D
		internal string TaskName
		{
			get
			{
				return this.taskName;
			}
		}

		// Token: 0x0601EE65 RID: 126565 RVA: 0x00AA5715 File Offset: 0x00AA3915
		internal SPDataSourceMigratorTask(bool undoNeeded, string taskName)
		{
			this.log = new SPDataSourceMigratorLog(base.GetType().Name);
			this.undoNeeded = undoNeeded;
			this.taskName = taskName;
		}

		// Token: 0x0601EE66 RID: 126566 RVA: 0x00AA5744 File Offset: 0x00AA3944
		internal void UndoTask()
		{
			this.log.DebugLog("Starting UndoTask for task {0}.", new object[] { this.taskName });
			if (this.undoNeeded)
			{
				this._UndoTask();
				this.undoNeeded = false;
			}
			else
			{
				this.log.DebugLog("There is no need to undo for task {0}", new object[] { this.taskName });
			}
			this.log.DebugLog("UndoTask for task {0} is finished.", new object[] { this.taskName });
		}

		// Token: 0x0601EE67 RID: 126567 RVA: 0x00AA57CB File Offset: 0x00AA39CB
		internal void DoTask()
		{
			this._DoTask();
		}

		// Token: 0x0601EE68 RID: 126568
		protected abstract void _DoTask();

		// Token: 0x0601EE69 RID: 126569
		protected abstract void _UndoTask();

		// Token: 0x0401962A RID: 103978
		internal bool undoNeeded;

		// Token: 0x0401962B RID: 103979
		protected SPDataSourceMigratorLog log;

		// Token: 0x0401962C RID: 103980
		protected string taskName;
	}
}
