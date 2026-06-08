using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BBD RID: 11197
	internal sealed class SortAddRunTracing : SqlExtendedEvent
	{
		// Token: 0x170089C6 RID: 35270
		// (get) Token: 0x0601B0DD RID: 110813 RVA: 0x00952653 File Offset: 0x00950853
		// (set) Token: 0x0601B0DE RID: 110814 RVA: 0x0095265B File Offset: 0x0095085B
		public ulong RowsetId { get; set; }

		// Token: 0x170089C7 RID: 35271
		// (get) Token: 0x0601B0DF RID: 110815 RVA: 0x00952664 File Offset: 0x00950864
		// (set) Token: 0x0601B0E0 RID: 110816 RVA: 0x0095266C File Offset: 0x0095086C
		public ulong AllocationUnitId { get; set; }

		// Token: 0x170089C8 RID: 35272
		// (get) Token: 0x0601B0E1 RID: 110817 RVA: 0x00952675 File Offset: 0x00950875
		// (set) Token: 0x0601B0E2 RID: 110818 RVA: 0x0095267D File Offset: 0x0095087D
		public ushort DatabaseId { get; set; }

		// Token: 0x170089C9 RID: 35273
		// (get) Token: 0x0601B0E3 RID: 110819 RVA: 0x00952686 File Offset: 0x00950886
		// (set) Token: 0x0601B0E4 RID: 110820 RVA: 0x0095268E File Offset: 0x0095088E
		public ushort FilegroupId { get; set; }

		// Token: 0x170089CA RID: 35274
		// (get) Token: 0x0601B0E5 RID: 110821 RVA: 0x00952697 File Offset: 0x00950897
		// (set) Token: 0x0601B0E6 RID: 110822 RVA: 0x0095269F File Offset: 0x0095089F
		public uint RunId { get; set; }

		// Token: 0x170089CB RID: 35275
		// (get) Token: 0x0601B0E7 RID: 110823 RVA: 0x009526A8 File Offset: 0x009508A8
		// (set) Token: 0x0601B0E8 RID: 110824 RVA: 0x009526B0 File Offset: 0x009508B0
		public uint RunLengthInPages { get; set; }

		// Token: 0x170089CC RID: 35276
		// (get) Token: 0x0601B0E9 RID: 110825 RVA: 0x009526B9 File Offset: 0x009508B9
		// (set) Token: 0x0601B0EA RID: 110826 RVA: 0x009526C1 File Offset: 0x009508C1
		public ushort RunFirstPageFileId { get; set; }

		// Token: 0x170089CD RID: 35277
		// (get) Token: 0x0601B0EB RID: 110827 RVA: 0x009526CA File Offset: 0x009508CA
		// (set) Token: 0x0601B0EC RID: 110828 RVA: 0x009526D2 File Offset: 0x009508D2
		public uint RunFirstPagePageId { get; set; }

		// Token: 0x170089CE RID: 35278
		// (get) Token: 0x0601B0ED RID: 110829 RVA: 0x009526DB File Offset: 0x009508DB
		public override string EventName
		{
			get
			{
				return "sqlserver.sort_add_run_tracing";
			}
		}

		// Token: 0x0601B0EE RID: 110830 RVA: 0x009526E4 File Offset: 0x009508E4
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
				this.RunId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.RunLengthInPages = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.RunFirstPageFileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.RunFirstPagePageId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
