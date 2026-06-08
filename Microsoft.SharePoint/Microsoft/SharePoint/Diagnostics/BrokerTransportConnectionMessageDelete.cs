using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B34 RID: 11060
	internal sealed class BrokerTransportConnectionMessageDelete : SqlExtendedEvent
	{
		// Token: 0x170086ED RID: 34541
		// (get) Token: 0x0601AAA2 RID: 109218 RVA: 0x0094BC44 File Offset: 0x00949E44
		// (set) Token: 0x0601AAA3 RID: 109219 RVA: 0x0094BC4C File Offset: 0x00949E4C
		public uint PendingMessages { get; set; }

		// Token: 0x170086EE RID: 34542
		// (get) Token: 0x0601AAA4 RID: 109220 RVA: 0x0094BC55 File Offset: 0x00949E55
		// (set) Token: 0x0601AAA5 RID: 109221 RVA: 0x0094BC5D File Offset: 0x00949E5D
		public Guid ConnectionId { get; set; }

		// Token: 0x170086EF RID: 34543
		// (get) Token: 0x0601AAA6 RID: 109222 RVA: 0x0094BC66 File Offset: 0x00949E66
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transport_connection_message_delete";
			}
		}

		// Token: 0x0601AAA7 RID: 109223 RVA: 0x0094BC70 File Offset: 0x00949E70
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.PendingMessages = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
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
