using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B0A RID: 11018
	internal sealed class BrokerTransmissionDeliverysmEventEnd : SqlExtendedEvent
	{
		// Token: 0x17008602 RID: 34306
		// (get) Token: 0x0601A8A2 RID: 108706 RVA: 0x00949A5E File Offset: 0x00947C5E
		// (set) Token: 0x0601A8A3 RID: 108707 RVA: 0x00949A66 File Offset: 0x00947C66
		public ulong AsbId { get; set; }

		// Token: 0x17008603 RID: 34307
		// (get) Token: 0x0601A8A4 RID: 108708 RVA: 0x00949A6F File Offset: 0x00947C6F
		// (set) Token: 0x0601A8A5 RID: 108709 RVA: 0x00949A77 File Offset: 0x00947C77
		public uint DatabaseId { get; set; }

		// Token: 0x17008604 RID: 34308
		// (get) Token: 0x0601A8A6 RID: 108710 RVA: 0x00949A80 File Offset: 0x00947C80
		// (set) Token: 0x0601A8A7 RID: 108711 RVA: 0x00949A88 File Offset: 0x00947C88
		public bool InitiatorFlag { get; set; }

		// Token: 0x17008605 RID: 34309
		// (get) Token: 0x0601A8A8 RID: 108712 RVA: 0x00949A91 File Offset: 0x00947C91
		// (set) Token: 0x0601A8A9 RID: 108713 RVA: 0x00949A99 File Offset: 0x00947C99
		public ulong UniqueId { get; set; }

		// Token: 0x17008606 RID: 34310
		// (get) Token: 0x0601A8AA RID: 108714 RVA: 0x00949AA2 File Offset: 0x00947CA2
		// (set) Token: 0x0601A8AB RID: 108715 RVA: 0x00949AAA File Offset: 0x00947CAA
		public SqlserverBrokerTransmissionDeliverysmEvent Event { get; set; }

		// Token: 0x17008607 RID: 34311
		// (get) Token: 0x0601A8AC RID: 108716 RVA: 0x00949AB3 File Offset: 0x00947CB3
		// (set) Token: 0x0601A8AD RID: 108717 RVA: 0x00949ABB File Offset: 0x00947CBB
		public SqlserverBrokerTransmissionDeliverysmState State { get; set; }

		// Token: 0x17008608 RID: 34312
		// (get) Token: 0x0601A8AE RID: 108718 RVA: 0x00949AC4 File Offset: 0x00947CC4
		// (set) Token: 0x0601A8AF RID: 108719 RVA: 0x00949ACC File Offset: 0x00947CCC
		public Guid DialogId { get; set; }

		// Token: 0x17008609 RID: 34313
		// (get) Token: 0x0601A8B0 RID: 108720 RVA: 0x00949AD5 File Offset: 0x00947CD5
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmission_deliverysm_event_end";
			}
		}

		// Token: 0x0601A8B1 RID: 108721 RVA: 0x00949ADC File Offset: 0x00947CDC
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.AsbId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.InitiatorFlag = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.UniqueId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.Event = (SqlserverBrokerTransmissionDeliverysmEvent)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.State = (SqlserverBrokerTransmissionDeliverysmState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.DialogId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
