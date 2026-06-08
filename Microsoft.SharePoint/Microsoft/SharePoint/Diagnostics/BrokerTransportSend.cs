using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B43 RID: 11075
	internal sealed class BrokerTransportSend : SqlExtendedEvent
	{
		// Token: 0x17008729 RID: 34601
		// (get) Token: 0x0601AB29 RID: 109353 RVA: 0x0094C4AD File Offset: 0x0094A6AD
		// (set) Token: 0x0601AB2A RID: 109354 RVA: 0x0094C4B5 File Offset: 0x0094A6B5
		public int MessageClassId { get; set; }

		// Token: 0x1700872A RID: 34602
		// (get) Token: 0x0601AB2B RID: 109355 RVA: 0x0094C4BE File Offset: 0x0094A6BE
		// (set) Token: 0x0601AB2C RID: 109356 RVA: 0x0094C4C6 File Offset: 0x0094A6C6
		public int ProtocolId { get; set; }

		// Token: 0x1700872B RID: 34603
		// (get) Token: 0x0601AB2D RID: 109357 RVA: 0x0094C4CF File Offset: 0x0094A6CF
		// (set) Token: 0x0601AB2E RID: 109358 RVA: 0x0094C4D7 File Offset: 0x0094A6D7
		public uint ReservedMessageSize { get; set; }

		// Token: 0x1700872C RID: 34604
		// (get) Token: 0x0601AB2F RID: 109359 RVA: 0x0094C4E0 File Offset: 0x0094A6E0
		// (set) Token: 0x0601AB30 RID: 109360 RVA: 0x0094C4E8 File Offset: 0x0094A6E8
		public SqlserverBrokerTransportConnectionStreamStatus TransportStreamStatus { get; set; }

		// Token: 0x1700872D RID: 34605
		// (get) Token: 0x0601AB31 RID: 109361 RVA: 0x0094C4F1 File Offset: 0x0094A6F1
		// (set) Token: 0x0601AB32 RID: 109362 RVA: 0x0094C4F9 File Offset: 0x0094A6F9
		public long MessageReferenceAddress { get; set; }

		// Token: 0x1700872E RID: 34606
		// (get) Token: 0x0601AB33 RID: 109363 RVA: 0x0094C502 File Offset: 0x0094A702
		// (set) Token: 0x0601AB34 RID: 109364 RVA: 0x0094C50A File Offset: 0x0094A70A
		public long BoxcarAddress { get; set; }

		// Token: 0x1700872F RID: 34607
		// (get) Token: 0x0601AB35 RID: 109365 RVA: 0x0094C513 File Offset: 0x0094A713
		// (set) Token: 0x0601AB36 RID: 109366 RVA: 0x0094C51B File Offset: 0x0094A71B
		public Guid ConnectionId { get; set; }

		// Token: 0x17008730 RID: 34608
		// (get) Token: 0x0601AB37 RID: 109367 RVA: 0x0094C524 File Offset: 0x0094A724
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transport_send";
			}
		}

		// Token: 0x0601AB38 RID: 109368 RVA: 0x0094C52C File Offset: 0x0094A72C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.MessageClassId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.ProtocolId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.ReservedMessageSize = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.TransportStreamStatus = (SqlserverBrokerTransportConnectionStreamStatus)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.MessageReferenceAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.BoxcarAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.ConnectionId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
