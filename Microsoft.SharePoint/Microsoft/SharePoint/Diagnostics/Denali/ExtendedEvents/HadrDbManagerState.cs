using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002945 RID: 10565
	internal sealed class HadrDbManagerState : SqlDenaliExtendedEvent
	{
		// Token: 0x17007C24 RID: 31780
		// (get) Token: 0x06019360 RID: 103264 RVA: 0x00932C76 File Offset: 0x00930E76
		// (set) Token: 0x06019361 RID: 103265 RVA: 0x00932C7E File Offset: 0x00930E7E
		public bool Success { get; set; }

		// Token: 0x17007C25 RID: 31781
		// (get) Token: 0x06019362 RID: 103266 RVA: 0x00932C87 File Offset: 0x00930E87
		// (set) Token: 0x06019363 RID: 103267 RVA: 0x00932C8F File Offset: 0x00930E8F
		public SqlserverHadrDbMgrState CurrentState { get; set; }

		// Token: 0x17007C26 RID: 31782
		// (get) Token: 0x06019364 RID: 103268 RVA: 0x00932C98 File Offset: 0x00930E98
		// (set) Token: 0x06019365 RID: 103269 RVA: 0x00932CA0 File Offset: 0x00930EA0
		public SqlserverHadrDbMgrState ProposedState { get; set; }

		// Token: 0x17007C27 RID: 31783
		// (get) Token: 0x06019366 RID: 103270 RVA: 0x00932CA9 File Offset: 0x00930EA9
		// (set) Token: 0x06019367 RID: 103271 RVA: 0x00932CB1 File Offset: 0x00930EB1
		public SqlserverHadrDbMgrState TargetState { get; set; }

		// Token: 0x17007C28 RID: 31784
		// (get) Token: 0x06019368 RID: 103272 RVA: 0x00932CBA File Offset: 0x00930EBA
		// (set) Token: 0x06019369 RID: 103273 RVA: 0x00932CC2 File Offset: 0x00930EC2
		public SqlserverHadrDbMgrObjectType DbmgrObjectType { get; set; }

		// Token: 0x17007C29 RID: 31785
		// (get) Token: 0x0601936A RID: 103274 RVA: 0x00932CCB File Offset: 0x00930ECB
		// (set) Token: 0x0601936B RID: 103275 RVA: 0x00932CD3 File Offset: 0x00930ED3
		public Guid GroupId { get; set; }

		// Token: 0x17007C2A RID: 31786
		// (get) Token: 0x0601936C RID: 103276 RVA: 0x00932CDC File Offset: 0x00930EDC
		// (set) Token: 0x0601936D RID: 103277 RVA: 0x00932CE4 File Offset: 0x00930EE4
		public Guid ReplicaId { get; set; }

		// Token: 0x17007C2B RID: 31787
		// (get) Token: 0x0601936E RID: 103278 RVA: 0x00932CED File Offset: 0x00930EED
		// (set) Token: 0x0601936F RID: 103279 RVA: 0x00932CF5 File Offset: 0x00930EF5
		public Guid AgDatabaseId { get; set; }

		// Token: 0x17007C2C RID: 31788
		// (get) Token: 0x06019370 RID: 103280 RVA: 0x00932CFE File Offset: 0x00930EFE
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_db_manager_state";
			}
		}

		// Token: 0x06019371 RID: 103281 RVA: 0x00932D08 File Offset: 0x00930F08
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Success = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.CurrentState = (SqlserverHadrDbMgrState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.ProposedState = (SqlserverHadrDbMgrState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.TargetState = (SqlserverHadrDbMgrState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.DbmgrObjectType = (SqlserverHadrDbMgrObjectType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.GroupId = Guid.Parse(value);
				return;
			case 6:
				this.ReplicaId = Guid.Parse(value);
				return;
			case 7:
				this.AgDatabaseId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
