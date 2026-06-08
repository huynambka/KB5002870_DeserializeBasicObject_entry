using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029BF RID: 10687
	internal sealed class MemoryNodeTotalNodeMemory : SqlDenaliExtendedEvent
	{
		// Token: 0x17007FB5 RID: 32693
		// (get) Token: 0x06019AFC RID: 105212 RVA: 0x0093B175 File Offset: 0x00939375
		// (set) Token: 0x06019AFD RID: 105213 RVA: 0x0093B17D File Offset: 0x0093937D
		public ulong Count { get; set; }

		// Token: 0x17007FB6 RID: 32694
		// (get) Token: 0x06019AFE RID: 105214 RVA: 0x0093B186 File Offset: 0x00939386
		// (set) Token: 0x06019AFF RID: 105215 RVA: 0x0093B18E File Offset: 0x0093938E
		public ushort NodeId { get; set; }

		// Token: 0x17007FB7 RID: 32695
		// (get) Token: 0x06019B00 RID: 105216 RVA: 0x0093B197 File Offset: 0x00939397
		public override string EventName
		{
			get
			{
				return "sqlserver.memory_node_total_node_memory";
			}
		}

		// Token: 0x06019B01 RID: 105217 RVA: 0x0093B1A0 File Offset: 0x009393A0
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
