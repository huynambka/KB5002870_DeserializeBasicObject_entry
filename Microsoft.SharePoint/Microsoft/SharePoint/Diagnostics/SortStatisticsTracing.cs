using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BC0 RID: 11200
	internal sealed class SortStatisticsTracing : SqlExtendedEvent
	{
		// Token: 0x170089DE RID: 35294
		// (get) Token: 0x0601B110 RID: 110864 RVA: 0x009529F7 File Offset: 0x00950BF7
		// (set) Token: 0x0601B111 RID: 110865 RVA: 0x009529FF File Offset: 0x00950BFF
		public ulong RowsetId { get; set; }

		// Token: 0x170089DF RID: 35295
		// (get) Token: 0x0601B112 RID: 110866 RVA: 0x00952A08 File Offset: 0x00950C08
		// (set) Token: 0x0601B113 RID: 110867 RVA: 0x00952A10 File Offset: 0x00950C10
		public ulong AllocationUnitId { get; set; }

		// Token: 0x170089E0 RID: 35296
		// (get) Token: 0x0601B114 RID: 110868 RVA: 0x00952A19 File Offset: 0x00950C19
		// (set) Token: 0x0601B115 RID: 110869 RVA: 0x00952A21 File Offset: 0x00950C21
		public ushort DatabaseId { get; set; }

		// Token: 0x170089E1 RID: 35297
		// (get) Token: 0x0601B116 RID: 110870 RVA: 0x00952A2A File Offset: 0x00950C2A
		// (set) Token: 0x0601B117 RID: 110871 RVA: 0x00952A32 File Offset: 0x00950C32
		public ushort FilegroupId { get; set; }

		// Token: 0x170089E2 RID: 35298
		// (get) Token: 0x0601B118 RID: 110872 RVA: 0x00952A3B File Offset: 0x00950C3B
		// (set) Token: 0x0601B119 RID: 110873 RVA: 0x00952A43 File Offset: 0x00950C43
		public uint InputPhaseMaxBuffers { get; set; }

		// Token: 0x170089E3 RID: 35299
		// (get) Token: 0x0601B11A RID: 110874 RVA: 0x00952A4C File Offset: 0x00950C4C
		// (set) Token: 0x0601B11B RID: 110875 RVA: 0x00952A54 File Offset: 0x00950C54
		public uint InputPhaseMaxFanout { get; set; }

		// Token: 0x170089E4 RID: 35300
		// (get) Token: 0x0601B11C RID: 110876 RVA: 0x00952A5D File Offset: 0x00950C5D
		// (set) Token: 0x0601B11D RID: 110877 RVA: 0x00952A65 File Offset: 0x00950C65
		public uint InputPhaseMaxIo { get; set; }

		// Token: 0x170089E5 RID: 35301
		// (get) Token: 0x0601B11E RID: 110878 RVA: 0x00952A6E File Offset: 0x00950C6E
		// (set) Token: 0x0601B11F RID: 110879 RVA: 0x00952A76 File Offset: 0x00950C76
		public uint InputPhaseBobs { get; set; }

		// Token: 0x170089E6 RID: 35302
		// (get) Token: 0x0601B120 RID: 110880 RVA: 0x00952A7F File Offset: 0x00950C7F
		// (set) Token: 0x0601B121 RID: 110881 RVA: 0x00952A87 File Offset: 0x00950C87
		public uint MergePhaseMaxBuffers { get; set; }

		// Token: 0x170089E7 RID: 35303
		// (get) Token: 0x0601B122 RID: 110882 RVA: 0x00952A90 File Offset: 0x00950C90
		// (set) Token: 0x0601B123 RID: 110883 RVA: 0x00952A98 File Offset: 0x00950C98
		public uint MergePhaseMaxFanout { get; set; }

		// Token: 0x170089E8 RID: 35304
		// (get) Token: 0x0601B124 RID: 110884 RVA: 0x00952AA1 File Offset: 0x00950CA1
		// (set) Token: 0x0601B125 RID: 110885 RVA: 0x00952AA9 File Offset: 0x00950CA9
		public uint MergePhaseBobs { get; set; }

		// Token: 0x170089E9 RID: 35305
		// (get) Token: 0x0601B126 RID: 110886 RVA: 0x00952AB2 File Offset: 0x00950CB2
		// (set) Token: 0x0601B127 RID: 110887 RVA: 0x00952ABA File Offset: 0x00950CBA
		public uint MaxMemoryGrant { get; set; }

		// Token: 0x170089EA RID: 35306
		// (get) Token: 0x0601B128 RID: 110888 RVA: 0x00952AC3 File Offset: 0x00950CC3
		// (set) Token: 0x0601B129 RID: 110889 RVA: 0x00952ACB File Offset: 0x00950CCB
		public ulong EstimateTotalRows { get; set; }

		// Token: 0x170089EB RID: 35307
		// (get) Token: 0x0601B12A RID: 110890 RVA: 0x00952AD4 File Offset: 0x00950CD4
		// (set) Token: 0x0601B12B RID: 110891 RVA: 0x00952ADC File Offset: 0x00950CDC
		public bool IsFastKeyOptimized { get; set; }

		// Token: 0x170089EC RID: 35308
		// (get) Token: 0x0601B12C RID: 110892 RVA: 0x00952AE5 File Offset: 0x00950CE5
		// (set) Token: 0x0601B12D RID: 110893 RVA: 0x00952AED File Offset: 0x00950CED
		public bool IsUnique { get; set; }

		// Token: 0x170089ED RID: 35309
		// (get) Token: 0x0601B12E RID: 110894 RVA: 0x00952AF6 File Offset: 0x00950CF6
		// (set) Token: 0x0601B12F RID: 110895 RVA: 0x00952AFE File Offset: 0x00950CFE
		public bool IsPartitioned { get; set; }

		// Token: 0x170089EE RID: 35310
		// (get) Token: 0x0601B130 RID: 110896 RVA: 0x00952B07 File Offset: 0x00950D07
		// (set) Token: 0x0601B131 RID: 110897 RVA: 0x00952B0F File Offset: 0x00950D0F
		public bool IsManual { get; set; }

		// Token: 0x170089EF RID: 35311
		// (get) Token: 0x0601B132 RID: 110898 RVA: 0x00952B18 File Offset: 0x00950D18
		public override string EventName
		{
			get
			{
				return "sqlserver.sort_statistics_tracing";
			}
		}

		// Token: 0x0601B133 RID: 110899 RVA: 0x00952B20 File Offset: 0x00950D20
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
				this.DatabaseId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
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
