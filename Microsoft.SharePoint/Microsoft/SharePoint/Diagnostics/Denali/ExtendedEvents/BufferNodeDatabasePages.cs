using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028B0 RID: 10416
	internal sealed class BufferNodeDatabasePages : SqlDenaliExtendedEvent
	{
		// Token: 0x17007902 RID: 30978
		// (get) Token: 0x06018C87 RID: 101511 RVA: 0x0092B9C1 File Offset: 0x00929BC1
		// (set) Token: 0x06018C88 RID: 101512 RVA: 0x0092B9C9 File Offset: 0x00929BC9
		public ulong Count { get; set; }

		// Token: 0x17007903 RID: 30979
		// (get) Token: 0x06018C89 RID: 101513 RVA: 0x0092B9D2 File Offset: 0x00929BD2
		// (set) Token: 0x06018C8A RID: 101514 RVA: 0x0092B9DA File Offset: 0x00929BDA
		public uint NodeId { get; set; }

		// Token: 0x17007904 RID: 30980
		// (get) Token: 0x06018C8B RID: 101515 RVA: 0x0092B9E3 File Offset: 0x00929BE3
		public override string EventName
		{
			get
			{
				return "sqlserver.buffer_node_database_pages";
			}
		}

		// Token: 0x06018C8C RID: 101516 RVA: 0x0092B9EC File Offset: 0x00929BEC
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
