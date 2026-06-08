using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A79 RID: 10873
	internal sealed class UcsConnectionSetup : SqlDenaliExtendedEvent
	{
		// Token: 0x170083C4 RID: 33732
		// (get) Token: 0x0601A3D4 RID: 107476 RVA: 0x009446CA File Offset: 0x009428CA
		// (set) Token: 0x0601A3D5 RID: 107477 RVA: 0x009446D2 File Offset: 0x009428D2
		public UcsConnectionSetupEvent SetupEvent { get; set; }

		// Token: 0x170083C5 RID: 33733
		// (get) Token: 0x0601A3D6 RID: 107478 RVA: 0x009446DB File Offset: 0x009428DB
		// (set) Token: 0x0601A3D7 RID: 107479 RVA: 0x009446E3 File Offset: 0x009428E3
		public UcsEndpointType EndpointType { get; set; }

		// Token: 0x170083C6 RID: 33734
		// (get) Token: 0x0601A3D8 RID: 107480 RVA: 0x009446EC File Offset: 0x009428EC
		// (set) Token: 0x0601A3D9 RID: 107481 RVA: 0x009446F4 File Offset: 0x009428F4
		public UcsConnectionStreamStatus StreamStatus { get; set; }

		// Token: 0x170083C7 RID: 33735
		// (get) Token: 0x0601A3DA RID: 107482 RVA: 0x009446FD File Offset: 0x009428FD
		// (set) Token: 0x0601A3DB RID: 107483 RVA: 0x00944705 File Offset: 0x00942905
		public uint ErrorNumber { get; set; }

		// Token: 0x170083C8 RID: 33736
		// (get) Token: 0x0601A3DC RID: 107484 RVA: 0x0094470E File Offset: 0x0094290E
		// (set) Token: 0x0601A3DD RID: 107485 RVA: 0x00944716 File Offset: 0x00942916
		public Guid ConnectionId { get; set; }

		// Token: 0x170083C9 RID: 33737
		// (get) Token: 0x0601A3DE RID: 107486 RVA: 0x0094471F File Offset: 0x0094291F
		// (set) Token: 0x0601A3DF RID: 107487 RVA: 0x00944727 File Offset: 0x00942927
		public string ErrorMessage { get; set; }

		// Token: 0x170083CA RID: 33738
		// (get) Token: 0x0601A3E0 RID: 107488 RVA: 0x00944730 File Offset: 0x00942930
		// (set) Token: 0x0601A3E1 RID: 107489 RVA: 0x00944738 File Offset: 0x00942938
		public string Address { get; set; }

		// Token: 0x170083CB RID: 33739
		// (get) Token: 0x0601A3E2 RID: 107490 RVA: 0x00944741 File Offset: 0x00942941
		public override string EventName
		{
			get
			{
				return "ucs.ucs_connection_setup";
			}
		}

		// Token: 0x0601A3E3 RID: 107491 RVA: 0x00944748 File Offset: 0x00942948
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.SetupEvent = (UcsConnectionSetupEvent)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.EndpointType = (UcsEndpointType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.StreamStatus = (UcsConnectionStreamStatus)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.ErrorNumber = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.ConnectionId = Guid.Parse(value);
				return;
			case 5:
				this.ErrorMessage = value;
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
