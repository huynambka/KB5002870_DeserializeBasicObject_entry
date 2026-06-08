using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029BE RID: 10686
	internal sealed class MemoryNodeTargetNodeMemory : SqlDenaliExtendedEvent
	{
		// Token: 0x17007FB2 RID: 32690
		// (get) Token: 0x06019AF5 RID: 105205 RVA: 0x0093B101 File Offset: 0x00939301
		// (set) Token: 0x06019AF6 RID: 105206 RVA: 0x0093B109 File Offset: 0x00939309
		public ulong Count { get; set; }

		// Token: 0x17007FB3 RID: 32691
		// (get) Token: 0x06019AF7 RID: 105207 RVA: 0x0093B112 File Offset: 0x00939312
		// (set) Token: 0x06019AF8 RID: 105208 RVA: 0x0093B11A File Offset: 0x0093931A
		public ushort NodeId { get; set; }

		// Token: 0x17007FB4 RID: 32692
		// (get) Token: 0x06019AF9 RID: 105209 RVA: 0x0093B123 File Offset: 0x00939323
		public override string EventName
		{
			get
			{
				return "sqlserver.memory_node_target_node_memory";
			}
		}

		// Token: 0x06019AFA RID: 105210 RVA: 0x0093B12C File Offset: 0x0093932C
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
