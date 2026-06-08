using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B52 RID: 11090
	internal sealed class BufferPartitionFreePages : SqlExtendedEvent
	{
		// Token: 0x17008757 RID: 34647
		// (get) Token: 0x0601AB94 RID: 109460 RVA: 0x0094CB7B File Offset: 0x0094AD7B
		// (set) Token: 0x0601AB95 RID: 109461 RVA: 0x0094CB83 File Offset: 0x0094AD83
		public ulong Count { get; set; }

		// Token: 0x17008758 RID: 34648
		// (get) Token: 0x0601AB96 RID: 109462 RVA: 0x0094CB8C File Offset: 0x0094AD8C
		// (set) Token: 0x0601AB97 RID: 109463 RVA: 0x0094CB94 File Offset: 0x0094AD94
		public uint PartitionId { get; set; }

		// Token: 0x17008759 RID: 34649
		// (get) Token: 0x0601AB98 RID: 109464 RVA: 0x0094CB9D File Offset: 0x0094AD9D
		public override string EventName
		{
			get
			{
				return "sqlserver.buffer_partition_free_pages";
			}
		}

		// Token: 0x0601AB99 RID: 109465 RVA: 0x0094CBA4 File Offset: 0x0094ADA4
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.PartitionId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
