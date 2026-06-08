using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002946 RID: 10566
	internal sealed class HadrDbManagerStatusChange : SqlDenaliExtendedEvent
	{
		// Token: 0x17007C2D RID: 31789
		// (get) Token: 0x06019373 RID: 103283 RVA: 0x00932DC6 File Offset: 0x00930FC6
		// (set) Token: 0x06019374 RID: 103284 RVA: 0x00932DCE File Offset: 0x00930FCE
		public SqlserverHadrDatabaseReplicaStatusChange Reason { get; set; }

		// Token: 0x17007C2E RID: 31790
		// (get) Token: 0x06019375 RID: 103285 RVA: 0x00932DD7 File Offset: 0x00930FD7
		// (set) Token: 0x06019376 RID: 103286 RVA: 0x00932DDF File Offset: 0x00930FDF
		public Guid MessageLogId { get; set; }

		// Token: 0x17007C2F RID: 31791
		// (get) Token: 0x06019377 RID: 103287 RVA: 0x00932DE8 File Offset: 0x00930FE8
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_db_manager_status_change";
			}
		}

		// Token: 0x06019378 RID: 103288 RVA: 0x00932DF0 File Offset: 0x00930FF0
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Reason = (SqlserverHadrDatabaseReplicaStatusChange)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.MessageLogId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
