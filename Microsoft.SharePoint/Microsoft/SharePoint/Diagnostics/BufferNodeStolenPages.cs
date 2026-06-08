using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B4D RID: 11085
	internal sealed class BufferNodeStolenPages : SqlExtendedEvent
	{
		// Token: 0x17008746 RID: 34630
		// (get) Token: 0x0601AB6D RID: 109421 RVA: 0x0094C8E9 File Offset: 0x0094AAE9
		// (set) Token: 0x0601AB6E RID: 109422 RVA: 0x0094C8F1 File Offset: 0x0094AAF1
		public ulong Count { get; set; }

		// Token: 0x17008747 RID: 34631
		// (get) Token: 0x0601AB6F RID: 109423 RVA: 0x0094C8FA File Offset: 0x0094AAFA
		// (set) Token: 0x0601AB70 RID: 109424 RVA: 0x0094C902 File Offset: 0x0094AB02
		public uint NodeId { get; set; }

		// Token: 0x17008748 RID: 34632
		// (get) Token: 0x0601AB71 RID: 109425 RVA: 0x0094C90B File Offset: 0x0094AB0B
		public override string EventName
		{
			get
			{
				return "sqlserver.buffer_node_stolen_pages";
			}
		}

		// Token: 0x0601AB72 RID: 109426 RVA: 0x0094C914 File Offset: 0x0094AB14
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
