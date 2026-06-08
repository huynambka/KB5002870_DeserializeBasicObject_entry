using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002AE7 RID: 10983
	internal sealed class SchedulerDestroyed : SqlExtendedEvent
	{
		// Token: 0x170084F2 RID: 34034
		// (get) Token: 0x0601A65F RID: 108127 RVA: 0x00947287 File Offset: 0x00945487
		// (set) Token: 0x0601A660 RID: 108128 RVA: 0x0094728F File Offset: 0x0094548F
		public uint Id { get; set; }

		// Token: 0x170084F3 RID: 34035
		// (get) Token: 0x0601A661 RID: 108129 RVA: 0x00947298 File Offset: 0x00945498
		public override string EventName
		{
			get
			{
				return "sqlos.scheduler_destroyed";
			}
		}

		// Token: 0x0601A662 RID: 108130 RVA: 0x009472A0 File Offset: 0x009454A0
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.Id = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
		}
	}
}
