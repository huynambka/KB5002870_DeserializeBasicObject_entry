using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B2E RID: 11054
	internal sealed class BrokerTransportConnectionDelimitMessage : SqlExtendedEvent
	{
		// Token: 0x170086D5 RID: 34517
		// (get) Token: 0x0601AA6C RID: 109164 RVA: 0x0094B8D8 File Offset: 0x00949AD8
		// (set) Token: 0x0601AA6D RID: 109165 RVA: 0x0094B8E0 File Offset: 0x00949AE0
		public uint RemainingBytes { get; set; }

		// Token: 0x170086D6 RID: 34518
		// (get) Token: 0x0601AA6E RID: 109166 RVA: 0x0094B8E9 File Offset: 0x00949AE9
		// (set) Token: 0x0601AA6F RID: 109167 RVA: 0x0094B8F1 File Offset: 0x00949AF1
		public SqlserverBrokerTransportConnectionDelimitResult Result { get; set; }

		// Token: 0x170086D7 RID: 34519
		// (get) Token: 0x0601AA70 RID: 109168 RVA: 0x0094B8FA File Offset: 0x00949AFA
		// (set) Token: 0x0601AA71 RID: 109169 RVA: 0x0094B902 File Offset: 0x00949B02
		public long ControlBlockAddress { get; set; }

		// Token: 0x170086D8 RID: 34520
		// (get) Token: 0x0601AA72 RID: 109170 RVA: 0x0094B90B File Offset: 0x00949B0B
		// (set) Token: 0x0601AA73 RID: 109171 RVA: 0x0094B913 File Offset: 0x00949B13
		public Guid ConnectionId { get; set; }

		// Token: 0x170086D9 RID: 34521
		// (get) Token: 0x0601AA74 RID: 109172 RVA: 0x0094B91C File Offset: 0x00949B1C
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transport_connection_delimit_message";
			}
		}

		// Token: 0x0601AA75 RID: 109173 RVA: 0x0094B924 File Offset: 0x00949B24
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.RemainingBytes = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Result = (SqlserverBrokerTransportConnectionDelimitResult)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.ControlBlockAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.ConnectionId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
