using System;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B3A RID: 11066
	internal sealed class BrokerTransportConnectionWinsockConnectAttempt : SqlExtendedEvent
	{
		// Token: 0x1700870B RID: 34571
		// (get) Token: 0x0601AAE4 RID: 109284 RVA: 0x0094C092 File Offset: 0x0094A292
		// (set) Token: 0x0601AAE5 RID: 109285 RVA: 0x0094C09A File Offset: 0x0094A29A
		public string Address { get; set; }

		// Token: 0x1700870C RID: 34572
		// (get) Token: 0x0601AAE6 RID: 109286 RVA: 0x0094C0A3 File Offset: 0x0094A2A3
		// (set) Token: 0x0601AAE7 RID: 109287 RVA: 0x0094C0AB File Offset: 0x0094A2AB
		public Guid ConnectionId { get; set; }

		// Token: 0x1700870D RID: 34573
		// (get) Token: 0x0601AAE8 RID: 109288 RVA: 0x0094C0B4 File Offset: 0x0094A2B4
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transport_connection_winsock_connect_attempt";
			}
		}

		// Token: 0x0601AAE9 RID: 109289 RVA: 0x0094C0BC File Offset: 0x0094A2BC
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Address = value;
				return;
			case 1:
				this.ConnectionId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
