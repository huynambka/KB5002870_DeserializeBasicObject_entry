using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B29 RID: 11049
	internal sealed class BrokerTransmitterServiceReclassify : SqlExtendedEvent
	{
		// Token: 0x170086B5 RID: 34485
		// (get) Token: 0x0601AA27 RID: 109095 RVA: 0x0094B456 File Offset: 0x00949656
		// (set) Token: 0x0601AA28 RID: 109096 RVA: 0x0094B45E File Offset: 0x0094965E
		public ulong ServiceId { get; set; }

		// Token: 0x170086B6 RID: 34486
		// (get) Token: 0x0601AA29 RID: 109097 RVA: 0x0094B467 File Offset: 0x00949667
		// (set) Token: 0x0601AA2A RID: 109098 RVA: 0x0094B46F File Offset: 0x0094966F
		public string ToServiceName { get; set; }

		// Token: 0x170086B7 RID: 34487
		// (get) Token: 0x0601AA2B RID: 109099 RVA: 0x0094B478 File Offset: 0x00949678
		// (set) Token: 0x0601AA2C RID: 109100 RVA: 0x0094B480 File Offset: 0x00949680
		public string ToBrokerInstance { get; set; }

		// Token: 0x170086B8 RID: 34488
		// (get) Token: 0x0601AA2D RID: 109101 RVA: 0x0094B489 File Offset: 0x00949689
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmitter_service_reclassify";
			}
		}

		// Token: 0x0601AA2E RID: 109102 RVA: 0x0094B490 File Offset: 0x00949690
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.ServiceId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.ToServiceName = value;
				return;
			case 2:
				this.ToBrokerInstance = value;
				return;
			default:
				return;
			}
		}
	}
}
