using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B2D RID: 11053
	internal sealed class BrokerTransportConnectionClose : SqlExtendedEvent
	{
		// Token: 0x170086D1 RID: 34513
		// (get) Token: 0x0601AA63 RID: 109155 RVA: 0x0094B84E File Offset: 0x00949A4E
		// (set) Token: 0x0601AA64 RID: 109156 RVA: 0x0094B856 File Offset: 0x00949A56
		public SqlserverBrokerTransportConnectionStreamStatus StreamStatus { get; set; }

		// Token: 0x170086D2 RID: 34514
		// (get) Token: 0x0601AA65 RID: 109157 RVA: 0x0094B85F File Offset: 0x00949A5F
		// (set) Token: 0x0601AA66 RID: 109158 RVA: 0x0094B867 File Offset: 0x00949A67
		public Guid ConnectionId { get; set; }

		// Token: 0x170086D3 RID: 34515
		// (get) Token: 0x0601AA67 RID: 109159 RVA: 0x0094B870 File Offset: 0x00949A70
		// (set) Token: 0x0601AA68 RID: 109160 RVA: 0x0094B878 File Offset: 0x00949A78
		public string Error { get; set; }

		// Token: 0x170086D4 RID: 34516
		// (get) Token: 0x0601AA69 RID: 109161 RVA: 0x0094B881 File Offset: 0x00949A81
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transport_connection_close";
			}
		}

		// Token: 0x0601AA6A RID: 109162 RVA: 0x0094B888 File Offset: 0x00949A88
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.StreamStatus = (SqlserverBrokerTransportConnectionStreamStatus)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.ConnectionId = Guid.Parse(value);
				return;
			case 2:
				this.Error = value;
				return;
			default:
				return;
			}
		}
	}
}
