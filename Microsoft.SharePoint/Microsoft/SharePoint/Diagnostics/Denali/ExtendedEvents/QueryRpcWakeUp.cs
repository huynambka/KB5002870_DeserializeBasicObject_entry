using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A28 RID: 10792
	internal sealed class QueryRpcWakeUp : SqlDenaliExtendedEvent
	{
		// Token: 0x17008201 RID: 33281
		// (get) Token: 0x06019FFD RID: 106493 RVA: 0x009405E1 File Offset: 0x0093E7E1
		// (set) Token: 0x06019FFE RID: 106494 RVA: 0x009405E9 File Offset: 0x0093E7E9
		public bool InCloneLoop { get; set; }

		// Token: 0x17008202 RID: 33282
		// (get) Token: 0x06019FFF RID: 106495 RVA: 0x009405F2 File Offset: 0x0093E7F2
		// (set) Token: 0x0601A000 RID: 106496 RVA: 0x009405FA File Offset: 0x0093E7FA
		public bool UseLocalRowset { get; set; }

		// Token: 0x17008203 RID: 33283
		// (get) Token: 0x0601A001 RID: 106497 RVA: 0x00940603 File Offset: 0x0093E803
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_wake_up";
			}
		}

		// Token: 0x0601A002 RID: 106498 RVA: 0x0094060C File Offset: 0x0093E80C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.InCloneLoop = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.UseLocalRowset = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
