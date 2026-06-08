using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B4F RID: 11087
	internal sealed class BufferNodeTotalPages : SqlExtendedEvent
	{
		// Token: 0x1700874C RID: 34636
		// (get) Token: 0x0601AB7B RID: 109435 RVA: 0x0094C9D1 File Offset: 0x0094ABD1
		// (set) Token: 0x0601AB7C RID: 109436 RVA: 0x0094C9D9 File Offset: 0x0094ABD9
		public ulong Count { get; set; }

		// Token: 0x1700874D RID: 34637
		// (get) Token: 0x0601AB7D RID: 109437 RVA: 0x0094C9E2 File Offset: 0x0094ABE2
		// (set) Token: 0x0601AB7E RID: 109438 RVA: 0x0094C9EA File Offset: 0x0094ABEA
		public uint NodeId { get; set; }

		// Token: 0x1700874E RID: 34638
		// (get) Token: 0x0601AB7F RID: 109439 RVA: 0x0094C9F3 File Offset: 0x0094ABF3
		public override string EventName
		{
			get
			{
				return "sqlserver.buffer_node_total_pages";
			}
		}

		// Token: 0x0601AB80 RID: 109440 RVA: 0x0094C9FC File Offset: 0x0094ABFC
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
