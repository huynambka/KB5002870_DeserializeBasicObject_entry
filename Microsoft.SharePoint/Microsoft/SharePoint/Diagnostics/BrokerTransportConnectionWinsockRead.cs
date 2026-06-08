using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B3D RID: 11069
	internal sealed class BrokerTransportConnectionWinsockRead : SqlExtendedEvent
	{
		// Token: 0x17008715 RID: 34581
		// (get) Token: 0x0601AAFB RID: 109307 RVA: 0x0094C1DA File Offset: 0x0094A3DA
		// (set) Token: 0x0601AAFC RID: 109308 RVA: 0x0094C1E2 File Offset: 0x0094A3E2
		public long ControlBlockAddress { get; set; }

		// Token: 0x17008716 RID: 34582
		// (get) Token: 0x0601AAFD RID: 109309 RVA: 0x0094C1EB File Offset: 0x0094A3EB
		// (set) Token: 0x0601AAFE RID: 109310 RVA: 0x0094C1F3 File Offset: 0x0094A3F3
		public Guid ConnectionId { get; set; }

		// Token: 0x17008717 RID: 34583
		// (get) Token: 0x0601AAFF RID: 109311 RVA: 0x0094C1FC File Offset: 0x0094A3FC
		// (set) Token: 0x0601AB00 RID: 109312 RVA: 0x0094C204 File Offset: 0x0094A404
		public string Error { get; set; }

		// Token: 0x17008718 RID: 34584
		// (get) Token: 0x0601AB01 RID: 109313 RVA: 0x0094C20D File Offset: 0x0094A40D
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transport_connection_winsock_read";
			}
		}

		// Token: 0x0601AB02 RID: 109314 RVA: 0x0094C214 File Offset: 0x0094A414
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.ControlBlockAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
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
