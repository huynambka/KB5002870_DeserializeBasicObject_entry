using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200287E RID: 10366
	internal sealed class BatchHashTableBuildBailout : SqlDenaliExtendedEvent
	{
		// Token: 0x170077B3 RID: 30643
		// (get) Token: 0x060189B7 RID: 100791 RVA: 0x009289F9 File Offset: 0x00926BF9
		// (set) Token: 0x060189B8 RID: 100792 RVA: 0x00928A01 File Offset: 0x00926C01
		public int NodeId { get; set; }

		// Token: 0x170077B4 RID: 30644
		// (get) Token: 0x060189B9 RID: 100793 RVA: 0x00928A0A File Offset: 0x00926C0A
		// (set) Token: 0x060189BA RID: 100794 RVA: 0x00928A12 File Offset: 0x00926C12
		public long MemoryLimitKb { get; set; }

		// Token: 0x170077B5 RID: 30645
		// (get) Token: 0x060189BB RID: 100795 RVA: 0x00928A1B File Offset: 0x00926C1B
		public override string EventName
		{
			get
			{
				return "sqlserver.batch_hash_table_build_bailout";
			}
		}

		// Token: 0x060189BC RID: 100796 RVA: 0x00928A24 File Offset: 0x00926C24
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.NodeId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.MemoryLimitKb = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
