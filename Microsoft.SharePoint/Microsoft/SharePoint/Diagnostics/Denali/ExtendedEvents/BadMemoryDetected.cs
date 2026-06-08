using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200287B RID: 10363
	internal sealed class BadMemoryDetected : SqlDenaliExtendedEvent
	{
		// Token: 0x170077A7 RID: 30631
		// (get) Token: 0x0601899C RID: 100764 RVA: 0x00928853 File Offset: 0x00926A53
		// (set) Token: 0x0601899D RID: 100765 RVA: 0x0092885B File Offset: 0x00926A5B
		public ulong BadPageCount { get; set; }

		// Token: 0x170077A8 RID: 30632
		// (get) Token: 0x0601899E RID: 100766 RVA: 0x00928864 File Offset: 0x00926A64
		public override string EventName
		{
			get
			{
				return "sqlserver.bad_memory_detected";
			}
		}

		// Token: 0x0601899F RID: 100767 RVA: 0x0092886C File Offset: 0x00926A6C
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.BadPageCount = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
		}
	}
}
