using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002950 RID: 10576
	internal sealed class HadrDumpSyncPrimaryProgress : SqlDenaliExtendedEvent
	{
		// Token: 0x17007C7B RID: 31867
		// (get) Token: 0x06019419 RID: 103449 RVA: 0x009338F4 File Offset: 0x00931AF4
		// (set) Token: 0x0601941A RID: 103450 RVA: 0x009338FC File Offset: 0x00931AFC
		public ulong HardenedLogBlockId { get; set; }

		// Token: 0x17007C7C RID: 31868
		// (get) Token: 0x0601941B RID: 103451 RVA: 0x00933905 File Offset: 0x00931B05
		// (set) Token: 0x0601941C RID: 103452 RVA: 0x0093390D File Offset: 0x00931B0D
		public string HardenedLsn { get; set; }

		// Token: 0x17007C7D RID: 31869
		// (get) Token: 0x0601941D RID: 103453 RVA: 0x00933916 File Offset: 0x00931B16
		// (set) Token: 0x0601941E RID: 103454 RVA: 0x0093391E File Offset: 0x00931B1E
		public Guid MessageLogId { get; set; }

		// Token: 0x17007C7E RID: 31870
		// (get) Token: 0x0601941F RID: 103455 RVA: 0x00933927 File Offset: 0x00931B27
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_dump_sync_primary_progress";
			}
		}

		// Token: 0x06019420 RID: 103456 RVA: 0x00933930 File Offset: 0x00931B30
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.HardenedLogBlockId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.HardenedLsn = value;
				return;
			case 2:
				this.MessageLogId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
