using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B37 RID: 11063
	internal sealed class BrokerTransportConnectionReadComplete : SqlExtendedEvent
	{
		// Token: 0x170086F8 RID: 34552
		// (get) Token: 0x0601AABB RID: 109243 RVA: 0x0094BDD4 File Offset: 0x00949FD4
		// (set) Token: 0x0601AABC RID: 109244 RVA: 0x0094BDDC File Offset: 0x00949FDC
		public long ControlBlockAddress { get; set; }

		// Token: 0x170086F9 RID: 34553
		// (get) Token: 0x0601AABD RID: 109245 RVA: 0x0094BDE5 File Offset: 0x00949FE5
		// (set) Token: 0x0601AABE RID: 109246 RVA: 0x0094BDED File Offset: 0x00949FED
		public string Error { get; set; }

		// Token: 0x170086FA RID: 34554
		// (get) Token: 0x0601AABF RID: 109247 RVA: 0x0094BDF6 File Offset: 0x00949FF6
		// (set) Token: 0x0601AAC0 RID: 109248 RVA: 0x0094BDFE File Offset: 0x00949FFE
		public Guid ConnectionId { get; set; }

		// Token: 0x170086FB RID: 34555
		// (get) Token: 0x0601AAC1 RID: 109249 RVA: 0x0094BE07 File Offset: 0x0094A007
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transport_connection_read_complete";
			}
		}

		// Token: 0x0601AAC2 RID: 109250 RVA: 0x0094BE10 File Offset: 0x0094A010
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.ControlBlockAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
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
