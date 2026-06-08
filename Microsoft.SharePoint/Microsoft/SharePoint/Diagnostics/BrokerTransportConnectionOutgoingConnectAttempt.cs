using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B35 RID: 11061
	internal sealed class BrokerTransportConnectionOutgoingConnectAttempt : SqlExtendedEvent
	{
		// Token: 0x170086F0 RID: 34544
		// (get) Token: 0x0601AAA9 RID: 109225 RVA: 0x0094BCB4 File Offset: 0x00949EB4
		// (set) Token: 0x0601AAAA RID: 109226 RVA: 0x0094BCBC File Offset: 0x00949EBC
		public SqlserverBrokerTransportConnectionEndpointType EndpointType { get; set; }

		// Token: 0x170086F1 RID: 34545
		// (get) Token: 0x0601AAAB RID: 109227 RVA: 0x0094BCC5 File Offset: 0x00949EC5
		// (set) Token: 0x0601AAAC RID: 109228 RVA: 0x0094BCCD File Offset: 0x00949ECD
		public ushort Port { get; set; }

		// Token: 0x170086F2 RID: 34546
		// (get) Token: 0x0601AAAD RID: 109229 RVA: 0x0094BCD6 File Offset: 0x00949ED6
		// (set) Token: 0x0601AAAE RID: 109230 RVA: 0x0094BCDE File Offset: 0x00949EDE
		public string Address { get; set; }

		// Token: 0x170086F3 RID: 34547
		// (get) Token: 0x0601AAAF RID: 109231 RVA: 0x0094BCE7 File Offset: 0x00949EE7
		// (set) Token: 0x0601AAB0 RID: 109232 RVA: 0x0094BCEF File Offset: 0x00949EEF
		public Guid ConnectionId { get; set; }

		// Token: 0x170086F4 RID: 34548
		// (get) Token: 0x0601AAB1 RID: 109233 RVA: 0x0094BCF8 File Offset: 0x00949EF8
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transport_connection_outgoing_connect_attempt";
			}
		}

		// Token: 0x0601AAB2 RID: 109234 RVA: 0x0094BD00 File Offset: 0x00949F00
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.EndpointType = (SqlserverBrokerTransportConnectionEndpointType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Port = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.Address = value;
				return;
			case 3:
				this.ConnectionId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
