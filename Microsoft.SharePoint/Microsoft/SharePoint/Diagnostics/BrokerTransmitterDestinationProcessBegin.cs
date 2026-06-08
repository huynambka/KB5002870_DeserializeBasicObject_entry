using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B1C RID: 11036
	internal sealed class BrokerTransmitterDestinationProcessBegin : SqlExtendedEvent
	{
		// Token: 0x17008676 RID: 34422
		// (get) Token: 0x0601A99C RID: 108956 RVA: 0x0094AB6F File Offset: 0x00948D6F
		// (set) Token: 0x0601A99D RID: 108957 RVA: 0x0094AB77 File Offset: 0x00948D77
		public long DestinationId { get; set; }

		// Token: 0x17008677 RID: 34423
		// (get) Token: 0x0601A99E RID: 108958 RVA: 0x0094AB80 File Offset: 0x00948D80
		// (set) Token: 0x0601A99F RID: 108959 RVA: 0x0094AB88 File Offset: 0x00948D88
		public string TargetAddress { get; set; }

		// Token: 0x17008678 RID: 34424
		// (get) Token: 0x0601A9A0 RID: 108960 RVA: 0x0094AB91 File Offset: 0x00948D91
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmitter_destination_process_begin";
			}
		}

		// Token: 0x0601A9A1 RID: 108961 RVA: 0x0094AB98 File Offset: 0x00948D98
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DestinationId = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.TargetAddress = value;
				return;
			default:
				return;
			}
		}
	}
}
