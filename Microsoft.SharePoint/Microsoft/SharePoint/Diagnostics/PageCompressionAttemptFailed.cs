using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BB2 RID: 11186
	internal sealed class PageCompressionAttemptFailed : SqlExtendedEvent
	{
		// Token: 0x1700899C RID: 35228
		// (get) Token: 0x0601B07E RID: 110718 RVA: 0x00952025 File Offset: 0x00950225
		// (set) Token: 0x0601B07F RID: 110719 RVA: 0x0095202D File Offset: 0x0095022D
		public uint DatabaseId { get; set; }

		// Token: 0x1700899D RID: 35229
		// (get) Token: 0x0601B080 RID: 110720 RVA: 0x00952036 File Offset: 0x00950236
		// (set) Token: 0x0601B081 RID: 110721 RVA: 0x0095203E File Offset: 0x0095023E
		public ushort FileId { get; set; }

		// Token: 0x1700899E RID: 35230
		// (get) Token: 0x0601B082 RID: 110722 RVA: 0x00952047 File Offset: 0x00950247
		// (set) Token: 0x0601B083 RID: 110723 RVA: 0x0095204F File Offset: 0x0095024F
		public uint PageId { get; set; }

		// Token: 0x1700899F RID: 35231
		// (get) Token: 0x0601B084 RID: 110724 RVA: 0x00952058 File Offset: 0x00950258
		// (set) Token: 0x0601B085 RID: 110725 RVA: 0x00952060 File Offset: 0x00950260
		public ulong RowsetId { get; set; }

		// Token: 0x170089A0 RID: 35232
		// (get) Token: 0x0601B086 RID: 110726 RVA: 0x00952069 File Offset: 0x00950269
		// (set) Token: 0x0601B087 RID: 110727 RVA: 0x00952071 File Offset: 0x00950271
		public SqlserverPageCompressionFailureReason FailureReason { get; set; }

		// Token: 0x170089A1 RID: 35233
		// (get) Token: 0x0601B088 RID: 110728 RVA: 0x0095207A File Offset: 0x0095027A
		public override string EventName
		{
			get
			{
				return "sqlserver.page_compression_attempt_failed";
			}
		}

		// Token: 0x0601B089 RID: 110729 RVA: 0x00952084 File Offset: 0x00950284
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.FileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.PageId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.RowsetId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.FailureReason = (SqlserverPageCompressionFailureReason)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
