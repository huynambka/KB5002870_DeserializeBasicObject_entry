using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A5E RID: 10846
	internal sealed class SqlBatchCompleted : SqlDenaliExtendedEvent
	{
		// Token: 0x17008321 RID: 33569
		// (get) Token: 0x0601A273 RID: 107123 RVA: 0x00942FAD File Offset: 0x009411AD
		// (set) Token: 0x0601A274 RID: 107124 RVA: 0x00942FB5 File Offset: 0x009411B5
		public ulong CpuTime { get; set; }

		// Token: 0x17008322 RID: 33570
		// (get) Token: 0x0601A275 RID: 107125 RVA: 0x00942FBE File Offset: 0x009411BE
		// (set) Token: 0x0601A276 RID: 107126 RVA: 0x00942FC6 File Offset: 0x009411C6
		public ulong Duration { get; set; }

		// Token: 0x17008323 RID: 33571
		// (get) Token: 0x0601A277 RID: 107127 RVA: 0x00942FCF File Offset: 0x009411CF
		// (set) Token: 0x0601A278 RID: 107128 RVA: 0x00942FD7 File Offset: 0x009411D7
		public ulong PhysicalReads { get; set; }

		// Token: 0x17008324 RID: 33572
		// (get) Token: 0x0601A279 RID: 107129 RVA: 0x00942FE0 File Offset: 0x009411E0
		// (set) Token: 0x0601A27A RID: 107130 RVA: 0x00942FE8 File Offset: 0x009411E8
		public ulong LogicalReads { get; set; }

		// Token: 0x17008325 RID: 33573
		// (get) Token: 0x0601A27B RID: 107131 RVA: 0x00942FF1 File Offset: 0x009411F1
		// (set) Token: 0x0601A27C RID: 107132 RVA: 0x00942FF9 File Offset: 0x009411F9
		public ulong Writes { get; set; }

		// Token: 0x17008326 RID: 33574
		// (get) Token: 0x0601A27D RID: 107133 RVA: 0x00943002 File Offset: 0x00941202
		// (set) Token: 0x0601A27E RID: 107134 RVA: 0x0094300A File Offset: 0x0094120A
		public ulong RowCount { get; set; }

		// Token: 0x17008327 RID: 33575
		// (get) Token: 0x0601A27F RID: 107135 RVA: 0x00943013 File Offset: 0x00941213
		// (set) Token: 0x0601A280 RID: 107136 RVA: 0x0094301B File Offset: 0x0094121B
		public SqlserverRpcReturnResult Result { get; set; }

		// Token: 0x17008328 RID: 33576
		// (get) Token: 0x0601A281 RID: 107137 RVA: 0x00943024 File Offset: 0x00941224
		// (set) Token: 0x0601A282 RID: 107138 RVA: 0x0094302C File Offset: 0x0094122C
		public string BatchText { get; set; }

		// Token: 0x17008329 RID: 33577
		// (get) Token: 0x0601A283 RID: 107139 RVA: 0x00943035 File Offset: 0x00941235
		public override string EventName
		{
			get
			{
				return "sqlserver.sql_batch_completed";
			}
		}

		// Token: 0x0601A284 RID: 107140 RVA: 0x0094303C File Offset: 0x0094123C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.CpuTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.PhysicalReads = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.LogicalReads = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.Writes = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.RowCount = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.Result = (SqlserverRpcReturnResult)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.BatchText = value;
				return;
			default:
				return;
			}
		}
	}
}
