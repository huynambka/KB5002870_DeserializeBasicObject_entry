using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B40 RID: 11072
	internal sealed class BrokerTransportGlobalMessageAdd : SqlExtendedEvent
	{
		// Token: 0x17008720 RID: 34592
		// (get) Token: 0x0601AB14 RID: 109332 RVA: 0x0094C360 File Offset: 0x0094A560
		// (set) Token: 0x0601AB15 RID: 109333 RVA: 0x0094C368 File Offset: 0x0094A568
		public uint PendingMessages { get; set; }

		// Token: 0x17008721 RID: 34593
		// (get) Token: 0x0601AB16 RID: 109334 RVA: 0x0094C371 File Offset: 0x0094A571
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transport_global_message_add";
			}
		}

		// Token: 0x0601AB17 RID: 109335 RVA: 0x0094C378 File Offset: 0x0094A578
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.PendingMessages = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
		}
	}
}
