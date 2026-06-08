using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B30 RID: 11056
	internal sealed class BrokerTransportConnectionEventBegin : SqlExtendedEvent
	{
		// Token: 0x170086DE RID: 34526
		// (get) Token: 0x0601AA80 RID: 109184 RVA: 0x0094BA20 File Offset: 0x00949C20
		// (set) Token: 0x0601AA81 RID: 109185 RVA: 0x0094BA28 File Offset: 0x00949C28
		public SqlserverBrokerTransportConnectionEvent Event { get; set; }

		// Token: 0x170086DF RID: 34527
		// (get) Token: 0x0601AA82 RID: 109186 RVA: 0x0094BA31 File Offset: 0x00949C31
		// (set) Token: 0x0601AA83 RID: 109187 RVA: 0x0094BA39 File Offset: 0x00949C39
		public SqlserverBrokerTransportConnectionState State { get; set; }

		// Token: 0x170086E0 RID: 34528
		// (get) Token: 0x0601AA84 RID: 109188 RVA: 0x0094BA42 File Offset: 0x00949C42
		// (set) Token: 0x0601AA85 RID: 109189 RVA: 0x0094BA4A File Offset: 0x00949C4A
		public Guid ConnectionId { get; set; }

		// Token: 0x170086E1 RID: 34529
		// (get) Token: 0x0601AA86 RID: 109190 RVA: 0x0094BA53 File Offset: 0x00949C53
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transport_connection_event_begin";
			}
		}

		// Token: 0x0601AA87 RID: 109191 RVA: 0x0094BA5C File Offset: 0x00949C5C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Event = (SqlserverBrokerTransportConnectionEvent)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.State = (SqlserverBrokerTransportConnectionState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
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
