using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B7F RID: 11135
	internal sealed class DeadlockMonitorMemStats : SqlExtendedEvent
	{
		// Token: 0x1700880D RID: 34829
		// (get) Token: 0x0601AD2D RID: 109869 RVA: 0x0094E64F File Offset: 0x0094C84F
		// (set) Token: 0x0601AD2E RID: 109870 RVA: 0x0094E657 File Offset: 0x0094C857
		public ulong CountCycles { get; set; }

		// Token: 0x1700880E RID: 34830
		// (get) Token: 0x0601AD2F RID: 109871 RVA: 0x0094E660 File Offset: 0x0094C860
		// (set) Token: 0x0601AD30 RID: 109872 RVA: 0x0094E668 File Offset: 0x0094C868
		public uint PeakMemUtil { get; set; }

		// Token: 0x1700880F RID: 34831
		// (get) Token: 0x0601AD31 RID: 109873 RVA: 0x0094E671 File Offset: 0x0094C871
		// (set) Token: 0x0601AD32 RID: 109874 RVA: 0x0094E679 File Offset: 0x0094C879
		public uint VertexPrimaryPoolCap { get; set; }

		// Token: 0x17008810 RID: 34832
		// (get) Token: 0x0601AD33 RID: 109875 RVA: 0x0094E682 File Offset: 0x0094C882
		// (set) Token: 0x0601AD34 RID: 109876 RVA: 0x0094E68A File Offset: 0x0094C88A
		public uint VertexSecondaryPoolCap { get; set; }

		// Token: 0x17008811 RID: 34833
		// (get) Token: 0x0601AD35 RID: 109877 RVA: 0x0094E693 File Offset: 0x0094C893
		// (set) Token: 0x0601AD36 RID: 109878 RVA: 0x0094E69B File Offset: 0x0094C89B
		public uint VertexAvgAllocCount { get; set; }

		// Token: 0x17008812 RID: 34834
		// (get) Token: 0x0601AD37 RID: 109879 RVA: 0x0094E6A4 File Offset: 0x0094C8A4
		// (set) Token: 0x0601AD38 RID: 109880 RVA: 0x0094E6AC File Offset: 0x0094C8AC
		public uint VertexMaxAllocCount { get; set; }

		// Token: 0x17008813 RID: 34835
		// (get) Token: 0x0601AD39 RID: 109881 RVA: 0x0094E6B5 File Offset: 0x0094C8B5
		// (set) Token: 0x0601AD3A RID: 109882 RVA: 0x0094E6BD File Offset: 0x0094C8BD
		public uint EdgePrimaryPoolCap { get; set; }

		// Token: 0x17008814 RID: 34836
		// (get) Token: 0x0601AD3B RID: 109883 RVA: 0x0094E6C6 File Offset: 0x0094C8C6
		// (set) Token: 0x0601AD3C RID: 109884 RVA: 0x0094E6CE File Offset: 0x0094C8CE
		public uint EdgeSecondaryPoolCap { get; set; }

		// Token: 0x17008815 RID: 34837
		// (get) Token: 0x0601AD3D RID: 109885 RVA: 0x0094E6D7 File Offset: 0x0094C8D7
		// (set) Token: 0x0601AD3E RID: 109886 RVA: 0x0094E6DF File Offset: 0x0094C8DF
		public uint EdgeAvgAllocCount { get; set; }

		// Token: 0x17008816 RID: 34838
		// (get) Token: 0x0601AD3F RID: 109887 RVA: 0x0094E6E8 File Offset: 0x0094C8E8
		// (set) Token: 0x0601AD40 RID: 109888 RVA: 0x0094E6F0 File Offset: 0x0094C8F0
		public uint EdgeMaxAllocCount { get; set; }

		// Token: 0x17008817 RID: 34839
		// (get) Token: 0x0601AD41 RID: 109889 RVA: 0x0094E6F9 File Offset: 0x0094C8F9
		// (set) Token: 0x0601AD42 RID: 109890 RVA: 0x0094E701 File Offset: 0x0094C901
		public uint SccPrimaryPoolCap { get; set; }

		// Token: 0x17008818 RID: 34840
		// (get) Token: 0x0601AD43 RID: 109891 RVA: 0x0094E70A File Offset: 0x0094C90A
		// (set) Token: 0x0601AD44 RID: 109892 RVA: 0x0094E712 File Offset: 0x0094C912
		public uint SccSecondaryPoolCap { get; set; }

		// Token: 0x17008819 RID: 34841
		// (get) Token: 0x0601AD45 RID: 109893 RVA: 0x0094E71B File Offset: 0x0094C91B
		// (set) Token: 0x0601AD46 RID: 109894 RVA: 0x0094E723 File Offset: 0x0094C923
		public uint SccAvgAllocCount { get; set; }

		// Token: 0x1700881A RID: 34842
		// (get) Token: 0x0601AD47 RID: 109895 RVA: 0x0094E72C File Offset: 0x0094C92C
		// (set) Token: 0x0601AD48 RID: 109896 RVA: 0x0094E734 File Offset: 0x0094C934
		public uint SccMaxAllocCount { get; set; }

		// Token: 0x1700881B RID: 34843
		// (get) Token: 0x0601AD49 RID: 109897 RVA: 0x0094E73D File Offset: 0x0094C93D
		// (set) Token: 0x0601AD4A RID: 109898 RVA: 0x0094E745 File Offset: 0x0094C945
		public uint VertexHashPrimaryPoolCap { get; set; }

		// Token: 0x1700881C RID: 34844
		// (get) Token: 0x0601AD4B RID: 109899 RVA: 0x0094E74E File Offset: 0x0094C94E
		// (set) Token: 0x0601AD4C RID: 109900 RVA: 0x0094E756 File Offset: 0x0094C956
		public uint VertexHashSecondaryPoolCap { get; set; }

		// Token: 0x1700881D RID: 34845
		// (get) Token: 0x0601AD4D RID: 109901 RVA: 0x0094E75F File Offset: 0x0094C95F
		// (set) Token: 0x0601AD4E RID: 109902 RVA: 0x0094E767 File Offset: 0x0094C967
		public uint VertexHashAvgAllocCount { get; set; }

		// Token: 0x1700881E RID: 34846
		// (get) Token: 0x0601AD4F RID: 109903 RVA: 0x0094E770 File Offset: 0x0094C970
		// (set) Token: 0x0601AD50 RID: 109904 RVA: 0x0094E778 File Offset: 0x0094C978
		public uint VertexHashMaxAllocCount { get; set; }

		// Token: 0x1700881F RID: 34847
		// (get) Token: 0x0601AD51 RID: 109905 RVA: 0x0094E781 File Offset: 0x0094C981
		public override string EventName
		{
			get
			{
				return "sqlserver.deadlock_monitor_mem_stats";
			}
		}

		// Token: 0x0601AD52 RID: 109906 RVA: 0x0094E788 File Offset: 0x0094C988
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.CountCycles = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.PeakMemUtil = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.VertexPrimaryPoolCap = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.VertexSecondaryPoolCap = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.VertexAvgAllocCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.VertexMaxAllocCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.EdgePrimaryPoolCap = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.EdgeSecondaryPoolCap = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.EdgeAvgAllocCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.EdgeMaxAllocCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.SccPrimaryPoolCap = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 11:
				this.SccSecondaryPoolCap = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 12:
				this.SccAvgAllocCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 13:
				this.SccMaxAllocCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 14:
				this.VertexHashPrimaryPoolCap = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 15:
				this.VertexHashSecondaryPoolCap = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 16:
				this.VertexHashAvgAllocCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 17:
				this.VertexHashMaxAllocCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
