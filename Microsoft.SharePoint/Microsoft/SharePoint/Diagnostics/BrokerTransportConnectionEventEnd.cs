using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B31 RID: 11057
	internal sealed class BrokerTransportConnectionEventEnd : SqlExtendedEvent
	{
		// Token: 0x170086E2 RID: 34530
		// (get) Token: 0x0601AA89 RID: 109193 RVA: 0x0094BAB6 File Offset: 0x00949CB6
		// (set) Token: 0x0601AA8A RID: 109194 RVA: 0x0094BABE File Offset: 0x00949CBE
		public SqlserverBrokerTransportConnectionEvent Event { get; set; }

		// Token: 0x170086E3 RID: 34531
		// (get) Token: 0x0601AA8B RID: 109195 RVA: 0x0094BAC7 File Offset: 0x00949CC7
		// (set) Token: 0x0601AA8C RID: 109196 RVA: 0x0094BACF File Offset: 0x00949CCF
		public SqlserverBrokerTransportConnectionState State { get; set; }

		// Token: 0x170086E4 RID: 34532
		// (get) Token: 0x0601AA8D RID: 109197 RVA: 0x0094BAD8 File Offset: 0x00949CD8
		// (set) Token: 0x0601AA8E RID: 109198 RVA: 0x0094BAE0 File Offset: 0x00949CE0
		public Guid ConnectionId { get; set; }

		// Token: 0x170086E5 RID: 34533
		// (get) Token: 0x0601AA8F RID: 109199 RVA: 0x0094BAE9 File Offset: 0x00949CE9
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transport_connection_event_end";
			}
		}

		// Token: 0x0601AA90 RID: 109200 RVA: 0x0094BAF0 File Offset: 0x00949CF0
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
