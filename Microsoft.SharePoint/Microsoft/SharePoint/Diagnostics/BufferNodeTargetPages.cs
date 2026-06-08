using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B4E RID: 11086
	internal sealed class BufferNodeTargetPages : SqlExtendedEvent
	{
		// Token: 0x17008749 RID: 34633
		// (get) Token: 0x0601AB74 RID: 109428 RVA: 0x0094C95D File Offset: 0x0094AB5D
		// (set) Token: 0x0601AB75 RID: 109429 RVA: 0x0094C965 File Offset: 0x0094AB65
		public ulong Count { get; set; }

		// Token: 0x1700874A RID: 34634
		// (get) Token: 0x0601AB76 RID: 109430 RVA: 0x0094C96E File Offset: 0x0094AB6E
		// (set) Token: 0x0601AB77 RID: 109431 RVA: 0x0094C976 File Offset: 0x0094AB76
		public uint NodeId { get; set; }

		// Token: 0x1700874B RID: 34635
		// (get) Token: 0x0601AB78 RID: 109432 RVA: 0x0094C97F File Offset: 0x0094AB7F
		public override string EventName
		{
			get
			{
				return "sqlserver.buffer_node_target_pages";
			}
		}

		// Token: 0x0601AB79 RID: 109433 RVA: 0x0094C988 File Offset: 0x0094AB88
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
