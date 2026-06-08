using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B4A RID: 11082
	internal sealed class BufferNodeDatabasePages : SqlExtendedEvent
	{
		// Token: 0x1700873D RID: 34621
		// (get) Token: 0x0601AB58 RID: 109400 RVA: 0x0094C78D File Offset: 0x0094A98D
		// (set) Token: 0x0601AB59 RID: 109401 RVA: 0x0094C795 File Offset: 0x0094A995
		public ulong Count { get; set; }

		// Token: 0x1700873E RID: 34622
		// (get) Token: 0x0601AB5A RID: 109402 RVA: 0x0094C79E File Offset: 0x0094A99E
		// (set) Token: 0x0601AB5B RID: 109403 RVA: 0x0094C7A6 File Offset: 0x0094A9A6
		public uint NodeId { get; set; }

		// Token: 0x1700873F RID: 34623
		// (get) Token: 0x0601AB5C RID: 109404 RVA: 0x0094C7AF File Offset: 0x0094A9AF
		public override string EventName
		{
			get
			{
				return "sqlserver.buffer_node_database_pages";
			}
		}

		// Token: 0x0601AB5D RID: 109405 RVA: 0x0094C7B8 File Offset: 0x0094A9B8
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
