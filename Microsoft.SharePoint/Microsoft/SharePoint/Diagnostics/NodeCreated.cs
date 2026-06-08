using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002ADE RID: 10974
	internal sealed class NodeCreated : SqlExtendedEvent
	{
		// Token: 0x170084B7 RID: 33975
		// (get) Token: 0x0601A5E0 RID: 108000 RVA: 0x009469A3 File Offset: 0x00944BA3
		// (set) Token: 0x0601A5E1 RID: 108001 RVA: 0x009469AB File Offset: 0x00944BAB
		public ushort NodeId { get; set; }

		// Token: 0x170084B8 RID: 33976
		// (get) Token: 0x0601A5E2 RID: 108002 RVA: 0x009469B4 File Offset: 0x00944BB4
		// (set) Token: 0x0601A5E3 RID: 108003 RVA: 0x009469BC File Offset: 0x00944BBC
		public ulong CpuMask { get; set; }

		// Token: 0x170084B9 RID: 33977
		// (get) Token: 0x0601A5E4 RID: 108004 RVA: 0x009469C5 File Offset: 0x00944BC5
		// (set) Token: 0x0601A5E5 RID: 108005 RVA: 0x009469CD File Offset: 0x00944BCD
		public ulong AffinityMask { get; set; }

		// Token: 0x170084BA RID: 33978
		// (get) Token: 0x0601A5E6 RID: 108006 RVA: 0x009469D6 File Offset: 0x00944BD6
		// (set) Token: 0x0601A5E7 RID: 108007 RVA: 0x009469DE File Offset: 0x00944BDE
		public ushort CpuGroup { get; set; }

		// Token: 0x170084BB RID: 33979
		// (get) Token: 0x0601A5E8 RID: 108008 RVA: 0x009469E7 File Offset: 0x00944BE7
		public override string EventName
		{
			get
			{
				return "sqlos.node_created";
			}
		}

		// Token: 0x0601A5E9 RID: 108009 RVA: 0x009469F0 File Offset: 0x00944BF0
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
