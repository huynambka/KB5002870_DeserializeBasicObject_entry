using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002943 RID: 10563
	internal sealed class HadrDbManagerRedoControl : SqlDenaliExtendedEvent
	{
		// Token: 0x17007C15 RID: 31765
		// (get) Token: 0x06019340 RID: 103232 RVA: 0x00932A58 File Offset: 0x00930C58
		// (set) Token: 0x06019341 RID: 103233 RVA: 0x00932A60 File Offset: 0x00930C60
		public uint DatabaseId { get; set; }

		// Token: 0x17007C16 RID: 31766
		// (get) Token: 0x06019342 RID: 103234 RVA: 0x00932A69 File Offset: 0x00930C69
		// (set) Token: 0x06019343 RID: 103235 RVA: 0x00932A71 File Offset: 0x00930C71
		public SqlserverHadrDbMgrEnableDisable RedoStatus { get; set; }

		// Token: 0x17007C17 RID: 31767
		// (get) Token: 0x06019344 RID: 103236 RVA: 0x00932A7A File Offset: 0x00930C7A
		// (set) Token: 0x06019345 RID: 103237 RVA: 0x00932A82 File Offset: 0x00930C82
		public SqlserverHadrDbMgrShutdown ShutdownType { get; set; }

		// Token: 0x17007C18 RID: 31768
		// (get) Token: 0x06019346 RID: 103238 RVA: 0x00932A8B File Offset: 0x00930C8B
		// (set) Token: 0x06019347 RID: 103239 RVA: 0x00932A93 File Offset: 0x00930C93
		public string Stopat { get; set; }

		// Token: 0x17007C19 RID: 31769
		// (get) Token: 0x06019348 RID: 103240 RVA: 0x00932A9C File Offset: 0x00930C9C
		// (set) Token: 0x06019349 RID: 103241 RVA: 0x00932AA4 File Offset: 0x00930CA4
		public Guid GroupId { get; set; }

		// Token: 0x17007C1A RID: 31770
		// (get) Token: 0x0601934A RID: 103242 RVA: 0x00932AAD File Offset: 0x00930CAD
		// (set) Token: 0x0601934B RID: 103243 RVA: 0x00932AB5 File Offset: 0x00930CB5
		public Guid ReplicaId { get; set; }

		// Token: 0x17007C1B RID: 31771
		// (get) Token: 0x0601934C RID: 103244 RVA: 0x00932ABE File Offset: 0x00930CBE
		// (set) Token: 0x0601934D RID: 103245 RVA: 0x00932AC6 File Offset: 0x00930CC6
		public Guid AgDatabaseId { get; set; }

		// Token: 0x17007C1C RID: 31772
		// (get) Token: 0x0601934E RID: 103246 RVA: 0x00932ACF File Offset: 0x00930CCF
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_db_manager_redo_control";
			}
		}

		// Token: 0x0601934F RID: 103247 RVA: 0x00932AD8 File Offset: 0x00930CD8
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.RedoStatus = (SqlserverHadrDbMgrEnableDisable)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.ShutdownType = (SqlserverHadrDbMgrShutdown)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.Stopat = value;
				return;
			case 4:
				this.GroupId = Guid.Parse(value);
				return;
			case 5:
				this.ReplicaId = Guid.Parse(value);
				return;
			case 6:
				this.AgDatabaseId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
