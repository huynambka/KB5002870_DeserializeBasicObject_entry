using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B93 RID: 11155
	internal sealed class FilestreamFileIoResponse : SqlExtendedEvent
	{
		// Token: 0x17008896 RID: 34966
		// (get) Token: 0x0601AE53 RID: 110163 RVA: 0x0094F9DA File Offset: 0x0094DBDA
		// (set) Token: 0x0601AE54 RID: 110164 RVA: 0x0094F9E2 File Offset: 0x0094DBE2
		public uint Status { get; set; }

		// Token: 0x17008897 RID: 34967
		// (get) Token: 0x0601AE55 RID: 110165 RVA: 0x0094F9EB File Offset: 0x0094DBEB
		// (set) Token: 0x0601AE56 RID: 110166 RVA: 0x0094F9F3 File Offset: 0x0094DBF3
		public bool Satisfied { get; set; }

		// Token: 0x17008898 RID: 34968
		// (get) Token: 0x0601AE57 RID: 110167 RVA: 0x0094F9FC File Offset: 0x0094DBFC
		// (set) Token: 0x0601AE58 RID: 110168 RVA: 0x0094FA04 File Offset: 0x0094DC04
		public string WorkitemDescription { get; set; }

		// Token: 0x17008899 RID: 34969
		// (get) Token: 0x0601AE59 RID: 110169 RVA: 0x0094FA0D File Offset: 0x0094DC0D
		// (set) Token: 0x0601AE5A RID: 110170 RVA: 0x0094FA15 File Offset: 0x0094DC15
		public byte[] TransactionId { get; set; }

		// Token: 0x1700889A RID: 34970
		// (get) Token: 0x0601AE5B RID: 110171 RVA: 0x0094FA1E File Offset: 0x0094DC1E
		// (set) Token: 0x0601AE5C RID: 110172 RVA: 0x0094FA26 File Offset: 0x0094DC26
		public string CorrelationIds { get; set; }

		// Token: 0x1700889B RID: 34971
		// (get) Token: 0x0601AE5D RID: 110173 RVA: 0x0094FA2F File Offset: 0x0094DC2F
		// (set) Token: 0x0601AE5E RID: 110174 RVA: 0x0094FA37 File Offset: 0x0094DC37
		public string LogicalPath { get; set; }

		// Token: 0x1700889C RID: 34972
		// (get) Token: 0x0601AE5F RID: 110175 RVA: 0x0094FA40 File Offset: 0x0094DC40
		// (set) Token: 0x0601AE60 RID: 110176 RVA: 0x0094FA48 File Offset: 0x0094DC48
		public string PhysicalPath { get; set; }

		// Token: 0x1700889D RID: 34973
		// (get) Token: 0x0601AE61 RID: 110177 RVA: 0x0094FA51 File Offset: 0x0094DC51
		// (set) Token: 0x0601AE62 RID: 110178 RVA: 0x0094FA59 File Offset: 0x0094DC59
		public string OriginalPath { get; set; }

		// Token: 0x1700889E RID: 34974
		// (get) Token: 0x0601AE63 RID: 110179 RVA: 0x0094FA62 File Offset: 0x0094DC62
		public override string EventName
		{
			get
			{
				return "sqlserver.filestream_file_io_response";
			}
		}

		// Token: 0x0601AE64 RID: 110180 RVA: 0x0094FA6C File Offset: 0x0094DC6C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Status = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Satisfied = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.WorkitemDescription = value;
				return;
			case 3:
				this.TransactionId = SqlExtendedEvent.ConvertStringToByteArray(value);
				return;
			case 4:
				this.CorrelationIds = value;
				return;
			case 5:
				this.LogicalPath = value;
				return;
			case 6:
				this.PhysicalPath = value;
				return;
			case 7:
				this.OriginalPath = value;
				return;
			default:
				return;
			}
		}
	}
}
