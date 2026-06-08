using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A5F RID: 10847
	internal sealed class SqlBatchStarting : SqlDenaliExtendedEvent
	{
		// Token: 0x1700832A RID: 33578
		// (get) Token: 0x0601A286 RID: 107142 RVA: 0x009430FF File Offset: 0x009412FF
		// (set) Token: 0x0601A287 RID: 107143 RVA: 0x00943107 File Offset: 0x00941307
		public string BatchText { get; set; }

		// Token: 0x1700832B RID: 33579
		// (get) Token: 0x0601A288 RID: 107144 RVA: 0x00943110 File Offset: 0x00941310
		public override string EventName
		{
			get
			{
				return "sqlserver.sql_batch_starting";
			}
		}

		// Token: 0x0601A289 RID: 107145 RVA: 0x00943118 File Offset: 0x00941318
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.BatchText = value;
		}
	}
}
