using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A4C RID: 10828
	internal sealed class ServerStartStop : SqlDenaliExtendedEvent
	{
		// Token: 0x1700829F RID: 33439
		// (get) Token: 0x0601A15D RID: 106845 RVA: 0x00941CB5 File Offset: 0x0093FEB5
		// (set) Token: 0x0601A15E RID: 106846 RVA: 0x00941CBD File Offset: 0x0093FEBD
		public SqlserverServerStartStopOperation Operation { get; set; }

		// Token: 0x170082A0 RID: 33440
		// (get) Token: 0x0601A15F RID: 106847 RVA: 0x00941CC6 File Offset: 0x0093FEC6
		// (set) Token: 0x0601A160 RID: 106848 RVA: 0x00941CCE File Offset: 0x0093FECE
		public bool Success { get; set; }

		// Token: 0x170082A1 RID: 33441
		// (get) Token: 0x0601A161 RID: 106849 RVA: 0x00941CD7 File Offset: 0x0093FED7
		public override string EventName
		{
			get
			{
				return "sqlserver.server_start_stop";
			}
		}

		// Token: 0x0601A162 RID: 106850 RVA: 0x00941CE0 File Offset: 0x0093FEE0
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Operation = (SqlserverServerStartStopOperation)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Success = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
