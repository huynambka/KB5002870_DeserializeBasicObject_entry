using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A60 RID: 10848
	internal sealed class SqlExitInvoked : SqlDenaliExtendedEvent
	{
		// Token: 0x1700832C RID: 33580
		// (get) Token: 0x0601A28B RID: 107147 RVA: 0x0094313B File Offset: 0x0094133B
		// (set) Token: 0x0601A28C RID: 107148 RVA: 0x00943143 File Offset: 0x00941343
		public uint ExitCode { get; set; }

		// Token: 0x1700832D RID: 33581
		// (get) Token: 0x0601A28D RID: 107149 RVA: 0x0094314C File Offset: 0x0094134C
		// (set) Token: 0x0601A28E RID: 107150 RVA: 0x00943154 File Offset: 0x00941354
		public SqlserverSqlShutdownOption ShutdownOption { get; set; }

		// Token: 0x1700832E RID: 33582
		// (get) Token: 0x0601A28F RID: 107151 RVA: 0x0094315D File Offset: 0x0094135D
		public override string EventName
		{
			get
			{
				return "sqlserver.sql_exit_invoked";
			}
		}

		// Token: 0x0601A290 RID: 107152 RVA: 0x00943164 File Offset: 0x00941364
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.ExitCode = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.ShutdownOption = (SqlserverSqlShutdownOption)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
