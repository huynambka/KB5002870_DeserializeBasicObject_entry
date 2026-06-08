using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B3E RID: 11070
	internal sealed class BrokerTransportConnectionWriteComplete : SqlExtendedEvent
	{
		// Token: 0x17008719 RID: 34585
		// (get) Token: 0x0601AB04 RID: 109316 RVA: 0x0094C264 File Offset: 0x0094A464
		// (set) Token: 0x0601AB05 RID: 109317 RVA: 0x0094C26C File Offset: 0x0094A46C
		public long BoxcarAddress { get; set; }

		// Token: 0x1700871A RID: 34586
		// (get) Token: 0x0601AB06 RID: 109318 RVA: 0x0094C275 File Offset: 0x0094A475
		// (set) Token: 0x0601AB07 RID: 109319 RVA: 0x0094C27D File Offset: 0x0094A47D
		public string Error { get; set; }

		// Token: 0x1700871B RID: 34587
		// (get) Token: 0x0601AB08 RID: 109320 RVA: 0x0094C286 File Offset: 0x0094A486
		// (set) Token: 0x0601AB09 RID: 109321 RVA: 0x0094C28E File Offset: 0x0094A48E
		public Guid ConnectionId { get; set; }

		// Token: 0x1700871C RID: 34588
		// (get) Token: 0x0601AB0A RID: 109322 RVA: 0x0094C297 File Offset: 0x0094A497
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transport_connection_write_complete";
			}
		}

		// Token: 0x0601AB0B RID: 109323 RVA: 0x0094C2A0 File Offset: 0x0094A4A0
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.BoxcarAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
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
