using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002983 RID: 10627
	internal sealed class IoaffScanStart : SqlDenaliExtendedEvent
	{
		// Token: 0x17007DA1 RID: 32161
		// (get) Token: 0x06019698 RID: 104088 RVA: 0x0093636B File Offset: 0x0093456B
		// (set) Token: 0x06019699 RID: 104089 RVA: 0x00936373 File Offset: 0x00934573
		public ulong Timestamp { get; set; }

		// Token: 0x17007DA2 RID: 32162
		// (get) Token: 0x0601969A RID: 104090 RVA: 0x0093637C File Offset: 0x0093457C
		// (set) Token: 0x0601969B RID: 104091 RVA: 0x00936384 File Offset: 0x00934584
		public string RangeGenerator { get; set; }

		// Token: 0x17007DA3 RID: 32163
		// (get) Token: 0x0601969C RID: 104092 RVA: 0x0093638D File Offset: 0x0093458D
		// (set) Token: 0x0601969D RID: 104093 RVA: 0x00936395 File Offset: 0x00934595
		public uint Dop { get; set; }

		// Token: 0x17007DA4 RID: 32164
		// (get) Token: 0x0601969E RID: 104094 RVA: 0x0093639E File Offset: 0x0093459E
		// (set) Token: 0x0601969F RID: 104095 RVA: 0x009363A6 File Offset: 0x009345A6
		public uint FileCount { get; set; }

		// Token: 0x17007DA5 RID: 32165
		// (get) Token: 0x060196A0 RID: 104096 RVA: 0x009363AF File Offset: 0x009345AF
		// (set) Token: 0x060196A1 RID: 104097 RVA: 0x009363B7 File Offset: 0x009345B7
		public uint MaxRangeLength { get; set; }

		// Token: 0x17007DA6 RID: 32166
		// (get) Token: 0x060196A2 RID: 104098 RVA: 0x009363C0 File Offset: 0x009345C0
		public override string EventName
		{
			get
			{
				return "sqlserver.ioaff_scan_start";
			}
		}

		// Token: 0x060196A3 RID: 104099 RVA: 0x009363C8 File Offset: 0x009345C8
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Timestamp = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.RangeGenerator = value;
				return;
			case 2:
				this.Dop = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.FileCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.MaxRangeLength = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
