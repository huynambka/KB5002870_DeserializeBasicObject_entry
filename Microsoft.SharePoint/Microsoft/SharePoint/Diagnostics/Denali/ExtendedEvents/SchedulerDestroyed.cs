using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002858 RID: 10328
	internal sealed class SchedulerDestroyed : SqlDenaliExtendedEvent
	{
		// Token: 0x170076B2 RID: 30386
		// (get) Token: 0x0601878F RID: 100239 RVA: 0x00926503 File Offset: 0x00924703
		// (set) Token: 0x06018790 RID: 100240 RVA: 0x0092650B File Offset: 0x0092470B
		public uint Id { get; set; }

		// Token: 0x170076B3 RID: 30387
		// (get) Token: 0x06018791 RID: 100241 RVA: 0x00926514 File Offset: 0x00924714
		public override string EventName
		{
			get
			{
				return "sqlos.scheduler_destroyed";
			}
		}

		// Token: 0x06018792 RID: 100242 RVA: 0x0092651C File Offset: 0x0092471C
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
