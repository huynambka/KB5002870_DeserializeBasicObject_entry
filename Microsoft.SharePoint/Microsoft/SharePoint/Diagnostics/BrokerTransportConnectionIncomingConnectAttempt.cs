using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B32 RID: 11058
	internal sealed class BrokerTransportConnectionIncomingConnectAttempt : SqlExtendedEvent
	{
		// Token: 0x170086E6 RID: 34534
		// (get) Token: 0x0601AA92 RID: 109202 RVA: 0x0094BB4A File Offset: 0x00949D4A
		// (set) Token: 0x0601AA93 RID: 109203 RVA: 0x0094BB52 File Offset: 0x00949D52
		public SqlserverBrokerTransportConnectionEndpointType EndpointType { get; set; }

		// Token: 0x170086E7 RID: 34535
		// (get) Token: 0x0601AA94 RID: 109204 RVA: 0x0094BB5B File Offset: 0x00949D5B
		// (set) Token: 0x0601AA95 RID: 109205 RVA: 0x0094BB63 File Offset: 0x00949D63
		public string Address { get; set; }

		// Token: 0x170086E8 RID: 34536
		// (get) Token: 0x0601AA96 RID: 109206 RVA: 0x0094BB6C File Offset: 0x00949D6C
		// (set) Token: 0x0601AA97 RID: 109207 RVA: 0x0094BB74 File Offset: 0x00949D74
		public Guid ConnectionId { get; set; }

		// Token: 0x170086E9 RID: 34537
		// (get) Token: 0x0601AA98 RID: 109208 RVA: 0x0094BB7D File Offset: 0x00949D7D
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transport_connection_incoming_connect_attempt";
			}
		}

		// Token: 0x0601AA99 RID: 109209 RVA: 0x0094BB84 File Offset: 0x00949D84
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.EndpointType = (SqlserverBrokerTransportConnectionEndpointType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Address = value;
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
