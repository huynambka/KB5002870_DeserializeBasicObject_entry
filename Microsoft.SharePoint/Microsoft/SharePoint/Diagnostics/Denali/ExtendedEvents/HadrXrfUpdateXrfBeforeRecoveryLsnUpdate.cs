using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002974 RID: 10612
	internal sealed class HadrXrfUpdateXrfBeforeRecoveryLsnUpdate : SqlDenaliExtendedEvent
	{
		// Token: 0x17007D2A RID: 32042
		// (get) Token: 0x0601959B RID: 103835 RVA: 0x009351C5 File Offset: 0x009333C5
		// (set) Token: 0x0601959C RID: 103836 RVA: 0x009351CD File Offset: 0x009333CD
		public int DbId { get; set; }

		// Token: 0x17007D2B RID: 32043
		// (get) Token: 0x0601959D RID: 103837 RVA: 0x009351D6 File Offset: 0x009333D6
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_xrf_updateXrf_before_recoveryLsn_update";
			}
		}

		// Token: 0x0601959E RID: 103838 RVA: 0x009351E0 File Offset: 0x009333E0
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.DbId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
		}
	}
}
