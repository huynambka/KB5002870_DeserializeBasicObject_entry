using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A7A RID: 10874
	internal sealed class UcsConnectionStateMachine : SqlDenaliExtendedEvent
	{
		// Token: 0x170083CC RID: 33740
		// (get) Token: 0x0601A3E5 RID: 107493 RVA: 0x009447E6 File Offset: 0x009429E6
		// (set) Token: 0x0601A3E6 RID: 107494 RVA: 0x009447EE File Offset: 0x009429EE
		public UcsConnectionOperation Operation { get; set; }

		// Token: 0x170083CD RID: 33741
		// (get) Token: 0x0601A3E7 RID: 107495 RVA: 0x009447F7 File Offset: 0x009429F7
		// (set) Token: 0x0601A3E8 RID: 107496 RVA: 0x009447FF File Offset: 0x009429FF
		public UcsEndpointType EndpointType { get; set; }

		// Token: 0x170083CE RID: 33742
		// (get) Token: 0x0601A3E9 RID: 107497 RVA: 0x00944808 File Offset: 0x00942A08
		// (set) Token: 0x0601A3EA RID: 107498 RVA: 0x00944810 File Offset: 0x00942A10
		public UcsConnectionEvent Event { get; set; }

		// Token: 0x170083CF RID: 33743
		// (get) Token: 0x0601A3EB RID: 107499 RVA: 0x00944819 File Offset: 0x00942A19
		// (set) Token: 0x0601A3EC RID: 107500 RVA: 0x00944821 File Offset: 0x00942A21
		public UcsConnectionState State { get; set; }

		// Token: 0x170083D0 RID: 33744
		// (get) Token: 0x0601A3ED RID: 107501 RVA: 0x0094482A File Offset: 0x00942A2A
		// (set) Token: 0x0601A3EE RID: 107502 RVA: 0x00944832 File Offset: 0x00942A32
		public UcsConnectionAction Action { get; set; }

		// Token: 0x170083D1 RID: 33745
		// (get) Token: 0x0601A3EF RID: 107503 RVA: 0x0094483B File Offset: 0x00942A3B
		// (set) Token: 0x0601A3F0 RID: 107504 RVA: 0x00944843 File Offset: 0x00942A43
		public Guid ConnectionId { get; set; }

		// Token: 0x170083D2 RID: 33746
		// (get) Token: 0x0601A3F1 RID: 107505 RVA: 0x0094484C File Offset: 0x00942A4C
		// (set) Token: 0x0601A3F2 RID: 107506 RVA: 0x00944854 File Offset: 0x00942A54
		public string Address { get; set; }

		// Token: 0x170083D3 RID: 33747
		// (get) Token: 0x0601A3F3 RID: 107507 RVA: 0x0094485D File Offset: 0x00942A5D
		public override string EventName
		{
			get
			{
				return "ucs.ucs_connection_state_machine";
			}
		}

		// Token: 0x0601A3F4 RID: 107508 RVA: 0x00944864 File Offset: 0x00942A64
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Operation = (UcsConnectionOperation)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.EndpointType = (UcsEndpointType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.Event = (UcsConnectionEvent)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.State = (UcsConnectionState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.Action = (UcsConnectionAction)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.ConnectionId = Guid.Parse(value);
				return;
			case 6:
				this.Address = value;
				return;
			default:
				return;
			}
		}
	}
}
