using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002986 RID: 10630
	internal sealed class LatchAcquireTime : SqlDenaliExtendedEvent
	{
		// Token: 0x17007DC0 RID: 32192
		// (get) Token: 0x060196D9 RID: 104153 RVA: 0x009367F9 File Offset: 0x009349F9
		// (set) Token: 0x060196DA RID: 104154 RVA: 0x00936801 File Offset: 0x00934A01
		public string LatchAddress { get; set; }

		// Token: 0x17007DC1 RID: 32193
		// (get) Token: 0x060196DB RID: 104155 RVA: 0x0093680A File Offset: 0x00934A0A
		// (set) Token: 0x060196DC RID: 104156 RVA: 0x00936812 File Offset: 0x00934A12
		public ulong DurationCycles { get; set; }

		// Token: 0x17007DC2 RID: 32194
		// (get) Token: 0x060196DD RID: 104157 RVA: 0x0093681B File Offset: 0x00934A1B
		// (set) Token: 0x060196DE RID: 104158 RVA: 0x00936823 File Offset: 0x00934A23
		public uint SampleCount { get; set; }

		// Token: 0x17007DC3 RID: 32195
		// (get) Token: 0x060196DF RID: 104159 RVA: 0x0093682C File Offset: 0x00934A2C
		// (set) Token: 0x060196E0 RID: 104160 RVA: 0x00936834 File Offset: 0x00934A34
		public uint ReferenceCount { get; set; }

		// Token: 0x17007DC4 RID: 32196
		// (get) Token: 0x060196E1 RID: 104161 RVA: 0x0093683D File Offset: 0x00934A3D
		// (set) Token: 0x060196E2 RID: 104162 RVA: 0x00936845 File Offset: 0x00934A45
		public ulong TotalDurationCycles { get; set; }

		// Token: 0x17007DC5 RID: 32197
		// (get) Token: 0x060196E3 RID: 104163 RVA: 0x0093684E File Offset: 0x00934A4E
		// (set) Token: 0x060196E4 RID: 104164 RVA: 0x00936856 File Offset: 0x00934A56
		public ulong PromotionThresholdCycles { get; set; }

		// Token: 0x17007DC6 RID: 32198
		// (get) Token: 0x060196E5 RID: 104165 RVA: 0x0093685F File Offset: 0x00934A5F
		// (set) Token: 0x060196E6 RID: 104166 RVA: 0x00936867 File Offset: 0x00934A67
		public ushort FileId { get; set; }

		// Token: 0x17007DC7 RID: 32199
		// (get) Token: 0x060196E7 RID: 104167 RVA: 0x00936870 File Offset: 0x00934A70
		// (set) Token: 0x060196E8 RID: 104168 RVA: 0x00936878 File Offset: 0x00934A78
		public uint PageId { get; set; }

		// Token: 0x17007DC8 RID: 32200
		// (get) Token: 0x060196E9 RID: 104169 RVA: 0x00936881 File Offset: 0x00934A81
		// (set) Token: 0x060196EA RID: 104170 RVA: 0x00936889 File Offset: 0x00934A89
		public SqlserverBstatsBits Status { get; set; }

		// Token: 0x17007DC9 RID: 32201
		// (get) Token: 0x060196EB RID: 104171 RVA: 0x00936892 File Offset: 0x00934A92
		public override string EventName
		{
			get
			{
				return "sqlserver.latch_acquire_time";
			}
		}

		// Token: 0x060196EC RID: 104172 RVA: 0x0093689C File Offset: 0x00934A9C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.LatchAddress = value;
				return;
			case 1:
				this.DurationCycles = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.SampleCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.ReferenceCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.TotalDurationCycles = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.PromotionThresholdCycles = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.FileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.PageId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.Status = (SqlserverBstatsBits)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
