using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002939 RID: 10553
	internal sealed class HadrDbManagerBackupSyncMsg : SqlDenaliExtendedEvent
	{
		// Token: 0x17007BC1 RID: 31681
		// (get) Token: 0x0601928E RID: 103054 RVA: 0x00931EC4 File Offset: 0x009300C4
		// (set) Token: 0x0601928F RID: 103055 RVA: 0x00931ECC File Offset: 0x009300CC
		public SqlserverHadrMessageType MessageType { get; set; }

		// Token: 0x17007BC2 RID: 31682
		// (get) Token: 0x06019290 RID: 103056 RVA: 0x00931ED5 File Offset: 0x009300D5
		// (set) Token: 0x06019291 RID: 103057 RVA: 0x00931EDD File Offset: 0x009300DD
		public uint MessageSubType { get; set; }

		// Token: 0x17007BC3 RID: 31683
		// (get) Token: 0x06019292 RID: 103058 RVA: 0x00931EE6 File Offset: 0x009300E6
		// (set) Token: 0x06019293 RID: 103059 RVA: 0x00931EEE File Offset: 0x009300EE
		public Guid MessageLogId { get; set; }

		// Token: 0x17007BC4 RID: 31684
		// (get) Token: 0x06019294 RID: 103060 RVA: 0x00931EF7 File Offset: 0x009300F7
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_db_manager_backup_sync_msg";
			}
		}

		// Token: 0x06019295 RID: 103061 RVA: 0x00931F00 File Offset: 0x00930100
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.MessageType = (SqlserverHadrMessageType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.MessageSubType = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.MessageLogId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
