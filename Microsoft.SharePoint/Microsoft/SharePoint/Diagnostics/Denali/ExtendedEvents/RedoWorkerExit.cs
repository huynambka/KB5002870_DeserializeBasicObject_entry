using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A38 RID: 10808
	internal sealed class RedoWorkerExit : SqlDenaliExtendedEvent
	{
		// Token: 0x17008244 RID: 33348
		// (get) Token: 0x0601A093 RID: 106643 RVA: 0x00940FC1 File Offset: 0x0093F1C1
		// (set) Token: 0x0601A094 RID: 106644 RVA: 0x00940FC9 File Offset: 0x0093F1C9
		public uint DatabaseId { get; set; }

		// Token: 0x17008245 RID: 33349
		// (get) Token: 0x0601A095 RID: 106645 RVA: 0x00940FD2 File Offset: 0x0093F1D2
		public override string EventName
		{
			get
			{
				return "sqlserver.redo_worker_exit";
			}
		}

		// Token: 0x0601A096 RID: 106646 RVA: 0x00940FDC File Offset: 0x0093F1DC
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
		}
	}
}
