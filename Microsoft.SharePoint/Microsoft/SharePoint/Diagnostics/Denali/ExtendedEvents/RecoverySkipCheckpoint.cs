using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A2F RID: 10799
	internal sealed class RecoverySkipCheckpoint : SqlDenaliExtendedEvent
	{
		// Token: 0x1700821E RID: 33310
		// (get) Token: 0x0601A03E RID: 106558 RVA: 0x00940A27 File Offset: 0x0093EC27
		// (set) Token: 0x0601A03F RID: 106559 RVA: 0x00940A2F File Offset: 0x0093EC2F
		public uint DatabaseId { get; set; }

		// Token: 0x1700821F RID: 33311
		// (get) Token: 0x0601A040 RID: 106560 RVA: 0x00940A38 File Offset: 0x0093EC38
		// (set) Token: 0x0601A041 RID: 106561 RVA: 0x00940A40 File Offset: 0x0093EC40
		public ulong RecoveryLogBytes { get; set; }

		// Token: 0x17008220 RID: 33312
		// (get) Token: 0x0601A042 RID: 106562 RVA: 0x00940A49 File Offset: 0x0093EC49
		// (set) Token: 0x0601A043 RID: 106563 RVA: 0x00940A51 File Offset: 0x0093EC51
		public ulong RecoveryLogReadTimeEstimate { get; set; }

		// Token: 0x17008221 RID: 33313
		// (get) Token: 0x0601A044 RID: 106564 RVA: 0x00940A5A File Offset: 0x0093EC5A
		// (set) Token: 0x0601A045 RID: 106565 RVA: 0x00940A62 File Offset: 0x0093EC62
		public ulong RecoveryLogTargetTime { get; set; }

		// Token: 0x17008222 RID: 33314
		// (get) Token: 0x0601A046 RID: 106566 RVA: 0x00940A6B File Offset: 0x0093EC6B
		// (set) Token: 0x0601A047 RID: 106567 RVA: 0x00940A73 File Offset: 0x0093EC73
		public ulong DirtyPageReadTime { get; set; }

		// Token: 0x17008223 RID: 33315
		// (get) Token: 0x0601A048 RID: 106568 RVA: 0x00940A7C File Offset: 0x0093EC7C
		// (set) Token: 0x0601A049 RID: 106569 RVA: 0x00940A84 File Offset: 0x0093EC84
		public ulong DirtyPageCount { get; set; }

		// Token: 0x17008224 RID: 33316
		// (get) Token: 0x0601A04A RID: 106570 RVA: 0x00940A8D File Offset: 0x0093EC8D
		// (set) Token: 0x0601A04B RID: 106571 RVA: 0x00940A95 File Offset: 0x0093EC95
		public ulong DirtyPageTargetTime { get; set; }

		// Token: 0x17008225 RID: 33317
		// (get) Token: 0x0601A04C RID: 106572 RVA: 0x00940A9E File Offset: 0x0093EC9E
		// (set) Token: 0x0601A04D RID: 106573 RVA: 0x00940AA6 File Offset: 0x0093ECA6
		public ulong PageWritesLogged { get; set; }

		// Token: 0x17008226 RID: 33318
		// (get) Token: 0x0601A04E RID: 106574 RVA: 0x00940AAF File Offset: 0x0093ECAF
		// (set) Token: 0x0601A04F RID: 106575 RVA: 0x00940AB7 File Offset: 0x0093ECB7
		public ulong PageWritesNotLogged { get; set; }

		// Token: 0x17008227 RID: 33319
		// (get) Token: 0x0601A050 RID: 106576 RVA: 0x00940AC0 File Offset: 0x0093ECC0
		public override string EventName
		{
			get
			{
				return "sqlserver.recovery_skip_checkpoint";
			}
		}

		// Token: 0x0601A051 RID: 106577 RVA: 0x00940AC8 File Offset: 0x0093ECC8
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.RecoveryLogBytes = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.RecoveryLogReadTimeEstimate = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.RecoveryLogTargetTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.DirtyPageReadTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.DirtyPageCount = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.DirtyPageTargetTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.PageWritesLogged = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.PageWritesNotLogged = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
