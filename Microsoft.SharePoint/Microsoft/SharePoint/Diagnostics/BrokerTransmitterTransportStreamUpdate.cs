using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B2B RID: 11051
	internal sealed class BrokerTransmitterTransportStreamUpdate : SqlExtendedEvent
	{
		// Token: 0x170086C7 RID: 34503
		// (get) Token: 0x0601AA4D RID: 109133 RVA: 0x0094B6DD File Offset: 0x009498DD
		// (set) Token: 0x0601AA4E RID: 109134 RVA: 0x0094B6E5 File Offset: 0x009498E5
		public SqlserverBrokerTransportConnectionStreamUpdate TransportStreamUpdate { get; set; }

		// Token: 0x170086C8 RID: 34504
		// (get) Token: 0x0601AA4F RID: 109135 RVA: 0x0094B6EE File Offset: 0x009498EE
		// (set) Token: 0x0601AA50 RID: 109136 RVA: 0x0094B6F6 File Offset: 0x009498F6
		public SqlserverBrokerTransportConnectionStreamStatus TransportStreamStatus { get; set; }

		// Token: 0x170086C9 RID: 34505
		// (get) Token: 0x0601AA51 RID: 109137 RVA: 0x0094B6FF File Offset: 0x009498FF
		// (set) Token: 0x0601AA52 RID: 109138 RVA: 0x0094B707 File Offset: 0x00949907
		public long StatusVersion { get; set; }

		// Token: 0x170086CA RID: 34506
		// (get) Token: 0x0601AA53 RID: 109139 RVA: 0x0094B710 File Offset: 0x00949910
		// (set) Token: 0x0601AA54 RID: 109140 RVA: 0x0094B718 File Offset: 0x00949918
		public Guid ConnectionId { get; set; }

		// Token: 0x170086CB RID: 34507
		// (get) Token: 0x0601AA55 RID: 109141 RVA: 0x0094B721 File Offset: 0x00949921
		// (set) Token: 0x0601AA56 RID: 109142 RVA: 0x0094B729 File Offset: 0x00949929
		public string Error { get; set; }

		// Token: 0x170086CC RID: 34508
		// (get) Token: 0x0601AA57 RID: 109143 RVA: 0x0094B732 File Offset: 0x00949932
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmitter_transport_stream_update";
			}
		}

		// Token: 0x0601AA58 RID: 109144 RVA: 0x0094B73C File Offset: 0x0094993C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.TransportStreamUpdate = (SqlserverBrokerTransportConnectionStreamUpdate)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.TransportStreamStatus = (SqlserverBrokerTransportConnectionStreamStatus)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.StatusVersion = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.ConnectionId = Guid.Parse(value);
				return;
			case 4:
				this.Error = value;
				return;
			default:
				return;
			}
		}
	}
}
