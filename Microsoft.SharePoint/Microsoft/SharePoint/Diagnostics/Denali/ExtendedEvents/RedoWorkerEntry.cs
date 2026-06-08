using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A37 RID: 10807
	internal sealed class RedoWorkerEntry : SqlDenaliExtendedEvent
	{
		// Token: 0x17008242 RID: 33346
		// (get) Token: 0x0601A08E RID: 106638 RVA: 0x00940F79 File Offset: 0x0093F179
		// (set) Token: 0x0601A08F RID: 106639 RVA: 0x00940F81 File Offset: 0x0093F181
		public uint DatabaseId { get; set; }

		// Token: 0x17008243 RID: 33347
		// (get) Token: 0x0601A090 RID: 106640 RVA: 0x00940F8A File Offset: 0x0093F18A
		public override string EventName
		{
			get
			{
				return "sqlserver.redo_worker_entry";
			}
		}

		// Token: 0x0601A091 RID: 106641 RVA: 0x00940F94 File Offset: 0x0093F194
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
