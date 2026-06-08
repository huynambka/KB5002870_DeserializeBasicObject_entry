using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B1B RID: 11035
	internal sealed class BrokerTransmitterDestinationEventFire : SqlExtendedEvent
	{
		// Token: 0x1700866F RID: 34415
		// (get) Token: 0x0601A98D RID: 108941 RVA: 0x0094AA6A File Offset: 0x00948C6A
		// (set) Token: 0x0601A98E RID: 108942 RVA: 0x0094AA72 File Offset: 0x00948C72
		public long DestinationId { get; set; }

		// Token: 0x17008670 RID: 34416
		// (get) Token: 0x0601A98F RID: 108943 RVA: 0x0094AA7B File Offset: 0x00948C7B
		// (set) Token: 0x0601A990 RID: 108944 RVA: 0x0094AA83 File Offset: 0x00948C83
		public SqlserverBrokerTransmitterDestinationEvent Event { get; set; }

		// Token: 0x17008671 RID: 34417
		// (get) Token: 0x0601A991 RID: 108945 RVA: 0x0094AA8C File Offset: 0x00948C8C
		// (set) Token: 0x0601A992 RID: 108946 RVA: 0x0094AA94 File Offset: 0x00948C94
		public SqlserverBrokerTransmitterDestinationState StateOld { get; set; }

		// Token: 0x17008672 RID: 34418
		// (get) Token: 0x0601A993 RID: 108947 RVA: 0x0094AA9D File Offset: 0x00948C9D
		// (set) Token: 0x0601A994 RID: 108948 RVA: 0x0094AAA5 File Offset: 0x00948CA5
		public SqlserverBrokerTransmitterDestinationState StateNew { get; set; }

		// Token: 0x17008673 RID: 34419
		// (get) Token: 0x0601A995 RID: 108949 RVA: 0x0094AAAE File Offset: 0x00948CAE
		// (set) Token: 0x0601A996 RID: 108950 RVA: 0x0094AAB6 File Offset: 0x00948CB6
		public SqlserverBrokerTransportConnectionStreamStatus TransportStreamStatus { get; set; }

		// Token: 0x17008674 RID: 34420
		// (get) Token: 0x0601A997 RID: 108951 RVA: 0x0094AABF File Offset: 0x00948CBF
		// (set) Token: 0x0601A998 RID: 108952 RVA: 0x0094AAC7 File Offset: 0x00948CC7
		public string TargetAddress { get; set; }

		// Token: 0x17008675 RID: 34421
		// (get) Token: 0x0601A999 RID: 108953 RVA: 0x0094AAD0 File Offset: 0x00948CD0
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmitter_destination_event_fire";
			}
		}

		// Token: 0x0601A99A RID: 108954 RVA: 0x0094AAD8 File Offset: 0x00948CD8
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DestinationId = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Event = (SqlserverBrokerTransmitterDestinationEvent)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.StateOld = (SqlserverBrokerTransmitterDestinationState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.StateNew = (SqlserverBrokerTransmitterDestinationState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.TransportStreamStatus = (SqlserverBrokerTransportConnectionStreamStatus)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.TargetAddress = value;
				return;
			default:
				return;
			}
		}
	}
}
