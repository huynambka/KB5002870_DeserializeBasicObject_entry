using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BB3 RID: 11187
	internal sealed class PageCompressionTracing : SqlExtendedEvent
	{
		// Token: 0x170089A2 RID: 35234
		// (get) Token: 0x0601B08B RID: 110731 RVA: 0x0095210F File Offset: 0x0095030F
		// (set) Token: 0x0601B08C RID: 110732 RVA: 0x00952117 File Offset: 0x00950317
		public SqlserverEventOpcode Opcode { get; set; }

		// Token: 0x170089A3 RID: 35235
		// (get) Token: 0x0601B08D RID: 110733 RVA: 0x00952120 File Offset: 0x00950320
		// (set) Token: 0x0601B08E RID: 110734 RVA: 0x00952128 File Offset: 0x00950328
		public uint DatabaseId { get; set; }

		// Token: 0x170089A4 RID: 35236
		// (get) Token: 0x0601B08F RID: 110735 RVA: 0x00952131 File Offset: 0x00950331
		// (set) Token: 0x0601B090 RID: 110736 RVA: 0x00952139 File Offset: 0x00950339
		public ushort FileId { get; set; }

		// Token: 0x170089A5 RID: 35237
		// (get) Token: 0x0601B091 RID: 110737 RVA: 0x00952142 File Offset: 0x00950342
		// (set) Token: 0x0601B092 RID: 110738 RVA: 0x0095214A File Offset: 0x0095034A
		public uint PageId { get; set; }

		// Token: 0x170089A6 RID: 35238
		// (get) Token: 0x0601B093 RID: 110739 RVA: 0x00952153 File Offset: 0x00950353
		// (set) Token: 0x0601B094 RID: 110740 RVA: 0x0095215B File Offset: 0x0095035B
		public ulong RowsetId { get; set; }

		// Token: 0x170089A7 RID: 35239
		// (get) Token: 0x0601B095 RID: 110741 RVA: 0x00952164 File Offset: 0x00950364
		// (set) Token: 0x0601B096 RID: 110742 RVA: 0x0095216C File Offset: 0x0095036C
		public ulong CallDuration { get; set; }

		// Token: 0x170089A8 RID: 35240
		// (get) Token: 0x0601B097 RID: 110743 RVA: 0x00952175 File Offset: 0x00950375
		public override string EventName
		{
			get
			{
				return "sqlserver.page_compression_tracing";
			}
		}

		// Token: 0x0601B098 RID: 110744 RVA: 0x0095217C File Offset: 0x0095037C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Opcode = (SqlserverEventOpcode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.FileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.PageId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.RowsetId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.CallDuration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
