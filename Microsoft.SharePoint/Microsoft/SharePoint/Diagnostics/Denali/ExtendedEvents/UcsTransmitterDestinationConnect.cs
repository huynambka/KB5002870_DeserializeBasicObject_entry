using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A7D RID: 10877
	internal sealed class UcsTransmitterDestinationConnect : SqlDenaliExtendedEvent
	{
		// Token: 0x170083DD RID: 33757
		// (get) Token: 0x0601A40A RID: 107530 RVA: 0x00944A51 File Offset: 0x00942C51
		// (set) Token: 0x0601A40B RID: 107531 RVA: 0x00944A59 File Offset: 0x00942C59
		public long DestinationId { get; set; }

		// Token: 0x170083DE RID: 33758
		// (get) Token: 0x0601A40C RID: 107532 RVA: 0x00944A62 File Offset: 0x00942C62
		// (set) Token: 0x0601A40D RID: 107533 RVA: 0x00944A6A File Offset: 0x00942C6A
		public UcsConnectionStreamStatus StreamStatus { get; set; }

		// Token: 0x170083DF RID: 33759
		// (get) Token: 0x0601A40E RID: 107534 RVA: 0x00944A73 File Offset: 0x00942C73
		// (set) Token: 0x0601A40F RID: 107535 RVA: 0x00944A7B File Offset: 0x00942C7B
		public int ErrorCode { get; set; }

		// Token: 0x170083E0 RID: 33760
		// (get) Token: 0x0601A410 RID: 107536 RVA: 0x00944A84 File Offset: 0x00942C84
		// (set) Token: 0x0601A411 RID: 107537 RVA: 0x00944A8C File Offset: 0x00942C8C
		public Guid ConnectionId { get; set; }

		// Token: 0x170083E1 RID: 33761
		// (get) Token: 0x0601A412 RID: 107538 RVA: 0x00944A95 File Offset: 0x00942C95
		// (set) Token: 0x0601A413 RID: 107539 RVA: 0x00944A9D File Offset: 0x00942C9D
		public string TargetAddress { get; set; }

		// Token: 0x170083E2 RID: 33762
		// (get) Token: 0x0601A414 RID: 107540 RVA: 0x00944AA6 File Offset: 0x00942CA6
		// (set) Token: 0x0601A415 RID: 107541 RVA: 0x00944AAE File Offset: 0x00942CAE
		public string ErrorMessage { get; set; }

		// Token: 0x170083E3 RID: 33763
		// (get) Token: 0x0601A416 RID: 107542 RVA: 0x00944AB7 File Offset: 0x00942CB7
		public override string EventName
		{
			get
			{
				return "ucs.ucs_transmitter_destination_connect";
			}
		}

		// Token: 0x0601A417 RID: 107543 RVA: 0x00944AC0 File Offset: 0x00942CC0
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DestinationId = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.StreamStatus = (UcsConnectionStreamStatus)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.ErrorCode = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.ConnectionId = Guid.Parse(value);
				return;
			case 4:
				this.TargetAddress = value;
				return;
			case 5:
				this.ErrorMessage = value;
				return;
			default:
				return;
			}
		}
	}
}
