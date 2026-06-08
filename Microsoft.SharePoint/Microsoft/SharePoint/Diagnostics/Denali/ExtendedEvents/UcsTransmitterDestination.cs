using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A7E RID: 10878
	internal sealed class UcsTransmitterDestination : SqlDenaliExtendedEvent
	{
		// Token: 0x170083E4 RID: 33764
		// (get) Token: 0x0601A419 RID: 107545 RVA: 0x00944B48 File Offset: 0x00942D48
		// (set) Token: 0x0601A41A RID: 107546 RVA: 0x00944B50 File Offset: 0x00942D50
		public long DestinationId { get; set; }

		// Token: 0x170083E5 RID: 33765
		// (get) Token: 0x0601A41B RID: 107547 RVA: 0x00944B59 File Offset: 0x00942D59
		// (set) Token: 0x0601A41C RID: 107548 RVA: 0x00944B61 File Offset: 0x00942D61
		public UcsTransmitterDestinationEvent Event { get; set; }

		// Token: 0x170083E6 RID: 33766
		// (get) Token: 0x0601A41D RID: 107549 RVA: 0x00944B6A File Offset: 0x00942D6A
		// (set) Token: 0x0601A41E RID: 107550 RVA: 0x00944B72 File Offset: 0x00942D72
		public UcsTransmitterDestinationState StateOld { get; set; }

		// Token: 0x170083E7 RID: 33767
		// (get) Token: 0x0601A41F RID: 107551 RVA: 0x00944B7B File Offset: 0x00942D7B
		// (set) Token: 0x0601A420 RID: 107552 RVA: 0x00944B83 File Offset: 0x00942D83
		public UcsTransmitterDestinationState StateNew { get; set; }

		// Token: 0x170083E8 RID: 33768
		// (get) Token: 0x0601A421 RID: 107553 RVA: 0x00944B8C File Offset: 0x00942D8C
		// (set) Token: 0x0601A422 RID: 107554 RVA: 0x00944B94 File Offset: 0x00942D94
		public UcsConnectionStreamStatus StreamStatus { get; set; }

		// Token: 0x170083E9 RID: 33769
		// (get) Token: 0x0601A423 RID: 107555 RVA: 0x00944B9D File Offset: 0x00942D9D
		// (set) Token: 0x0601A424 RID: 107556 RVA: 0x00944BA5 File Offset: 0x00942DA5
		public Guid ConnectionId { get; set; }

		// Token: 0x170083EA RID: 33770
		// (get) Token: 0x0601A425 RID: 107557 RVA: 0x00944BAE File Offset: 0x00942DAE
		// (set) Token: 0x0601A426 RID: 107558 RVA: 0x00944BB6 File Offset: 0x00942DB6
		public string TargetAddress { get; set; }

		// Token: 0x170083EB RID: 33771
		// (get) Token: 0x0601A427 RID: 107559 RVA: 0x00944BBF File Offset: 0x00942DBF
		public override string EventName
		{
			get
			{
				return "ucs.ucs_transmitter_destination_event";
			}
		}

		// Token: 0x0601A428 RID: 107560 RVA: 0x00944BC8 File Offset: 0x00942DC8
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DestinationId = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Event = (UcsTransmitterDestinationEvent)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.StateOld = (UcsTransmitterDestinationState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.StateNew = (UcsTransmitterDestinationState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.StreamStatus = (UcsConnectionStreamStatus)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.ConnectionId = Guid.Parse(value);
				return;
			case 6:
				this.TargetAddress = value;
				return;
			default:
				return;
			}
		}
	}
}
