using System;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B3B RID: 11067
	internal sealed class BrokerTransportConnectionWinsockConnectFail : SqlExtendedEvent
	{
		// Token: 0x1700870E RID: 34574
		// (get) Token: 0x0601AAEB RID: 109291 RVA: 0x0094C0F6 File Offset: 0x0094A2F6
		// (set) Token: 0x0601AAEC RID: 109292 RVA: 0x0094C0FE File Offset: 0x0094A2FE
		public string Error { get; set; }

		// Token: 0x1700870F RID: 34575
		// (get) Token: 0x0601AAED RID: 109293 RVA: 0x0094C107 File Offset: 0x0094A307
		// (set) Token: 0x0601AAEE RID: 109294 RVA: 0x0094C10F File Offset: 0x0094A30F
		public string Address { get; set; }

		// Token: 0x17008710 RID: 34576
		// (get) Token: 0x0601AAEF RID: 109295 RVA: 0x0094C118 File Offset: 0x0094A318
		// (set) Token: 0x0601AAF0 RID: 109296 RVA: 0x0094C120 File Offset: 0x0094A320
		public Guid ConnectionId { get; set; }

		// Token: 0x17008711 RID: 34577
		// (get) Token: 0x0601AAF1 RID: 109297 RVA: 0x0094C129 File Offset: 0x0094A329
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transport_connection_winsock_connect_fail";
			}
		}

		// Token: 0x0601AAF2 RID: 109298 RVA: 0x0094C130 File Offset: 0x0094A330
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Error = value;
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
