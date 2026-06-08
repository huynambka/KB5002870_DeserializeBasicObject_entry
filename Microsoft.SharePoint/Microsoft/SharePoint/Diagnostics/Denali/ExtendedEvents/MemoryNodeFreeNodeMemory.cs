using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029BC RID: 10684
	internal sealed class MemoryNodeFreeNodeMemory : SqlDenaliExtendedEvent
	{
		// Token: 0x17007FAC RID: 32684
		// (get) Token: 0x06019AE7 RID: 105191 RVA: 0x0093B019 File Offset: 0x00939219
		// (set) Token: 0x06019AE8 RID: 105192 RVA: 0x0093B021 File Offset: 0x00939221
		public ulong Count { get; set; }

		// Token: 0x17007FAD RID: 32685
		// (get) Token: 0x06019AE9 RID: 105193 RVA: 0x0093B02A File Offset: 0x0093922A
		// (set) Token: 0x06019AEA RID: 105194 RVA: 0x0093B032 File Offset: 0x00939232
		public ushort NodeId { get; set; }

		// Token: 0x17007FAE RID: 32686
		// (get) Token: 0x06019AEB RID: 105195 RVA: 0x0093B03B File Offset: 0x0093923B
		public override string EventName
		{
			get
			{
				return "sqlserver.memory_node_free_node_memory";
			}
		}

		// Token: 0x06019AEC RID: 105196 RVA: 0x0093B044 File Offset: 0x00939244
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.NodeId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
