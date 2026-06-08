using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029A3 RID: 10659
	internal sealed class LogFlushComplete : SqlDenaliExtendedEvent
	{
		// Token: 0x17007F0A RID: 32522
		// (get) Token: 0x0601998A RID: 104842 RVA: 0x0093987B File Offset: 0x00937A7B
		// (set) Token: 0x0601998B RID: 104843 RVA: 0x00939883 File Offset: 0x00937A83
		public uint DatabaseId { get; set; }

		// Token: 0x17007F0B RID: 32523
		// (get) Token: 0x0601998C RID: 104844 RVA: 0x0093988C File Offset: 0x00937A8C
		// (set) Token: 0x0601998D RID: 104845 RVA: 0x00939894 File Offset: 0x00937A94
		public uint FileId { get; set; }

		// Token: 0x17007F0C RID: 32524
		// (get) Token: 0x0601998E RID: 104846 RVA: 0x0093989D File Offset: 0x00937A9D
		// (set) Token: 0x0601998F RID: 104847 RVA: 0x009398A5 File Offset: 0x00937AA5
		public ulong LogBlockId { get; set; }

		// Token: 0x17007F0D RID: 32525
		// (get) Token: 0x06019990 RID: 104848 RVA: 0x009398AE File Offset: 0x00937AAE
		// (set) Token: 0x06019991 RID: 104849 RVA: 0x009398B6 File Offset: 0x00937AB6
		public ulong Duration { get; set; }

		// Token: 0x17007F0E RID: 32526
		// (get) Token: 0x06019992 RID: 104850 RVA: 0x009398BF File Offset: 0x00937ABF
		// (set) Token: 0x06019993 RID: 104851 RVA: 0x009398C7 File Offset: 0x00937AC7
		public uint WriteSize { get; set; }

		// Token: 0x17007F0F RID: 32527
		// (get) Token: 0x06019994 RID: 104852 RVA: 0x009398D0 File Offset: 0x00937AD0
		// (set) Token: 0x06019995 RID: 104853 RVA: 0x009398D8 File Offset: 0x00937AD8
		public uint Rows { get; set; }

		// Token: 0x17007F10 RID: 32528
		// (get) Token: 0x06019996 RID: 104854 RVA: 0x009398E1 File Offset: 0x00937AE1
		// (set) Token: 0x06019997 RID: 104855 RVA: 0x009398E9 File Offset: 0x00937AE9
		public uint PendingWrites { get; set; }

		// Token: 0x17007F11 RID: 32529
		// (get) Token: 0x06019998 RID: 104856 RVA: 0x009398F2 File Offset: 0x00937AF2
		// (set) Token: 0x06019999 RID: 104857 RVA: 0x009398FA File Offset: 0x00937AFA
		public uint PendingBytes { get; set; }

		// Token: 0x17007F12 RID: 32530
		// (get) Token: 0x0601999A RID: 104858 RVA: 0x00939903 File Offset: 0x00937B03
		public override string EventName
		{
			get
			{
				return "sqlserver.log_flush_complete";
			}
		}

		// Token: 0x0601999B RID: 104859 RVA: 0x0093990C File Offset: 0x00937B0C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.FileId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.LogBlockId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.WriteSize = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.Rows = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.PendingWrites = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.PendingBytes = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
