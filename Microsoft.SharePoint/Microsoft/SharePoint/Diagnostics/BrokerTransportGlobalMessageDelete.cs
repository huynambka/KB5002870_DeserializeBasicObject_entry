using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B41 RID: 11073
	internal sealed class BrokerTransportGlobalMessageDelete : SqlExtendedEvent
	{
		// Token: 0x17008722 RID: 34594
		// (get) Token: 0x0601AB19 RID: 109337 RVA: 0x0094C3A5 File Offset: 0x0094A5A5
		// (set) Token: 0x0601AB1A RID: 109338 RVA: 0x0094C3AD File Offset: 0x0094A5AD
		public uint PendingMessages { get; set; }

		// Token: 0x17008723 RID: 34595
		// (get) Token: 0x0601AB1B RID: 109339 RVA: 0x0094C3B6 File Offset: 0x0094A5B6
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transport_global_message_delete";
			}
		}

		// Token: 0x0601AB1C RID: 109340 RVA: 0x0094C3C0 File Offset: 0x0094A5C0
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
