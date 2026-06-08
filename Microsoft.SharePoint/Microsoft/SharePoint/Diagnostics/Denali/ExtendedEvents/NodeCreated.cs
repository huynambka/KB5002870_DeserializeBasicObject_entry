using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200284C RID: 10316
	internal sealed class NodeCreated : SqlDenaliExtendedEvent
	{
		// Token: 0x1700765D RID: 30301
		// (get) Token: 0x060186D9 RID: 100057 RVA: 0x009258C7 File Offset: 0x00923AC7
		// (set) Token: 0x060186DA RID: 100058 RVA: 0x009258CF File Offset: 0x00923ACF
		public ushort NodeId { get; set; }

		// Token: 0x1700765E RID: 30302
		// (get) Token: 0x060186DB RID: 100059 RVA: 0x009258D8 File Offset: 0x00923AD8
		// (set) Token: 0x060186DC RID: 100060 RVA: 0x009258E0 File Offset: 0x00923AE0
		public ulong CpuMask { get; set; }

		// Token: 0x1700765F RID: 30303
		// (get) Token: 0x060186DD RID: 100061 RVA: 0x009258E9 File Offset: 0x00923AE9
		// (set) Token: 0x060186DE RID: 100062 RVA: 0x009258F1 File Offset: 0x00923AF1
		public ulong AffinityMask { get; set; }

		// Token: 0x17007660 RID: 30304
		// (get) Token: 0x060186DF RID: 100063 RVA: 0x009258FA File Offset: 0x00923AFA
		// (set) Token: 0x060186E0 RID: 100064 RVA: 0x00925902 File Offset: 0x00923B02
		public ushort CpuGroup { get; set; }

		// Token: 0x17007661 RID: 30305
		// (get) Token: 0x060186E1 RID: 100065 RVA: 0x0092590B File Offset: 0x00923B0B
		public override string EventName
		{
			get
			{
				return "sqlos.node_created";
			}
		}

		// Token: 0x060186E2 RID: 100066 RVA: 0x00925914 File Offset: 0x00923B14
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.NodeId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.CpuMask = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.AffinityMask = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.CpuGroup = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
