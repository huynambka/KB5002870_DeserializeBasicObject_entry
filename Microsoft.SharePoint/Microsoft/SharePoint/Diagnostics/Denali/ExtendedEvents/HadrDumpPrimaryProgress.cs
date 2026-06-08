using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200294F RID: 10575
	internal sealed class HadrDumpPrimaryProgress : SqlDenaliExtendedEvent
	{
		// Token: 0x17007C76 RID: 31862
		// (get) Token: 0x0601940E RID: 103438 RVA: 0x0093384A File Offset: 0x00931A4A
		// (set) Token: 0x0601940F RID: 103439 RVA: 0x00933852 File Offset: 0x00931A52
		public ulong SendQueueSize { get; set; }

		// Token: 0x17007C77 RID: 31863
		// (get) Token: 0x06019410 RID: 103440 RVA: 0x0093385B File Offset: 0x00931A5B
		// (set) Token: 0x06019411 RID: 103441 RVA: 0x00933863 File Offset: 0x00931A63
		public string CommonRedoLsn { get; set; }

		// Token: 0x17007C78 RID: 31864
		// (get) Token: 0x06019412 RID: 103442 RVA: 0x0093386C File Offset: 0x00931A6C
		// (set) Token: 0x06019413 RID: 103443 RVA: 0x00933874 File Offset: 0x00931A74
		public string TruncationLsn { get; set; }

		// Token: 0x17007C79 RID: 31865
		// (get) Token: 0x06019414 RID: 103444 RVA: 0x0093387D File Offset: 0x00931A7D
		// (set) Token: 0x06019415 RID: 103445 RVA: 0x00933885 File Offset: 0x00931A85
		public Guid MessageLogId { get; set; }

		// Token: 0x17007C7A RID: 31866
		// (get) Token: 0x06019416 RID: 103446 RVA: 0x0093388E File Offset: 0x00931A8E
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_dump_primary_progress";
			}
		}

		// Token: 0x06019417 RID: 103447 RVA: 0x00933898 File Offset: 0x00931A98
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.SendQueueSize = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.CommonRedoLsn = value;
				return;
			case 2:
				this.TruncationLsn = value;
				return;
			case 3:
				this.MessageLogId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
