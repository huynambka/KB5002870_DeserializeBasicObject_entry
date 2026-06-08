using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A6B RID: 10859
	internal sealed class UncachedSqlBatchStatistics : SqlDenaliExtendedEvent
	{
		// Token: 0x17008371 RID: 33649
		// (get) Token: 0x0601A320 RID: 107296 RVA: 0x00943B2C File Offset: 0x00941D2C
		// (set) Token: 0x0601A321 RID: 107297 RVA: 0x00943B34 File Offset: 0x00941D34
		public string Statement { get; set; }

		// Token: 0x17008372 RID: 33650
		// (get) Token: 0x0601A322 RID: 107298 RVA: 0x00943B3D File Offset: 0x00941D3D
		public override string EventName
		{
			get
			{
				return "sqlserver.uncached_sql_batch_statistics";
			}
		}

		// Token: 0x0601A323 RID: 107299 RVA: 0x00943B44 File Offset: 0x00941D44
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.Statement = value;
		}
	}
}
