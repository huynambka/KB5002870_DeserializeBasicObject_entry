using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B28 RID: 11048
	internal sealed class BrokerTransmitterServiceMatch : SqlExtendedEvent
	{
		// Token: 0x170086AD RID: 34477
		// (get) Token: 0x0601AA16 RID: 109078 RVA: 0x0094B338 File Offset: 0x00949538
		// (set) Token: 0x0601AA17 RID: 109079 RVA: 0x0094B340 File Offset: 0x00949540
		public long ServiceAddress { get; set; }

		// Token: 0x170086AE RID: 34478
		// (get) Token: 0x0601AA18 RID: 109080 RVA: 0x0094B349 File Offset: 0x00949549
		// (set) Token: 0x0601AA19 RID: 109081 RVA: 0x0094B351 File Offset: 0x00949551
		public ulong ServiceId { get; set; }

		// Token: 0x170086AF RID: 34479
		// (get) Token: 0x0601AA1A RID: 109082 RVA: 0x0094B35A File Offset: 0x0094955A
		// (set) Token: 0x0601AA1B RID: 109083 RVA: 0x0094B362 File Offset: 0x00949562
		public ulong AsbId { get; set; }

		// Token: 0x170086B0 RID: 34480
		// (get) Token: 0x0601AA1C RID: 109084 RVA: 0x0094B36B File Offset: 0x0094956B
		// (set) Token: 0x0601AA1D RID: 109085 RVA: 0x0094B373 File Offset: 0x00949573
		public uint DatabaseId { get; set; }

		// Token: 0x170086B1 RID: 34481
		// (get) Token: 0x0601AA1E RID: 109086 RVA: 0x0094B37C File Offset: 0x0094957C
		// (set) Token: 0x0601AA1F RID: 109087 RVA: 0x0094B384 File Offset: 0x00949584
		public Guid DialogId { get; set; }

		// Token: 0x170086B2 RID: 34482
		// (get) Token: 0x0601AA20 RID: 109088 RVA: 0x0094B38D File Offset: 0x0094958D
		// (set) Token: 0x0601AA21 RID: 109089 RVA: 0x0094B395 File Offset: 0x00949595
		public string ToServiceName { get; set; }

		// Token: 0x170086B3 RID: 34483
		// (get) Token: 0x0601AA22 RID: 109090 RVA: 0x0094B39E File Offset: 0x0094959E
		// (set) Token: 0x0601AA23 RID: 109091 RVA: 0x0094B3A6 File Offset: 0x009495A6
		public string ToBrokerInstance { get; set; }

		// Token: 0x170086B4 RID: 34484
		// (get) Token: 0x0601AA24 RID: 109092 RVA: 0x0094B3AF File Offset: 0x009495AF
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmitter_service_match";
			}
		}

		// Token: 0x0601AA25 RID: 109093 RVA: 0x0094B3B8 File Offset: 0x009495B8
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.ServiceAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.ServiceId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.AsbId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.DialogId = Guid.Parse(value);
				return;
			case 5:
				this.ToServiceName = value;
				return;
			case 6:
				this.ToBrokerInstance = value;
				return;
			default:
				return;
			}
		}
	}
}
