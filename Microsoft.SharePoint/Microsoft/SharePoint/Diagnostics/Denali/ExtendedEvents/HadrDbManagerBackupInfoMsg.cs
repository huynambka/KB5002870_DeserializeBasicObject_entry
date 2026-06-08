using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002938 RID: 10552
	internal sealed class HadrDbManagerBackupInfoMsg : SqlDenaliExtendedEvent
	{
		// Token: 0x17007BB9 RID: 31673
		// (get) Token: 0x0601927D RID: 103037 RVA: 0x00931DB2 File Offset: 0x0092FFB2
		// (set) Token: 0x0601927E RID: 103038 RVA: 0x00931DBA File Offset: 0x0092FFBA
		public SqlserverHadrMessageType MessageType { get; set; }

		// Token: 0x17007BBA RID: 31674
		// (get) Token: 0x0601927F RID: 103039 RVA: 0x00931DC3 File Offset: 0x0092FFC3
		// (set) Token: 0x06019280 RID: 103040 RVA: 0x00931DCB File Offset: 0x0092FFCB
		public uint MessageSubType { get; set; }

		// Token: 0x17007BBB RID: 31675
		// (get) Token: 0x06019281 RID: 103041 RVA: 0x00931DD4 File Offset: 0x0092FFD4
		// (set) Token: 0x06019282 RID: 103042 RVA: 0x00931DDC File Offset: 0x0092FFDC
		public uint Status { get; set; }

		// Token: 0x17007BBC RID: 31676
		// (get) Token: 0x06019283 RID: 103043 RVA: 0x00931DE5 File Offset: 0x0092FFE5
		// (set) Token: 0x06019284 RID: 103044 RVA: 0x00931DED File Offset: 0x0092FFED
		public string BackupLsn { get; set; }

		// Token: 0x17007BBD RID: 31677
		// (get) Token: 0x06019285 RID: 103045 RVA: 0x00931DF6 File Offset: 0x0092FFF6
		// (set) Token: 0x06019286 RID: 103046 RVA: 0x00931DFE File Offset: 0x0092FFFE
		public string OldestXactLsn { get; set; }

		// Token: 0x17007BBE RID: 31678
		// (get) Token: 0x06019287 RID: 103047 RVA: 0x00931E07 File Offset: 0x00930007
		// (set) Token: 0x06019288 RID: 103048 RVA: 0x00931E0F File Offset: 0x0093000F
		public string MinSkipLsn { get; set; }

		// Token: 0x17007BBF RID: 31679
		// (get) Token: 0x06019289 RID: 103049 RVA: 0x00931E18 File Offset: 0x00930018
		// (set) Token: 0x0601928A RID: 103050 RVA: 0x00931E20 File Offset: 0x00930020
		public Guid MessageLogId { get; set; }

		// Token: 0x17007BC0 RID: 31680
		// (get) Token: 0x0601928B RID: 103051 RVA: 0x00931E29 File Offset: 0x00930029
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_db_manager_backup_info_msg";
			}
		}

		// Token: 0x0601928C RID: 103052 RVA: 0x00931E30 File Offset: 0x00930030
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
				this.Status = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.BackupLsn = value;
				return;
			case 4:
				this.OldestXactLsn = value;
				return;
			case 5:
				this.MinSkipLsn = value;
				return;
			case 6:
				this.MessageLogId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
