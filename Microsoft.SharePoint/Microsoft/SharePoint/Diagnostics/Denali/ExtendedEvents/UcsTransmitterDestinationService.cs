using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A80 RID: 10880
	internal sealed class UcsTransmitterDestinationService : SqlDenaliExtendedEvent
	{
		// Token: 0x170083F1 RID: 33777
		// (get) Token: 0x0601A435 RID: 107573 RVA: 0x00944D27 File Offset: 0x00942F27
		// (set) Token: 0x0601A436 RID: 107574 RVA: 0x00944D2F File Offset: 0x00942F2F
		public UcsTransmitterDestinationServiceOperation Operation { get; set; }

		// Token: 0x170083F2 RID: 33778
		// (get) Token: 0x0601A437 RID: 107575 RVA: 0x00944D38 File Offset: 0x00942F38
		// (set) Token: 0x0601A438 RID: 107576 RVA: 0x00944D40 File Offset: 0x00942F40
		public ulong DestinationId { get; set; }

		// Token: 0x170083F3 RID: 33779
		// (get) Token: 0x0601A439 RID: 107577 RVA: 0x00944D49 File Offset: 0x00942F49
		// (set) Token: 0x0601A43A RID: 107578 RVA: 0x00944D51 File Offset: 0x00942F51
		public string ServiceAddress { get; set; }

		// Token: 0x170083F4 RID: 33780
		// (get) Token: 0x0601A43B RID: 107579 RVA: 0x00944D5A File Offset: 0x00942F5A
		// (set) Token: 0x0601A43C RID: 107580 RVA: 0x00944D62 File Offset: 0x00942F62
		public int NumMessages { get; set; }

		// Token: 0x170083F5 RID: 33781
		// (get) Token: 0x0601A43D RID: 107581 RVA: 0x00944D6B File Offset: 0x00942F6B
		// (set) Token: 0x0601A43E RID: 107582 RVA: 0x00944D73 File Offset: 0x00942F73
		public string TargetAddress { get; set; }

		// Token: 0x170083F6 RID: 33782
		// (get) Token: 0x0601A43F RID: 107583 RVA: 0x00944D7C File Offset: 0x00942F7C
		public override string EventName
		{
			get
			{
				return "ucs.ucs_transmitter_destination_service";
			}
		}

		// Token: 0x0601A440 RID: 107584 RVA: 0x00944D84 File Offset: 0x00942F84
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Operation = (UcsTransmitterDestinationServiceOperation)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.DestinationId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.ServiceAddress = value;
				return;
			case 3:
				this.NumMessages = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.TargetAddress = value;
				return;
			default:
				return;
			}
		}
	}
}
