using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200296A RID: 10602
	internal sealed class HadrUndoOfRedoLogScan : SqlDenaliExtendedEvent
	{
		// Token: 0x17007D0D RID: 32013
		// (get) Token: 0x06019557 RID: 103767 RVA: 0x00934D99 File Offset: 0x00932F99
		// (set) Token: 0x06019558 RID: 103768 RVA: 0x00934DA1 File Offset: 0x00932FA1
		public ulong LogRemaining { get; set; }

		// Token: 0x17007D0E RID: 32014
		// (get) Token: 0x06019559 RID: 103769 RVA: 0x00934DAA File Offset: 0x00932FAA
		// (set) Token: 0x0601955A RID: 103770 RVA: 0x00934DB2 File Offset: 0x00932FB2
		public ulong TotalLog { get; set; }

		// Token: 0x17007D0F RID: 32015
		// (get) Token: 0x0601955B RID: 103771 RVA: 0x00934DBB File Offset: 0x00932FBB
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_undo_of_redo_log_scan";
			}
		}

		// Token: 0x0601955C RID: 103772 RVA: 0x00934DC4 File Offset: 0x00932FC4
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.LogRemaining = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.TotalLog = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
