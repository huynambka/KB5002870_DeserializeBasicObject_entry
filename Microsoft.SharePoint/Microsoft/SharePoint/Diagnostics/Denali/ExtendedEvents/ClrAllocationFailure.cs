using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200282C RID: 10284
	internal sealed class ClrAllocationFailure : SqlDenaliExtendedEvent
	{
		// Token: 0x17007586 RID: 30086
		// (get) Token: 0x0601850B RID: 99595 RVA: 0x009239BE File Offset: 0x00921BBE
		// (set) Token: 0x0601850C RID: 99596 RVA: 0x009239C6 File Offset: 0x00921BC6
		public ulong AllocationSize { get; set; }

		// Token: 0x17007587 RID: 30087
		// (get) Token: 0x0601850D RID: 99597 RVA: 0x009239CF File Offset: 0x00921BCF
		// (set) Token: 0x0601850E RID: 99598 RVA: 0x009239D7 File Offset: 0x00921BD7
		public SqlclrCriticalLevelMap CriticalLevel { get; set; }

		// Token: 0x17007588 RID: 30088
		// (get) Token: 0x0601850F RID: 99599 RVA: 0x009239E0 File Offset: 0x00921BE0
		public override string EventName
		{
			get
			{
				return "sqlclr.clr_allocation_failure";
			}
		}

		// Token: 0x06018510 RID: 99600 RVA: 0x009239E8 File Offset: 0x00921BE8
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.AllocationSize = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.CriticalLevel = (SqlclrCriticalLevelMap)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
