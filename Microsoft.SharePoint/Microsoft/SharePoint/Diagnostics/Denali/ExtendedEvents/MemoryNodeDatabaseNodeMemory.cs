using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029BA RID: 10682
	internal sealed class MemoryNodeDatabaseNodeMemory : SqlDenaliExtendedEvent
	{
		// Token: 0x17007FA6 RID: 32678
		// (get) Token: 0x06019AD9 RID: 105177 RVA: 0x0093AF31 File Offset: 0x00939131
		// (set) Token: 0x06019ADA RID: 105178 RVA: 0x0093AF39 File Offset: 0x00939139
		public ulong Count { get; set; }

		// Token: 0x17007FA7 RID: 32679
		// (get) Token: 0x06019ADB RID: 105179 RVA: 0x0093AF42 File Offset: 0x00939142
		// (set) Token: 0x06019ADC RID: 105180 RVA: 0x0093AF4A File Offset: 0x0093914A
		public ushort NodeId { get; set; }

		// Token: 0x17007FA8 RID: 32680
		// (get) Token: 0x06019ADD RID: 105181 RVA: 0x0093AF53 File Offset: 0x00939153
		public override string EventName
		{
			get
			{
				return "sqlserver.memory_node_database_node_memory";
			}
		}

		// Token: 0x06019ADE RID: 105182 RVA: 0x0093AF5C File Offset: 0x0093915C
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
