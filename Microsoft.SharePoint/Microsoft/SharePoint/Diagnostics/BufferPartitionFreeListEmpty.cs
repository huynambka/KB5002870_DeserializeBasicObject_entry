using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B50 RID: 11088
	internal sealed class BufferPartitionFreeListEmpty : SqlExtendedEvent
	{
		// Token: 0x1700874F RID: 34639
		// (get) Token: 0x0601AB82 RID: 109442 RVA: 0x0094CA45 File Offset: 0x0094AC45
		// (set) Token: 0x0601AB83 RID: 109443 RVA: 0x0094CA4D File Offset: 0x0094AC4D
		public ulong Count { get; set; }

		// Token: 0x17008750 RID: 34640
		// (get) Token: 0x0601AB84 RID: 109444 RVA: 0x0094CA56 File Offset: 0x0094AC56
		// (set) Token: 0x0601AB85 RID: 109445 RVA: 0x0094CA5E File Offset: 0x0094AC5E
		public long Increment { get; set; }

		// Token: 0x17008751 RID: 34641
		// (get) Token: 0x0601AB86 RID: 109446 RVA: 0x0094CA67 File Offset: 0x0094AC67
		// (set) Token: 0x0601AB87 RID: 109447 RVA: 0x0094CA6F File Offset: 0x0094AC6F
		public uint PartitionId { get; set; }

		// Token: 0x17008752 RID: 34642
		// (get) Token: 0x0601AB88 RID: 109448 RVA: 0x0094CA78 File Offset: 0x0094AC78
		public override string EventName
		{
			get
			{
				return "sqlserver.buffer_partition_free_list_empty";
			}
		}

		// Token: 0x0601AB89 RID: 109449 RVA: 0x0094CA80 File Offset: 0x0094AC80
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
