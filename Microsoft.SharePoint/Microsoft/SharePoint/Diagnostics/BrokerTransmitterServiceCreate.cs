using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B27 RID: 11047
	internal sealed class BrokerTransmitterServiceCreate : SqlExtendedEvent
	{
		// Token: 0x170086A4 RID: 34468
		// (get) Token: 0x0601AA03 RID: 109059 RVA: 0x0094B1F5 File Offset: 0x009493F5
		// (set) Token: 0x0601AA04 RID: 109060 RVA: 0x0094B1FD File Offset: 0x009493FD
		public long ServiceAddress { get; set; }

		// Token: 0x170086A5 RID: 34469
		// (get) Token: 0x0601AA05 RID: 109061 RVA: 0x0094B206 File Offset: 0x00949406
		// (set) Token: 0x0601AA06 RID: 109062 RVA: 0x0094B20E File Offset: 0x0094940E
		public ulong ServiceId { get; set; }

		// Token: 0x170086A6 RID: 34470
		// (get) Token: 0x0601AA07 RID: 109063 RVA: 0x0094B217 File Offset: 0x00949417
		// (set) Token: 0x0601AA08 RID: 109064 RVA: 0x0094B21F File Offset: 0x0094941F
		public int RouteType { get; set; }

		// Token: 0x170086A7 RID: 34471
		// (get) Token: 0x0601AA09 RID: 109065 RVA: 0x0094B228 File Offset: 0x00949428
		// (set) Token: 0x0601AA0A RID: 109066 RVA: 0x0094B230 File Offset: 0x00949430
		public ulong AsbId { get; set; }

		// Token: 0x170086A8 RID: 34472
		// (get) Token: 0x0601AA0B RID: 109067 RVA: 0x0094B239 File Offset: 0x00949439
		// (set) Token: 0x0601AA0C RID: 109068 RVA: 0x0094B241 File Offset: 0x00949441
		public uint DatabaseId { get; set; }

		// Token: 0x170086A9 RID: 34473
		// (get) Token: 0x0601AA0D RID: 109069 RVA: 0x0094B24A File Offset: 0x0094944A
		// (set) Token: 0x0601AA0E RID: 109070 RVA: 0x0094B252 File Offset: 0x00949452
		public Guid DialogId { get; set; }

		// Token: 0x170086AA RID: 34474
		// (get) Token: 0x0601AA0F RID: 109071 RVA: 0x0094B25B File Offset: 0x0094945B
		// (set) Token: 0x0601AA10 RID: 109072 RVA: 0x0094B263 File Offset: 0x00949463
		public string ToServiceName { get; set; }

		// Token: 0x170086AB RID: 34475
		// (get) Token: 0x0601AA11 RID: 109073 RVA: 0x0094B26C File Offset: 0x0094946C
		// (set) Token: 0x0601AA12 RID: 109074 RVA: 0x0094B274 File Offset: 0x00949474
		public string ToBrokerInstance { get; set; }

		// Token: 0x170086AC RID: 34476
		// (get) Token: 0x0601AA13 RID: 109075 RVA: 0x0094B27D File Offset: 0x0094947D
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmitter_service_create";
			}
		}

		// Token: 0x0601AA14 RID: 109076 RVA: 0x0094B284 File Offset: 0x00949484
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
				this.RouteType = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.AsbId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.DialogId = Guid.Parse(value);
				return;
			case 6:
				this.ToServiceName = value;
				return;
			case 7:
				this.ToBrokerInstance = value;
				return;
			default:
				return;
			}
		}
	}
}
