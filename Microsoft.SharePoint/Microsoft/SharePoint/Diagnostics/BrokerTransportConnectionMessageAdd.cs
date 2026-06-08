using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B33 RID: 11059
	internal sealed class BrokerTransportConnectionMessageAdd : SqlExtendedEvent
	{
		// Token: 0x170086EA RID: 34538
		// (get) Token: 0x0601AA9B RID: 109211 RVA: 0x0094BBD4 File Offset: 0x00949DD4
		// (set) Token: 0x0601AA9C RID: 109212 RVA: 0x0094BBDC File Offset: 0x00949DDC
		public uint PendingMessages { get; set; }

		// Token: 0x170086EB RID: 34539
		// (get) Token: 0x0601AA9D RID: 109213 RVA: 0x0094BBE5 File Offset: 0x00949DE5
		// (set) Token: 0x0601AA9E RID: 109214 RVA: 0x0094BBED File Offset: 0x00949DED
		public Guid ConnectionId { get; set; }

		// Token: 0x170086EC RID: 34540
		// (get) Token: 0x0601AA9F RID: 109215 RVA: 0x0094BBF6 File Offset: 0x00949DF6
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transport_connection_message_add";
			}
		}

		// Token: 0x0601AAA0 RID: 109216 RVA: 0x0094BC00 File Offset: 0x00949E00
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
