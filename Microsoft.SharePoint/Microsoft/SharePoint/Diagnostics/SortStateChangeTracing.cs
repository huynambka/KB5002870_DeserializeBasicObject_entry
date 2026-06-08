using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BBF RID: 11199
	internal sealed class SortStateChangeTracing : SqlExtendedEvent
	{
		// Token: 0x170089D8 RID: 35288
		// (get) Token: 0x0601B103 RID: 110851 RVA: 0x0095290D File Offset: 0x00950B0D
		// (set) Token: 0x0601B104 RID: 110852 RVA: 0x00952915 File Offset: 0x00950B15
		public ulong RowsetId { get; set; }

		// Token: 0x170089D9 RID: 35289
		// (get) Token: 0x0601B105 RID: 110853 RVA: 0x0095291E File Offset: 0x00950B1E
		// (set) Token: 0x0601B106 RID: 110854 RVA: 0x00952926 File Offset: 0x00950B26
		public ulong AllocationUnitId { get; set; }

		// Token: 0x170089DA RID: 35290
		// (get) Token: 0x0601B107 RID: 110855 RVA: 0x0095292F File Offset: 0x00950B2F
		// (set) Token: 0x0601B108 RID: 110856 RVA: 0x00952937 File Offset: 0x00950B37
		public ushort DatabaseId { get; set; }

		// Token: 0x170089DB RID: 35291
		// (get) Token: 0x0601B109 RID: 110857 RVA: 0x00952940 File Offset: 0x00950B40
		// (set) Token: 0x0601B10A RID: 110858 RVA: 0x00952948 File Offset: 0x00950B48
		public ushort FilegroupId { get; set; }

		// Token: 0x170089DC RID: 35292
		// (get) Token: 0x0601B10B RID: 110859 RVA: 0x00952951 File Offset: 0x00950B51
		// (set) Token: 0x0601B10C RID: 110860 RVA: 0x00952959 File Offset: 0x00950B59
		public SqlserverSortSubevents EventId { get; set; }

		// Token: 0x170089DD RID: 35293
		// (get) Token: 0x0601B10D RID: 110861 RVA: 0x00952962 File Offset: 0x00950B62
		public override string EventName
		{
			get
			{
				return "sqlserver.sort_state_change_tracing";
			}
		}

		// Token: 0x0601B10E RID: 110862 RVA: 0x0095296C File Offset: 0x00950B6C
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
				this.EventId = (SqlserverSortSubevents)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
