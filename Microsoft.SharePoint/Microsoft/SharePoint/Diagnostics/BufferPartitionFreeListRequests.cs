using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B51 RID: 11089
	internal sealed class BufferPartitionFreeListRequests : SqlExtendedEvent
	{
		// Token: 0x17008753 RID: 34643
		// (get) Token: 0x0601AB8B RID: 109451 RVA: 0x0094CADF File Offset: 0x0094ACDF
		// (set) Token: 0x0601AB8C RID: 109452 RVA: 0x0094CAE7 File Offset: 0x0094ACE7
		public ulong Count { get; set; }

		// Token: 0x17008754 RID: 34644
		// (get) Token: 0x0601AB8D RID: 109453 RVA: 0x0094CAF0 File Offset: 0x0094ACF0
		// (set) Token: 0x0601AB8E RID: 109454 RVA: 0x0094CAF8 File Offset: 0x0094ACF8
		public long Increment { get; set; }

		// Token: 0x17008755 RID: 34645
		// (get) Token: 0x0601AB8F RID: 109455 RVA: 0x0094CB01 File Offset: 0x0094AD01
		// (set) Token: 0x0601AB90 RID: 109456 RVA: 0x0094CB09 File Offset: 0x0094AD09
		public uint PartitionId { get; set; }

		// Token: 0x17008756 RID: 34646
		// (get) Token: 0x0601AB91 RID: 109457 RVA: 0x0094CB12 File Offset: 0x0094AD12
		public override string EventName
		{
			get
			{
				return "sqlserver.buffer_partition_free_list_requests";
			}
		}

		// Token: 0x0601AB92 RID: 109458 RVA: 0x0094CB1C File Offset: 0x0094AD1C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Increment = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.PartitionId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
