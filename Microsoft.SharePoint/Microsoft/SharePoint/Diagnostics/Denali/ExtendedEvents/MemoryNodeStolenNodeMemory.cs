using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029BD RID: 10685
	internal sealed class MemoryNodeStolenNodeMemory : SqlDenaliExtendedEvent
	{
		// Token: 0x17007FAF RID: 32687
		// (get) Token: 0x06019AEE RID: 105198 RVA: 0x0093B08D File Offset: 0x0093928D
		// (set) Token: 0x06019AEF RID: 105199 RVA: 0x0093B095 File Offset: 0x00939295
		public ulong Count { get; set; }

		// Token: 0x17007FB0 RID: 32688
		// (get) Token: 0x06019AF0 RID: 105200 RVA: 0x0093B09E File Offset: 0x0093929E
		// (set) Token: 0x06019AF1 RID: 105201 RVA: 0x0093B0A6 File Offset: 0x009392A6
		public ushort NodeId { get; set; }

		// Token: 0x17007FB1 RID: 32689
		// (get) Token: 0x06019AF2 RID: 105202 RVA: 0x0093B0AF File Offset: 0x009392AF
		public override string EventName
		{
			get
			{
				return "sqlserver.memory_node_stolen_node_memory";
			}
		}

		// Token: 0x06019AF3 RID: 105203 RVA: 0x0093B0B8 File Offset: 0x009392B8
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
