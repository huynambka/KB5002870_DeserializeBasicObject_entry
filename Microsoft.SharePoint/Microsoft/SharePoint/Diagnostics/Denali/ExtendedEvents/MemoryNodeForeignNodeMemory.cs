using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029BB RID: 10683
	internal sealed class MemoryNodeForeignNodeMemory : SqlDenaliExtendedEvent
	{
		// Token: 0x17007FA9 RID: 32681
		// (get) Token: 0x06019AE0 RID: 105184 RVA: 0x0093AFA5 File Offset: 0x009391A5
		// (set) Token: 0x06019AE1 RID: 105185 RVA: 0x0093AFAD File Offset: 0x009391AD
		public ulong Count { get; set; }

		// Token: 0x17007FAA RID: 32682
		// (get) Token: 0x06019AE2 RID: 105186 RVA: 0x0093AFB6 File Offset: 0x009391B6
		// (set) Token: 0x06019AE3 RID: 105187 RVA: 0x0093AFBE File Offset: 0x009391BE
		public ushort NodeId { get; set; }

		// Token: 0x17007FAB RID: 32683
		// (get) Token: 0x06019AE4 RID: 105188 RVA: 0x0093AFC7 File Offset: 0x009391C7
		public override string EventName
		{
			get
			{
				return "sqlserver.memory_node_foreign_node_memory";
			}
		}

		// Token: 0x06019AE5 RID: 105189 RVA: 0x0093AFD0 File Offset: 0x009391D0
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
