using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B2C RID: 11052
	internal sealed class BrokerTransportConnectionActionFire : SqlExtendedEvent
	{
		// Token: 0x170086CD RID: 34509
		// (get) Token: 0x0601AA5A RID: 109146 RVA: 0x0094B7B8 File Offset: 0x009499B8
		// (set) Token: 0x0601AA5B RID: 109147 RVA: 0x0094B7C0 File Offset: 0x009499C0
		public SqlserverBrokerTransportConnectionEvent Event { get; set; }

		// Token: 0x170086CE RID: 34510
		// (get) Token: 0x0601AA5C RID: 109148 RVA: 0x0094B7C9 File Offset: 0x009499C9
		// (set) Token: 0x0601AA5D RID: 109149 RVA: 0x0094B7D1 File Offset: 0x009499D1
		public SqlserverBrokerTransportConnectionAction Action { get; set; }

		// Token: 0x170086CF RID: 34511
		// (get) Token: 0x0601AA5E RID: 109150 RVA: 0x0094B7DA File Offset: 0x009499DA
		// (set) Token: 0x0601AA5F RID: 109151 RVA: 0x0094B7E2 File Offset: 0x009499E2
		public Guid ConnectionId { get; set; }

		// Token: 0x170086D0 RID: 34512
		// (get) Token: 0x0601AA60 RID: 109152 RVA: 0x0094B7EB File Offset: 0x009499EB
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transport_connection_action_fire";
			}
		}

		// Token: 0x0601AA61 RID: 109153 RVA: 0x0094B7F4 File Offset: 0x009499F4
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Event = (SqlserverBrokerTransportConnectionEvent)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Action = (SqlserverBrokerTransportConnectionAction)Convert.ToInt32(value, CultureInfo.InvariantCulture);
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
