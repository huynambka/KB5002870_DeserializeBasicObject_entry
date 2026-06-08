using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BAF RID: 11183
	internal sealed class LongIoDetected : SqlExtendedEvent
	{
		// Token: 0x17008989 RID: 35209
		// (get) Token: 0x0601B055 RID: 110677 RVA: 0x00951D79 File Offset: 0x0094FF79
		// (set) Token: 0x0601B056 RID: 110678 RVA: 0x00951D81 File Offset: 0x0094FF81
		public uint Occurrences { get; set; }

		// Token: 0x1700898A RID: 35210
		// (get) Token: 0x0601B057 RID: 110679 RVA: 0x00951D8A File Offset: 0x0094FF8A
		// (set) Token: 0x0601B058 RID: 110680 RVA: 0x00951D92 File Offset: 0x0094FF92
		public ulong LongerThanSec { get; set; }

		// Token: 0x1700898B RID: 35211
		// (get) Token: 0x0601B059 RID: 110681 RVA: 0x00951D9B File Offset: 0x0094FF9B
		// (set) Token: 0x0601B05A RID: 110682 RVA: 0x00951DA3 File Offset: 0x0094FFA3
		public ushort DatabaseId { get; set; }

		// Token: 0x1700898C RID: 35212
		// (get) Token: 0x0601B05B RID: 110683 RVA: 0x00951DAC File Offset: 0x0094FFAC
		// (set) Token: 0x0601B05C RID: 110684 RVA: 0x00951DB4 File Offset: 0x0094FFB4
		public long FileHandle { get; set; }

		// Token: 0x1700898D RID: 35213
		// (get) Token: 0x0601B05D RID: 110685 RVA: 0x00951DBD File Offset: 0x0094FFBD
		// (set) Token: 0x0601B05E RID: 110686 RVA: 0x00951DC5 File Offset: 0x0094FFC5
		public ulong LastLongIoOffset { get; set; }

		// Token: 0x1700898E RID: 35214
		// (get) Token: 0x0601B05F RID: 110687 RVA: 0x00951DCE File Offset: 0x0094FFCE
		// (set) Token: 0x0601B060 RID: 110688 RVA: 0x00951DD6 File Offset: 0x0094FFD6
		public string FilePath { get; set; }

		// Token: 0x1700898F RID: 35215
		// (get) Token: 0x0601B061 RID: 110689 RVA: 0x00951DDF File Offset: 0x0094FFDF
		public override string EventName
		{
			get
			{
				return "sqlserver.long_io_detected";
			}
		}

		// Token: 0x0601B062 RID: 110690 RVA: 0x00951DE8 File Offset: 0x0094FFE8
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Occurrences = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.LongerThanSec = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.DatabaseId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.FileHandle = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.LastLongIoOffset = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.FilePath = value;
				return;
			default:
				return;
			}
		}
	}
}
