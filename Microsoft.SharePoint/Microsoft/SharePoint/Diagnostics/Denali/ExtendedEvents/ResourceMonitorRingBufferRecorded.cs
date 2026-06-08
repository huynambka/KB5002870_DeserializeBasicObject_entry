using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002856 RID: 10326
	internal sealed class ResourceMonitorRingBufferRecorded : SqlDenaliExtendedEvent
	{
		// Token: 0x17007690 RID: 30352
		// (get) Token: 0x06018749 RID: 100169 RVA: 0x00925FDF File Offset: 0x009241DF
		// (set) Token: 0x0601874A RID: 100170 RVA: 0x00925FE7 File Offset: 0x009241E7
		public uint Id { get; set; }

		// Token: 0x17007691 RID: 30353
		// (get) Token: 0x0601874B RID: 100171 RVA: 0x00925FF0 File Offset: 0x009241F0
		// (set) Token: 0x0601874C RID: 100172 RVA: 0x00925FF8 File Offset: 0x009241F8
		public ulong Timestamp { get; set; }

		// Token: 0x17007692 RID: 30354
		// (get) Token: 0x0601874D RID: 100173 RVA: 0x00926001 File Offset: 0x00924201
		// (set) Token: 0x0601874E RID: 100174 RVA: 0x00926009 File Offset: 0x00924209
		public uint MemoryUtilizationPct { get; set; }

		// Token: 0x17007693 RID: 30355
		// (get) Token: 0x0601874F RID: 100175 RVA: 0x00926012 File Offset: 0x00924212
		// (set) Token: 0x06018750 RID: 100176 RVA: 0x0092601A File Offset: 0x0092421A
		public ulong TotalPhysicalMemoryKb { get; set; }

		// Token: 0x17007694 RID: 30356
		// (get) Token: 0x06018751 RID: 100177 RVA: 0x00926023 File Offset: 0x00924223
		// (set) Token: 0x06018752 RID: 100178 RVA: 0x0092602B File Offset: 0x0092422B
		public ulong AvailablePhysicalMemoryKb { get; set; }

		// Token: 0x17007695 RID: 30357
		// (get) Token: 0x06018753 RID: 100179 RVA: 0x00926034 File Offset: 0x00924234
		// (set) Token: 0x06018754 RID: 100180 RVA: 0x0092603C File Offset: 0x0092423C
		public ulong TotalPageFileKb { get; set; }

		// Token: 0x17007696 RID: 30358
		// (get) Token: 0x06018755 RID: 100181 RVA: 0x00926045 File Offset: 0x00924245
		// (set) Token: 0x06018756 RID: 100182 RVA: 0x0092604D File Offset: 0x0092424D
		public ulong AvailablePageFileKb { get; set; }

		// Token: 0x17007697 RID: 30359
		// (get) Token: 0x06018757 RID: 100183 RVA: 0x00926056 File Offset: 0x00924256
		// (set) Token: 0x06018758 RID: 100184 RVA: 0x0092605E File Offset: 0x0092425E
		public ulong TotalVirtualAddressSpaceKb { get; set; }

		// Token: 0x17007698 RID: 30360
		// (get) Token: 0x06018759 RID: 100185 RVA: 0x00926067 File Offset: 0x00924267
		// (set) Token: 0x0601875A RID: 100186 RVA: 0x0092606F File Offset: 0x0092426F
		public ulong AvailableVirtualAddressSpaceKb { get; set; }

		// Token: 0x17007699 RID: 30361
		// (get) Token: 0x0601875B RID: 100187 RVA: 0x00926078 File Offset: 0x00924278
		// (set) Token: 0x0601875C RID: 100188 RVA: 0x00926080 File Offset: 0x00924280
		public ulong AvailableExtendedVirtualAddressSpaceKb { get; set; }

		// Token: 0x1700769A RID: 30362
		// (get) Token: 0x0601875D RID: 100189 RVA: 0x00926089 File Offset: 0x00924289
		// (set) Token: 0x0601875E RID: 100190 RVA: 0x00926091 File Offset: 0x00924291
		public int MemoryNodeId { get; set; }

		// Token: 0x1700769B RID: 30363
		// (get) Token: 0x0601875F RID: 100191 RVA: 0x0092609A File Offset: 0x0092429A
		// (set) Token: 0x06018760 RID: 100192 RVA: 0x009260A2 File Offset: 0x009242A2
		public ulong TargetKb { get; set; }

		// Token: 0x1700769C RID: 30364
		// (get) Token: 0x06018761 RID: 100193 RVA: 0x009260AB File Offset: 0x009242AB
		// (set) Token: 0x06018762 RID: 100194 RVA: 0x009260B3 File Offset: 0x009242B3
		public ulong ReservedKb { get; set; }

		// Token: 0x1700769D RID: 30365
		// (get) Token: 0x06018763 RID: 100195 RVA: 0x009260BC File Offset: 0x009242BC
		// (set) Token: 0x06018764 RID: 100196 RVA: 0x009260C4 File Offset: 0x009242C4
		public ulong CommittedKb { get; set; }

		// Token: 0x1700769E RID: 30366
		// (get) Token: 0x06018765 RID: 100197 RVA: 0x009260CD File Offset: 0x009242CD
		// (set) Token: 0x06018766 RID: 100198 RVA: 0x009260D5 File Offset: 0x009242D5
		public ulong SharedCommittedKb { get; set; }

		// Token: 0x1700769F RID: 30367
		// (get) Token: 0x06018767 RID: 100199 RVA: 0x009260DE File Offset: 0x009242DE
		// (set) Token: 0x06018768 RID: 100200 RVA: 0x009260E6 File Offset: 0x009242E6
		public ulong AweKb { get; set; }

		// Token: 0x170076A0 RID: 30368
		// (get) Token: 0x06018769 RID: 100201 RVA: 0x009260EF File Offset: 0x009242EF
		// (set) Token: 0x0601876A RID: 100202 RVA: 0x009260F7 File Offset: 0x009242F7
		public ulong PagesKb { get; set; }

		// Token: 0x170076A1 RID: 30369
		// (get) Token: 0x0601876B RID: 100203 RVA: 0x00926100 File Offset: 0x00924300
		// (set) Token: 0x0601876C RID: 100204 RVA: 0x00926108 File Offset: 0x00924308
		public SqlosResourceMonitorNotification Notification { get; set; }

		// Token: 0x170076A2 RID: 30370
		// (get) Token: 0x0601876D RID: 100205 RVA: 0x00926111 File Offset: 0x00924311
		// (set) Token: 0x0601876E RID: 100206 RVA: 0x00926119 File Offset: 0x00924319
		public uint ProcessIndicators { get; set; }

		// Token: 0x170076A3 RID: 30371
		// (get) Token: 0x0601876F RID: 100207 RVA: 0x00926122 File Offset: 0x00924322
		// (set) Token: 0x06018770 RID: 100208 RVA: 0x0092612A File Offset: 0x0092432A
		public uint SystemIndicators { get; set; }

		// Token: 0x170076A4 RID: 30372
		// (get) Token: 0x06018771 RID: 100209 RVA: 0x00926133 File Offset: 0x00924333
		// (set) Token: 0x06018772 RID: 100210 RVA: 0x0092613B File Offset: 0x0092433B
		public uint NodeId { get; set; }

		// Token: 0x170076A5 RID: 30373
		// (get) Token: 0x06018773 RID: 100211 RVA: 0x00926144 File Offset: 0x00924344
		// (set) Token: 0x06018774 RID: 100212 RVA: 0x0092614C File Offset: 0x0092434C
		public SqlosMemUtilizationEffectState ApplyLowPm { get; set; }

		// Token: 0x170076A6 RID: 30374
		// (get) Token: 0x06018775 RID: 100213 RVA: 0x00926155 File Offset: 0x00924355
		// (set) Token: 0x06018776 RID: 100214 RVA: 0x0092615D File Offset: 0x0092435D
		public SqlosMemUtilizationEffectState ApplyHighPm { get; set; }

		// Token: 0x170076A7 RID: 30375
		// (get) Token: 0x06018777 RID: 100215 RVA: 0x00926166 File Offset: 0x00924366
		// (set) Token: 0x06018778 RID: 100216 RVA: 0x0092616E File Offset: 0x0092436E
		public SqlosMemUtilizationEffectState RevertHighPm { get; set; }

		// Token: 0x170076A8 RID: 30376
		// (get) Token: 0x06018779 RID: 100217 RVA: 0x00926177 File Offset: 0x00924377
		// (set) Token: 0x0601877A RID: 100218 RVA: 0x0092617F File Offset: 0x0092437F
		public long[] CallStack { get; set; }

		// Token: 0x170076A9 RID: 30377
		// (get) Token: 0x0601877B RID: 100219 RVA: 0x00926188 File Offset: 0x00924388
		public override string EventName
		{
			get
			{
				return "sqlos.resource_monitor_ring_buffer_recorded";
			}
		}

		// Token: 0x0601877C RID: 100220 RVA: 0x00926190 File Offset: 0x00924390
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Id = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Timestamp = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.MemoryUtilizationPct = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.TotalPhysicalMemoryKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.AvailablePhysicalMemoryKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.TotalPageFileKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.AvailablePageFileKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.TotalVirtualAddressSpaceKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.AvailableVirtualAddressSpaceKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.AvailableExtendedVirtualAddressSpaceKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.MemoryNodeId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 11:
				this.TargetKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 12:
				this.ReservedKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 13:
				this.CommittedKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 14:
				this.SharedCommittedKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 15:
				this.AweKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 16:
				this.PagesKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 17:
				this.Notification = (SqlosResourceMonitorNotification)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 18:
				this.ProcessIndicators = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 19:
				this.SystemIndicators = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 20:
				this.NodeId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 21:
				this.ApplyLowPm = (SqlosMemUtilizationEffectState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 22:
				this.ApplyHighPm = (SqlosMemUtilizationEffectState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 23:
				this.RevertHighPm = (SqlosMemUtilizationEffectState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 24:
				this.CallStack = SqlExtendedEvent.ConvertStringInt64Array(value);
				return;
			default:
				return;
			}
		}
	}
}
