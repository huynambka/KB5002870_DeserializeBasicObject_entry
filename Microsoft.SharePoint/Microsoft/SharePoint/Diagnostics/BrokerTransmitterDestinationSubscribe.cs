using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B20 RID: 11040
	internal sealed class BrokerTransmitterDestinationSubscribe : SqlExtendedEvent
	{
		// Token: 0x17008686 RID: 34438
		// (get) Token: 0x0601A9C0 RID: 108992 RVA: 0x0094ADB1 File Offset: 0x00948FB1
		// (set) Token: 0x0601A9C1 RID: 108993 RVA: 0x0094ADB9 File Offset: 0x00948FB9
		public ulong DestinationId { get; set; }

		// Token: 0x17008687 RID: 34439
		// (get) Token: 0x0601A9C2 RID: 108994 RVA: 0x0094ADC2 File Offset: 0x00948FC2
		// (set) Token: 0x0601A9C3 RID: 108995 RVA: 0x0094ADCA File Offset: 0x00948FCA
		public long SenderAddress { get; set; }

		// Token: 0x17008688 RID: 34440
		// (get) Token: 0x0601A9C4 RID: 108996 RVA: 0x0094ADD3 File Offset: 0x00948FD3
		// (set) Token: 0x0601A9C5 RID: 108997 RVA: 0x0094ADDB File Offset: 0x00948FDB
		public string TargetAddress { get; set; }

		// Token: 0x17008689 RID: 34441
		// (get) Token: 0x0601A9C6 RID: 108998 RVA: 0x0094ADE4 File Offset: 0x00948FE4
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmitter_destination_subscribe";
			}
		}

		// Token: 0x0601A9C7 RID: 108999 RVA: 0x0094ADEC File Offset: 0x00948FEC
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
