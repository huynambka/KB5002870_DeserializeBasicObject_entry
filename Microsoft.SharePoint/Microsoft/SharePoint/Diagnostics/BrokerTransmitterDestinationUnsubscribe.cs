using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B21 RID: 11041
	internal sealed class BrokerTransmitterDestinationUnsubscribe : SqlExtendedEvent
	{
		// Token: 0x1700868A RID: 34442
		// (get) Token: 0x0601A9C9 RID: 109001 RVA: 0x0094AE41 File Offset: 0x00949041
		// (set) Token: 0x0601A9CA RID: 109002 RVA: 0x0094AE49 File Offset: 0x00949049
		public ulong DestinationId { get; set; }

		// Token: 0x1700868B RID: 34443
		// (get) Token: 0x0601A9CB RID: 109003 RVA: 0x0094AE52 File Offset: 0x00949052
		// (set) Token: 0x0601A9CC RID: 109004 RVA: 0x0094AE5A File Offset: 0x0094905A
		public long SenderAddress { get; set; }

		// Token: 0x1700868C RID: 34444
		// (get) Token: 0x0601A9CD RID: 109005 RVA: 0x0094AE63 File Offset: 0x00949063
		// (set) Token: 0x0601A9CE RID: 109006 RVA: 0x0094AE6B File Offset: 0x0094906B
		public string TargetAddress { get; set; }

		// Token: 0x1700868D RID: 34445
		// (get) Token: 0x0601A9CF RID: 109007 RVA: 0x0094AE74 File Offset: 0x00949074
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmitter_destination_unsubscribe";
			}
		}

		// Token: 0x0601A9D0 RID: 109008 RVA: 0x0094AE7C File Offset: 0x0094907C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DestinationId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.SenderAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.TargetAddress = value;
				return;
			default:
				return;
			}
		}
	}
}
