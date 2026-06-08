using System;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B3C RID: 11068
	internal sealed class BrokerTransportConnectionWinsockConnectSuccess : SqlExtendedEvent
	{
		// Token: 0x17008712 RID: 34578
		// (get) Token: 0x0601AAF4 RID: 109300 RVA: 0x0094C176 File Offset: 0x0094A376
		// (set) Token: 0x0601AAF5 RID: 109301 RVA: 0x0094C17E File Offset: 0x0094A37E
		public string Address { get; set; }

		// Token: 0x17008713 RID: 34579
		// (get) Token: 0x0601AAF6 RID: 109302 RVA: 0x0094C187 File Offset: 0x0094A387
		// (set) Token: 0x0601AAF7 RID: 109303 RVA: 0x0094C18F File Offset: 0x0094A38F
		public Guid ConnectionId { get; set; }

		// Token: 0x17008714 RID: 34580
		// (get) Token: 0x0601AAF8 RID: 109304 RVA: 0x0094C198 File Offset: 0x0094A398
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transport_connection_winsock_connect_success";
			}
		}

		// Token: 0x0601AAF9 RID: 109305 RVA: 0x0094C1A0 File Offset: 0x0094A3A0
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
