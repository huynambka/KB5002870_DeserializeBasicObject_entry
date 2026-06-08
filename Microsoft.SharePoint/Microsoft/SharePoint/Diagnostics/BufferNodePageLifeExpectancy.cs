using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B4C RID: 11084
	internal sealed class BufferNodePageLifeExpectancy : SqlExtendedEvent
	{
		// Token: 0x17008743 RID: 34627
		// (get) Token: 0x0601AB66 RID: 109414 RVA: 0x0094C875 File Offset: 0x0094AA75
		// (set) Token: 0x0601AB67 RID: 109415 RVA: 0x0094C87D File Offset: 0x0094AA7D
		public ulong Count { get; set; }

		// Token: 0x17008744 RID: 34628
		// (get) Token: 0x0601AB68 RID: 109416 RVA: 0x0094C886 File Offset: 0x0094AA86
		// (set) Token: 0x0601AB69 RID: 109417 RVA: 0x0094C88E File Offset: 0x0094AA8E
		public uint NodeId { get; set; }

		// Token: 0x17008745 RID: 34629
		// (get) Token: 0x0601AB6A RID: 109418 RVA: 0x0094C897 File Offset: 0x0094AA97
		public override string EventName
		{
			get
			{
				return "sqlserver.buffer_node_page_life_expectancy";
			}
		}

		// Token: 0x0601AB6B RID: 109419 RVA: 0x0094C8A0 File Offset: 0x0094AAA0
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
