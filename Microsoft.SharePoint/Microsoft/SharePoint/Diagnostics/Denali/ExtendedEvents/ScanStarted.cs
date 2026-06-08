using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A40 RID: 10816
	internal sealed class ScanStarted : SqlDenaliExtendedEvent
	{
		// Token: 0x1700826A RID: 33386
		// (get) Token: 0x0601A0E7 RID: 106727 RVA: 0x00941503 File Offset: 0x0093F703
		// (set) Token: 0x0601A0E8 RID: 106728 RVA: 0x0094150B File Offset: 0x0093F70B
		public uint DatabaseId { get; set; }

		// Token: 0x1700826B RID: 33387
		// (get) Token: 0x0601A0E9 RID: 106729 RVA: 0x00941514 File Offset: 0x0093F714
		// (set) Token: 0x0601A0EA RID: 106730 RVA: 0x0094151C File Offset: 0x0093F71C
		public int ObjectId { get; set; }

		// Token: 0x1700826C RID: 33388
		// (get) Token: 0x0601A0EB RID: 106731 RVA: 0x00941525 File Offset: 0x0093F725
		// (set) Token: 0x0601A0EC RID: 106732 RVA: 0x0094152D File Offset: 0x0093F72D
		public uint IndexId { get; set; }

		// Token: 0x1700826D RID: 33389
		// (get) Token: 0x0601A0ED RID: 106733 RVA: 0x00941536 File Offset: 0x0093F736
		// (set) Token: 0x0601A0EE RID: 106734 RVA: 0x0094153E File Offset: 0x0093F73E
		public ulong HobtId { get; set; }

		// Token: 0x1700826E RID: 33390
		// (get) Token: 0x0601A0EF RID: 106735 RVA: 0x00941547 File Offset: 0x0093F747
		// (set) Token: 0x0601A0F0 RID: 106736 RVA: 0x0094154F File Offset: 0x0093F74F
		public string DatabaseName { get; set; }

		// Token: 0x1700826F RID: 33391
		// (get) Token: 0x0601A0F1 RID: 106737 RVA: 0x00941558 File Offset: 0x0093F758
		public override string EventName
		{
			get
			{
				return "sqlserver.scan_started";
			}
		}

		// Token: 0x0601A0F2 RID: 106738 RVA: 0x00941560 File Offset: 0x0093F760
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.ObjectId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.IndexId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.HobtId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.DatabaseName = value;
				return;
			default:
				return;
			}
		}
	}
}
