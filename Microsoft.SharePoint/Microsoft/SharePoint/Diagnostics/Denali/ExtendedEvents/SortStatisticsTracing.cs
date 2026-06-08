using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A54 RID: 10836
	internal sealed class SortStatisticsTracing : SqlDenaliExtendedEvent
	{
		// Token: 0x170082CA RID: 33482
		// (get) Token: 0x0601A1BB RID: 106939 RVA: 0x0094233B File Offset: 0x0094053B
		// (set) Token: 0x0601A1BC RID: 106940 RVA: 0x00942343 File Offset: 0x00940543
		public ulong RowsetId { get; set; }

		// Token: 0x170082CB RID: 33483
		// (get) Token: 0x0601A1BD RID: 106941 RVA: 0x0094234C File Offset: 0x0094054C
		// (set) Token: 0x0601A1BE RID: 106942 RVA: 0x00942354 File Offset: 0x00940554
		public ulong AllocationUnitId { get; set; }

		// Token: 0x170082CC RID: 33484
		// (get) Token: 0x0601A1BF RID: 106943 RVA: 0x0094235D File Offset: 0x0094055D
		// (set) Token: 0x0601A1C0 RID: 106944 RVA: 0x00942365 File Offset: 0x00940565
		public uint DatabaseId { get; set; }

		// Token: 0x170082CD RID: 33485
		// (get) Token: 0x0601A1C1 RID: 106945 RVA: 0x0094236E File Offset: 0x0094056E
		// (set) Token: 0x0601A1C2 RID: 106946 RVA: 0x00942376 File Offset: 0x00940576
		public ushort FilegroupId { get; set; }

		// Token: 0x170082CE RID: 33486
		// (get) Token: 0x0601A1C3 RID: 106947 RVA: 0x0094237F File Offset: 0x0094057F
		// (set) Token: 0x0601A1C4 RID: 106948 RVA: 0x00942387 File Offset: 0x00940587
		public uint InputPhaseMaxBuffers { get; set; }

		// Token: 0x170082CF RID: 33487
		// (get) Token: 0x0601A1C5 RID: 106949 RVA: 0x00942390 File Offset: 0x00940590
		// (set) Token: 0x0601A1C6 RID: 106950 RVA: 0x00942398 File Offset: 0x00940598
		public uint InputPhaseMaxFanout { get; set; }

		// Token: 0x170082D0 RID: 33488
		// (get) Token: 0x0601A1C7 RID: 106951 RVA: 0x009423A1 File Offset: 0x009405A1
		// (set) Token: 0x0601A1C8 RID: 106952 RVA: 0x009423A9 File Offset: 0x009405A9
		public uint InputPhaseMaxIo { get; set; }

		// Token: 0x170082D1 RID: 33489
		// (get) Token: 0x0601A1C9 RID: 106953 RVA: 0x009423B2 File Offset: 0x009405B2
		// (set) Token: 0x0601A1CA RID: 106954 RVA: 0x009423BA File Offset: 0x009405BA
		public uint InputPhaseBobs { get; set; }

		// Token: 0x170082D2 RID: 33490
		// (get) Token: 0x0601A1CB RID: 106955 RVA: 0x009423C3 File Offset: 0x009405C3
		// (set) Token: 0x0601A1CC RID: 106956 RVA: 0x009423CB File Offset: 0x009405CB
		public uint MergePhaseMaxBuffers { get; set; }

		// Token: 0x170082D3 RID: 33491
		// (get) Token: 0x0601A1CD RID: 106957 RVA: 0x009423D4 File Offset: 0x009405D4
		// (set) Token: 0x0601A1CE RID: 106958 RVA: 0x009423DC File Offset: 0x009405DC
		public uint MergePhaseMaxFanout { get; set; }

		// Token: 0x170082D4 RID: 33492
		// (get) Token: 0x0601A1CF RID: 106959 RVA: 0x009423E5 File Offset: 0x009405E5
		// (set) Token: 0x0601A1D0 RID: 106960 RVA: 0x009423ED File Offset: 0x009405ED
		public uint MergePhaseBobs { get; set; }

		// Token: 0x170082D5 RID: 33493
		// (get) Token: 0x0601A1D1 RID: 106961 RVA: 0x009423F6 File Offset: 0x009405F6
		// (set) Token: 0x0601A1D2 RID: 106962 RVA: 0x009423FE File Offset: 0x009405FE
		public uint MaxMemoryGrant { get; set; }

		// Token: 0x170082D6 RID: 33494
		// (get) Token: 0x0601A1D3 RID: 106963 RVA: 0x00942407 File Offset: 0x00940607
		// (set) Token: 0x0601A1D4 RID: 106964 RVA: 0x0094240F File Offset: 0x0094060F
		public ulong EstimateTotalRows { get; set; }

		// Token: 0x170082D7 RID: 33495
		// (get) Token: 0x0601A1D5 RID: 106965 RVA: 0x00942418 File Offset: 0x00940618
		// (set) Token: 0x0601A1D6 RID: 106966 RVA: 0x00942420 File Offset: 0x00940620
		public bool IsFastKeyOptimized { get; set; }

		// Token: 0x170082D8 RID: 33496
		// (get) Token: 0x0601A1D7 RID: 106967 RVA: 0x00942429 File Offset: 0x00940629
		// (set) Token: 0x0601A1D8 RID: 106968 RVA: 0x00942431 File Offset: 0x00940631
		public bool IsUnique { get; set; }

		// Token: 0x170082D9 RID: 33497
		// (get) Token: 0x0601A1D9 RID: 106969 RVA: 0x0094243A File Offset: 0x0094063A
		// (set) Token: 0x0601A1DA RID: 106970 RVA: 0x00942442 File Offset: 0x00940642
		public bool IsPartitioned { get; set; }

		// Token: 0x170082DA RID: 33498
		// (get) Token: 0x0601A1DB RID: 106971 RVA: 0x0094244B File Offset: 0x0094064B
		// (set) Token: 0x0601A1DC RID: 106972 RVA: 0x00942453 File Offset: 0x00940653
		public bool IsManual { get; set; }

		// Token: 0x170082DB RID: 33499
		// (get) Token: 0x0601A1DD RID: 106973 RVA: 0x0094245C File Offset: 0x0094065C
		public override string EventName
		{
			get
			{
				return "sqlserver.sort_statistics_tracing";
			}
		}

		// Token: 0x0601A1DE RID: 106974 RVA: 0x00942464 File Offset: 0x00940664
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.RowsetId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.AllocationUnitId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.FilegroupId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.InputPhaseMaxBuffers = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.InputPhaseMaxFanout = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.InputPhaseMaxIo = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.InputPhaseBobs = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.MergePhaseMaxBuffers = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.MergePhaseMaxFanout = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.MergePhaseBobs = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 11:
				this.MaxMemoryGrant = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 12:
				this.EstimateTotalRows = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 13:
				this.IsFastKeyOptimized = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 14:
				this.IsUnique = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 15:
				this.IsPartitioned = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 16:
				this.IsManual = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
