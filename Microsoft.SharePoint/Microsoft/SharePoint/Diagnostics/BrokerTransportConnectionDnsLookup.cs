using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B2F RID: 11055
	internal sealed class BrokerTransportConnectionDnsLookup : SqlExtendedEvent
	{
		// Token: 0x170086DA RID: 34522
		// (get) Token: 0x0601AA77 RID: 109175 RVA: 0x0094B994 File Offset: 0x00949B94
		// (set) Token: 0x0601AA78 RID: 109176 RVA: 0x0094B99C File Offset: 0x00949B9C
		public SqlserverBrokerTransportConnectionDnsLookupResult Result { get; set; }

		// Token: 0x170086DB RID: 34523
		// (get) Token: 0x0601AA79 RID: 109177 RVA: 0x0094B9A5 File Offset: 0x00949BA5
		// (set) Token: 0x0601AA7A RID: 109178 RVA: 0x0094B9AD File Offset: 0x00949BAD
		public string Error { get; set; }

		// Token: 0x170086DC RID: 34524
		// (get) Token: 0x0601AA7B RID: 109179 RVA: 0x0094B9B6 File Offset: 0x00949BB6
		// (set) Token: 0x0601AA7C RID: 109180 RVA: 0x0094B9BE File Offset: 0x00949BBE
		public Guid ConnectionId { get; set; }

		// Token: 0x170086DD RID: 34525
		// (get) Token: 0x0601AA7D RID: 109181 RVA: 0x0094B9C7 File Offset: 0x00949BC7
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transport_connection_dns_lookup";
			}
		}

		// Token: 0x0601AA7E RID: 109182 RVA: 0x0094B9D0 File Offset: 0x00949BD0
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Result = (SqlserverBrokerTransportConnectionDnsLookupResult)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Error = value;
				return;
			case 2:
				this.ConnectionId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
