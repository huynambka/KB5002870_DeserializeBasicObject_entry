using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B4B RID: 11083
	internal sealed class BufferNodeFreePages : SqlExtendedEvent
	{
		// Token: 0x17008740 RID: 34624
		// (get) Token: 0x0601AB5F RID: 109407 RVA: 0x0094C801 File Offset: 0x0094AA01
		// (set) Token: 0x0601AB60 RID: 109408 RVA: 0x0094C809 File Offset: 0x0094AA09
		public ulong Count { get; set; }

		// Token: 0x17008741 RID: 34625
		// (get) Token: 0x0601AB61 RID: 109409 RVA: 0x0094C812 File Offset: 0x0094AA12
		// (set) Token: 0x0601AB62 RID: 109410 RVA: 0x0094C81A File Offset: 0x0094AA1A
		public uint NodeId { get; set; }

		// Token: 0x17008742 RID: 34626
		// (get) Token: 0x0601AB63 RID: 109411 RVA: 0x0094C823 File Offset: 0x0094AA23
		public override string EventName
		{
			get
			{
				return "sqlserver.buffer_node_free_pages";
			}
		}

		// Token: 0x0601AB64 RID: 109412 RVA: 0x0094C82C File Offset: 0x0094AA2C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.NodeId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
