using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029D1 RID: 10705
	internal sealed class PageCompressionAttemptFailed : SqlDenaliExtendedEvent
	{
		// Token: 0x17008026 RID: 32806
		// (get) Token: 0x06019BF0 RID: 105456 RVA: 0x0093C115 File Offset: 0x0093A315
		// (set) Token: 0x06019BF1 RID: 105457 RVA: 0x0093C11D File Offset: 0x0093A31D
		public uint DatabaseId { get; set; }

		// Token: 0x17008027 RID: 32807
		// (get) Token: 0x06019BF2 RID: 105458 RVA: 0x0093C126 File Offset: 0x0093A326
		// (set) Token: 0x06019BF3 RID: 105459 RVA: 0x0093C12E File Offset: 0x0093A32E
		public ushort FileId { get; set; }

		// Token: 0x17008028 RID: 32808
		// (get) Token: 0x06019BF4 RID: 105460 RVA: 0x0093C137 File Offset: 0x0093A337
		// (set) Token: 0x06019BF5 RID: 105461 RVA: 0x0093C13F File Offset: 0x0093A33F
		public uint PageId { get; set; }

		// Token: 0x17008029 RID: 32809
		// (get) Token: 0x06019BF6 RID: 105462 RVA: 0x0093C148 File Offset: 0x0093A348
		// (set) Token: 0x06019BF7 RID: 105463 RVA: 0x0093C150 File Offset: 0x0093A350
		public ulong RowsetId { get; set; }

		// Token: 0x1700802A RID: 32810
		// (get) Token: 0x06019BF8 RID: 105464 RVA: 0x0093C159 File Offset: 0x0093A359
		// (set) Token: 0x06019BF9 RID: 105465 RVA: 0x0093C161 File Offset: 0x0093A361
		public SqlserverPageCompressionFailureReason FailureReason { get; set; }

		// Token: 0x1700802B RID: 32811
		// (get) Token: 0x06019BFA RID: 105466 RVA: 0x0093C16A File Offset: 0x0093A36A
		public override string EventName
		{
			get
			{
				return "sqlserver.page_compression_attempt_failed";
			}
		}

		// Token: 0x06019BFB RID: 105467 RVA: 0x0093C174 File Offset: 0x0093A374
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
