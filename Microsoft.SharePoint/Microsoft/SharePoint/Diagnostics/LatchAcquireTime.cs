using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B99 RID: 11161
	internal sealed class LatchAcquireTime : SqlExtendedEvent
	{
		// Token: 0x170088C2 RID: 35010
		// (get) Token: 0x0601AEB1 RID: 110257 RVA: 0x0094FFE6 File Offset: 0x0094E1E6
		// (set) Token: 0x0601AEB2 RID: 110258 RVA: 0x0094FFEE File Offset: 0x0094E1EE
		public long LatchAddress { get; set; }

		// Token: 0x170088C3 RID: 35011
		// (get) Token: 0x0601AEB3 RID: 110259 RVA: 0x0094FFF7 File Offset: 0x0094E1F7
		// (set) Token: 0x0601AEB4 RID: 110260 RVA: 0x0094FFFF File Offset: 0x0094E1FF
		public ulong DurationCycles { get; set; }

		// Token: 0x170088C4 RID: 35012
		// (get) Token: 0x0601AEB5 RID: 110261 RVA: 0x00950008 File Offset: 0x0094E208
		// (set) Token: 0x0601AEB6 RID: 110262 RVA: 0x00950010 File Offset: 0x0094E210
		public uint SampleCount { get; set; }

		// Token: 0x170088C5 RID: 35013
		// (get) Token: 0x0601AEB7 RID: 110263 RVA: 0x00950019 File Offset: 0x0094E219
		// (set) Token: 0x0601AEB8 RID: 110264 RVA: 0x00950021 File Offset: 0x0094E221
		public uint ReferenceCount { get; set; }

		// Token: 0x170088C6 RID: 35014
		// (get) Token: 0x0601AEB9 RID: 110265 RVA: 0x0095002A File Offset: 0x0094E22A
		// (set) Token: 0x0601AEBA RID: 110266 RVA: 0x00950032 File Offset: 0x0094E232
		public ulong TotalDurationCycles { get; set; }

		// Token: 0x170088C7 RID: 35015
		// (get) Token: 0x0601AEBB RID: 110267 RVA: 0x0095003B File Offset: 0x0094E23B
		// (set) Token: 0x0601AEBC RID: 110268 RVA: 0x00950043 File Offset: 0x0094E243
		public ulong PromotionThresholdCycles { get; set; }

		// Token: 0x170088C8 RID: 35016
		// (get) Token: 0x0601AEBD RID: 110269 RVA: 0x0095004C File Offset: 0x0094E24C
		// (set) Token: 0x0601AEBE RID: 110270 RVA: 0x00950054 File Offset: 0x0094E254
		public ushort FileId { get; set; }

		// Token: 0x170088C9 RID: 35017
		// (get) Token: 0x0601AEBF RID: 110271 RVA: 0x0095005D File Offset: 0x0094E25D
		// (set) Token: 0x0601AEC0 RID: 110272 RVA: 0x00950065 File Offset: 0x0094E265
		public uint PageId { get; set; }

		// Token: 0x170088CA RID: 35018
		// (get) Token: 0x0601AEC1 RID: 110273 RVA: 0x0095006E File Offset: 0x0094E26E
		// (set) Token: 0x0601AEC2 RID: 110274 RVA: 0x00950076 File Offset: 0x0094E276
		public SqlserverBstatsBits Status { get; set; }

		// Token: 0x170088CB RID: 35019
		// (get) Token: 0x0601AEC3 RID: 110275 RVA: 0x0095007F File Offset: 0x0094E27F
		public override string EventName
		{
			get
			{
				return "sqlserver.latch_acquire_time";
			}
		}

		// Token: 0x0601AEC4 RID: 110276 RVA: 0x00950088 File Offset: 0x0094E288
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.LatchAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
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
