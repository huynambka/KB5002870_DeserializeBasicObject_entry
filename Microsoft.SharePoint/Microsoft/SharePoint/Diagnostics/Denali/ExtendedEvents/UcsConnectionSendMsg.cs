using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A78 RID: 10872
	internal sealed class UcsConnectionSendMsg : SqlDenaliExtendedEvent
	{
		// Token: 0x170083B9 RID: 33721
		// (get) Token: 0x0601A3BD RID: 107453 RVA: 0x00944542 File Offset: 0x00942742
		// (set) Token: 0x0601A3BE RID: 107454 RVA: 0x0094454A File Offset: 0x0094274A
		public UcsConnectionSendOperation Operation { get; set; }

		// Token: 0x170083BA RID: 33722
		// (get) Token: 0x0601A3BF RID: 107455 RVA: 0x00944553 File Offset: 0x00942753
		// (set) Token: 0x0601A3C0 RID: 107456 RVA: 0x0094455B File Offset: 0x0094275B
		public int MessageClass { get; set; }

		// Token: 0x170083BB RID: 33723
		// (get) Token: 0x0601A3C1 RID: 107457 RVA: 0x00944564 File Offset: 0x00942764
		// (set) Token: 0x0601A3C2 RID: 107458 RVA: 0x0094456C File Offset: 0x0094276C
		public int MessageProtocol { get; set; }

		// Token: 0x170083BC RID: 33724
		// (get) Token: 0x0601A3C3 RID: 107459 RVA: 0x00944575 File Offset: 0x00942775
		// (set) Token: 0x0601A3C4 RID: 107460 RVA: 0x0094457D File Offset: 0x0094277D
		public int MessageSize { get; set; }

		// Token: 0x170083BD RID: 33725
		// (get) Token: 0x0601A3C5 RID: 107461 RVA: 0x00944586 File Offset: 0x00942786
		// (set) Token: 0x0601A3C6 RID: 107462 RVA: 0x0094458E File Offset: 0x0094278E
		public int EncryptedOffset { get; set; }

		// Token: 0x170083BE RID: 33726
		// (get) Token: 0x0601A3C7 RID: 107463 RVA: 0x00944597 File Offset: 0x00942797
		// (set) Token: 0x0601A3C8 RID: 107464 RVA: 0x0094459F File Offset: 0x0094279F
		public string BoxcarAddress { get; set; }

		// Token: 0x170083BF RID: 33727
		// (get) Token: 0x0601A3C9 RID: 107465 RVA: 0x009445A8 File Offset: 0x009427A8
		// (set) Token: 0x0601A3CA RID: 107466 RVA: 0x009445B0 File Offset: 0x009427B0
		public string MessageRefAddress { get; set; }

		// Token: 0x170083C0 RID: 33728
		// (get) Token: 0x0601A3CB RID: 107467 RVA: 0x009445B9 File Offset: 0x009427B9
		// (set) Token: 0x0601A3CC RID: 107468 RVA: 0x009445C1 File Offset: 0x009427C1
		public UcsEndpointType EndpointType { get; set; }

		// Token: 0x170083C1 RID: 33729
		// (get) Token: 0x0601A3CD RID: 107469 RVA: 0x009445CA File Offset: 0x009427CA
		// (set) Token: 0x0601A3CE RID: 107470 RVA: 0x009445D2 File Offset: 0x009427D2
		public Guid ConnectionId { get; set; }

		// Token: 0x170083C2 RID: 33730
		// (get) Token: 0x0601A3CF RID: 107471 RVA: 0x009445DB File Offset: 0x009427DB
		// (set) Token: 0x0601A3D0 RID: 107472 RVA: 0x009445E3 File Offset: 0x009427E3
		public string Address { get; set; }

		// Token: 0x170083C3 RID: 33731
		// (get) Token: 0x0601A3D1 RID: 107473 RVA: 0x009445EC File Offset: 0x009427EC
		public override string EventName
		{
			get
			{
				return "ucs.ucs_connection_send_msg";
			}
		}

		// Token: 0x0601A3D2 RID: 107474 RVA: 0x009445F4 File Offset: 0x009427F4
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Operation = (UcsConnectionSendOperation)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.MessageClass = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.MessageProtocol = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.MessageSize = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.EncryptedOffset = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.BoxcarAddress = value;
				return;
			case 6:
				this.MessageRefAddress = value;
				return;
			case 7:
				this.EndpointType = (UcsEndpointType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.ConnectionId = Guid.Parse(value);
				return;
			case 9:
				this.Address = value;
				return;
			default:
				return;
			}
		}
	}
}
