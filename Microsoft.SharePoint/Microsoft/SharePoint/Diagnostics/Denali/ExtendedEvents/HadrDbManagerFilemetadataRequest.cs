using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200293F RID: 10559
	internal sealed class HadrDbManagerFilemetadataRequest : SqlDenaliExtendedEvent
	{
		// Token: 0x17007BF0 RID: 31728
		// (get) Token: 0x060192F2 RID: 103154 RVA: 0x00932544 File Offset: 0x00930744
		// (set) Token: 0x060192F3 RID: 103155 RVA: 0x0093254C File Offset: 0x0093074C
		public SqlserverHadrMessageType MessageType { get; set; }

		// Token: 0x17007BF1 RID: 31729
		// (get) Token: 0x060192F4 RID: 103156 RVA: 0x00932555 File Offset: 0x00930755
		// (set) Token: 0x060192F5 RID: 103157 RVA: 0x0093255D File Offset: 0x0093075D
		public uint FileId { get; set; }

		// Token: 0x17007BF2 RID: 31730
		// (get) Token: 0x060192F6 RID: 103158 RVA: 0x00932566 File Offset: 0x00930766
		// (set) Token: 0x060192F7 RID: 103159 RVA: 0x0093256E File Offset: 0x0093076E
		public SqlserverHadrFileMetadataType FileType { get; set; }

		// Token: 0x17007BF3 RID: 31731
		// (get) Token: 0x060192F8 RID: 103160 RVA: 0x00932577 File Offset: 0x00930777
		// (set) Token: 0x060192F9 RID: 103161 RVA: 0x0093257F File Offset: 0x0093077F
		public uint Status { get; set; }

		// Token: 0x17007BF4 RID: 31732
		// (get) Token: 0x060192FA RID: 103162 RVA: 0x00932588 File Offset: 0x00930788
		// (set) Token: 0x060192FB RID: 103163 RVA: 0x00932590 File Offset: 0x00930790
		public uint FileCount { get; set; }

		// Token: 0x17007BF5 RID: 31733
		// (get) Token: 0x060192FC RID: 103164 RVA: 0x00932599 File Offset: 0x00930799
		// (set) Token: 0x060192FD RID: 103165 RVA: 0x009325A1 File Offset: 0x009307A1
		public Guid MessageLogId { get; set; }

		// Token: 0x17007BF6 RID: 31734
		// (get) Token: 0x060192FE RID: 103166 RVA: 0x009325AA File Offset: 0x009307AA
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_db_manager_filemetadata_request";
			}
		}

		// Token: 0x060192FF RID: 103167 RVA: 0x009325B4 File Offset: 0x009307B4
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.MessageType = (SqlserverHadrMessageType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.FileId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.FileType = (SqlserverHadrFileMetadataType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.Status = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.FileCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.MessageLogId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
