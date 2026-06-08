using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002944 RID: 10564
	internal sealed class HadrDbManagerScanControl : SqlDenaliExtendedEvent
	{
		// Token: 0x17007C1D RID: 31773
		// (get) Token: 0x06019351 RID: 103249 RVA: 0x00932B76 File Offset: 0x00930D76
		// (set) Token: 0x06019352 RID: 103250 RVA: 0x00932B7E File Offset: 0x00930D7E
		public uint DatabaseId { get; set; }

		// Token: 0x17007C1E RID: 31774
		// (get) Token: 0x06019353 RID: 103251 RVA: 0x00932B87 File Offset: 0x00930D87
		// (set) Token: 0x06019354 RID: 103252 RVA: 0x00932B8F File Offset: 0x00930D8F
		public SqlserverHadrDbMgrEnableDisable ScanStatus { get; set; }

		// Token: 0x17007C1F RID: 31775
		// (get) Token: 0x06019355 RID: 103253 RVA: 0x00932B98 File Offset: 0x00930D98
		// (set) Token: 0x06019356 RID: 103254 RVA: 0x00932BA0 File Offset: 0x00930DA0
		public SqlserverHadrDbMgrShutdown ShutdownType { get; set; }

		// Token: 0x17007C20 RID: 31776
		// (get) Token: 0x06019357 RID: 103255 RVA: 0x00932BA9 File Offset: 0x00930DA9
		// (set) Token: 0x06019358 RID: 103256 RVA: 0x00932BB1 File Offset: 0x00930DB1
		public Guid GroupId { get; set; }

		// Token: 0x17007C21 RID: 31777
		// (get) Token: 0x06019359 RID: 103257 RVA: 0x00932BBA File Offset: 0x00930DBA
		// (set) Token: 0x0601935A RID: 103258 RVA: 0x00932BC2 File Offset: 0x00930DC2
		public Guid ReplicaId { get; set; }

		// Token: 0x17007C22 RID: 31778
		// (get) Token: 0x0601935B RID: 103259 RVA: 0x00932BCB File Offset: 0x00930DCB
		// (set) Token: 0x0601935C RID: 103260 RVA: 0x00932BD3 File Offset: 0x00930DD3
		public Guid AgDatabaseId { get; set; }

		// Token: 0x17007C23 RID: 31779
		// (get) Token: 0x0601935D RID: 103261 RVA: 0x00932BDC File Offset: 0x00930DDC
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_db_manager_scan_control";
			}
		}

		// Token: 0x0601935E RID: 103262 RVA: 0x00932BE4 File Offset: 0x00930DE4
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.ScanStatus = (SqlserverHadrDbMgrEnableDisable)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.ShutdownType = (SqlserverHadrDbMgrShutdown)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.GroupId = Guid.Parse(value);
				return;
			case 4:
				this.ReplicaId = Guid.Parse(value);
				return;
			case 5:
				this.AgDatabaseId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
