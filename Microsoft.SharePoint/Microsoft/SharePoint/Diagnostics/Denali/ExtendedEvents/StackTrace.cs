using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A65 RID: 10853
	internal sealed class StackTrace : SqlDenaliExtendedEvent
	{
		// Token: 0x17008354 RID: 33620
		// (get) Token: 0x0601A2E0 RID: 107232 RVA: 0x00943709 File Offset: 0x00941909
		// (set) Token: 0x0601A2E1 RID: 107233 RVA: 0x00943711 File Offset: 0x00941911
		public SqlserverDumpOptions DumpOptions { get; set; }

		// Token: 0x17008355 RID: 33621
		// (get) Token: 0x0601A2E2 RID: 107234 RVA: 0x0094371A File Offset: 0x0094191A
		// (set) Token: 0x0601A2E3 RID: 107235 RVA: 0x00943722 File Offset: 0x00941922
		public SqlserverDumpBuckets BucketHint { get; set; }

		// Token: 0x17008356 RID: 33622
		// (get) Token: 0x0601A2E4 RID: 107236 RVA: 0x0094372B File Offset: 0x0094192B
		// (set) Token: 0x0601A2E5 RID: 107237 RVA: 0x00943733 File Offset: 0x00941933
		public string Message { get; set; }

		// Token: 0x17008357 RID: 33623
		// (get) Token: 0x0601A2E6 RID: 107238 RVA: 0x0094373C File Offset: 0x0094193C
		public override string EventName
		{
			get
			{
				return "sqlserver.stack_trace";
			}
		}

		// Token: 0x0601A2E7 RID: 107239 RVA: 0x00943744 File Offset: 0x00941944
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DumpOptions = (SqlserverDumpOptions)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.BucketHint = (SqlserverDumpBuckets)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.Message = value;
				return;
			default:
				return;
			}
		}
	}
}
