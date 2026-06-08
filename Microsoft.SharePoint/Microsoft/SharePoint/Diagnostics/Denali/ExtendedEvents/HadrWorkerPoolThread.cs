using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200296C RID: 10604
	internal sealed class HadrWorkerPoolThread : SqlDenaliExtendedEvent
	{
		// Token: 0x17007D17 RID: 32023
		// (get) Token: 0x0601956D RID: 103789 RVA: 0x00934F13 File Offset: 0x00933113
		// (set) Token: 0x0601956E RID: 103790 RVA: 0x00934F1B File Offset: 0x0093311B
		public uint ThreadId { get; set; }

		// Token: 0x17007D18 RID: 32024
		// (get) Token: 0x0601956F RID: 103791 RVA: 0x00934F24 File Offset: 0x00933124
		// (set) Token: 0x06019570 RID: 103792 RVA: 0x00934F2C File Offset: 0x0093312C
		public uint Status { get; set; }

		// Token: 0x17007D19 RID: 32025
		// (get) Token: 0x06019571 RID: 103793 RVA: 0x00934F35 File Offset: 0x00933135
		// (set) Token: 0x06019572 RID: 103794 RVA: 0x00934F3D File Offset: 0x0093313D
		public SqlserverHadrThreadPoolTaskState Action { get; set; }

		// Token: 0x17007D1A RID: 32026
		// (get) Token: 0x06019573 RID: 103795 RVA: 0x00934F46 File Offset: 0x00933146
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_worker_pool_thread";
			}
		}

		// Token: 0x06019574 RID: 103796 RVA: 0x00934F50 File Offset: 0x00933150
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.ThreadId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Status = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.Action = (SqlserverHadrThreadPoolTaskState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
