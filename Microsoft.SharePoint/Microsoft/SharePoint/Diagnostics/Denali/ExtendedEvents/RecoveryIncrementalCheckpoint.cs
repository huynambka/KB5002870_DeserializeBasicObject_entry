using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A2D RID: 10797
	internal sealed class RecoveryIncrementalCheckpoint : SqlDenaliExtendedEvent
	{
		// Token: 0x17008210 RID: 33296
		// (get) Token: 0x0601A020 RID: 106528 RVA: 0x00940807 File Offset: 0x0093EA07
		// (set) Token: 0x0601A021 RID: 106529 RVA: 0x0094080F File Offset: 0x0093EA0F
		public uint DatabaseId { get; set; }

		// Token: 0x17008211 RID: 33297
		// (get) Token: 0x0601A022 RID: 106530 RVA: 0x00940818 File Offset: 0x0093EA18
		// (set) Token: 0x0601A023 RID: 106531 RVA: 0x00940820 File Offset: 0x0093EA20
		public ulong RecoveryLogBytes { get; set; }

		// Token: 0x17008212 RID: 33298
		// (get) Token: 0x0601A024 RID: 106532 RVA: 0x00940829 File Offset: 0x0093EA29
		// (set) Token: 0x0601A025 RID: 106533 RVA: 0x00940831 File Offset: 0x0093EA31
		public ulong RecoveryLogReadTimeEstimate { get; set; }

		// Token: 0x17008213 RID: 33299
		// (get) Token: 0x0601A026 RID: 106534 RVA: 0x0094083A File Offset: 0x0093EA3A
		// (set) Token: 0x0601A027 RID: 106535 RVA: 0x00940842 File Offset: 0x0093EA42
		public ulong RecoveryLogTargetTime { get; set; }

		// Token: 0x17008214 RID: 33300
		// (get) Token: 0x0601A028 RID: 106536 RVA: 0x0094084B File Offset: 0x0093EA4B
		// (set) Token: 0x0601A029 RID: 106537 RVA: 0x00940853 File Offset: 0x0093EA53
		public ulong DirtyPageReadTime { get; set; }

		// Token: 0x17008215 RID: 33301
		// (get) Token: 0x0601A02A RID: 106538 RVA: 0x0094085C File Offset: 0x0093EA5C
		// (set) Token: 0x0601A02B RID: 106539 RVA: 0x00940864 File Offset: 0x0093EA64
		public ulong DirtyPageCount { get; set; }

		// Token: 0x17008216 RID: 33302
		// (get) Token: 0x0601A02C RID: 106540 RVA: 0x0094086D File Offset: 0x0093EA6D
		// (set) Token: 0x0601A02D RID: 106541 RVA: 0x00940875 File Offset: 0x0093EA75
		public ulong DirtyPageTargetTime { get; set; }

		// Token: 0x17008217 RID: 33303
		// (get) Token: 0x0601A02E RID: 106542 RVA: 0x0094087E File Offset: 0x0093EA7E
		// (set) Token: 0x0601A02F RID: 106543 RVA: 0x00940886 File Offset: 0x0093EA86
		public ulong PageWritesLogged { get; set; }

		// Token: 0x17008218 RID: 33304
		// (get) Token: 0x0601A030 RID: 106544 RVA: 0x0094088F File Offset: 0x0093EA8F
		// (set) Token: 0x0601A031 RID: 106545 RVA: 0x00940897 File Offset: 0x0093EA97
		public ulong PageWritesNotLogged { get; set; }

		// Token: 0x17008219 RID: 33305
		// (get) Token: 0x0601A032 RID: 106546 RVA: 0x009408A0 File Offset: 0x0093EAA0
		public override string EventName
		{
			get
			{
				return "sqlserver.recovery_incremental_checkpoint";
			}
		}

		// Token: 0x0601A033 RID: 106547 RVA: 0x009408A8 File Offset: 0x0093EAA8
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
