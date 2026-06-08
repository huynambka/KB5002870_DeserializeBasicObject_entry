using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B36 RID: 11062
	internal sealed class BrokerTransportConnectionProcessReceiveControlBlock : SqlExtendedEvent
	{
		// Token: 0x170086F5 RID: 34549
		// (get) Token: 0x0601AAB4 RID: 109236 RVA: 0x0094BD66 File Offset: 0x00949F66
		// (set) Token: 0x0601AAB5 RID: 109237 RVA: 0x0094BD6E File Offset: 0x00949F6E
		public long ControlBlockAddress { get; set; }

		// Token: 0x170086F6 RID: 34550
		// (get) Token: 0x0601AAB6 RID: 109238 RVA: 0x0094BD77 File Offset: 0x00949F77
		// (set) Token: 0x0601AAB7 RID: 109239 RVA: 0x0094BD7F File Offset: 0x00949F7F
		public Guid ConnectionId { get; set; }

		// Token: 0x170086F7 RID: 34551
		// (get) Token: 0x0601AAB8 RID: 109240 RVA: 0x0094BD88 File Offset: 0x00949F88
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transport_connection_process_receive_control_block";
			}
		}

		// Token: 0x0601AAB9 RID: 109241 RVA: 0x0094BD90 File Offset: 0x00949F90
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
			default:
				return;
			}
		}
	}
}
