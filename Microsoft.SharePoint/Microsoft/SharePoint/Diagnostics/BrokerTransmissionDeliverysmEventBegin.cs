using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B09 RID: 11017
	internal sealed class BrokerTransmissionDeliverysmEventBegin : SqlExtendedEvent
	{
		// Token: 0x170085FA RID: 34298
		// (get) Token: 0x0601A891 RID: 108689 RVA: 0x0094992E File Offset: 0x00947B2E
		// (set) Token: 0x0601A892 RID: 108690 RVA: 0x00949936 File Offset: 0x00947B36
		public ulong AsbId { get; set; }

		// Token: 0x170085FB RID: 34299
		// (get) Token: 0x0601A893 RID: 108691 RVA: 0x0094993F File Offset: 0x00947B3F
		// (set) Token: 0x0601A894 RID: 108692 RVA: 0x00949947 File Offset: 0x00947B47
		public uint DatabaseId { get; set; }

		// Token: 0x170085FC RID: 34300
		// (get) Token: 0x0601A895 RID: 108693 RVA: 0x00949950 File Offset: 0x00947B50
		// (set) Token: 0x0601A896 RID: 108694 RVA: 0x00949958 File Offset: 0x00947B58
		public bool InitiatorFlag { get; set; }

		// Token: 0x170085FD RID: 34301
		// (get) Token: 0x0601A897 RID: 108695 RVA: 0x00949961 File Offset: 0x00947B61
		// (set) Token: 0x0601A898 RID: 108696 RVA: 0x00949969 File Offset: 0x00947B69
		public ulong UniqueId { get; set; }

		// Token: 0x170085FE RID: 34302
		// (get) Token: 0x0601A899 RID: 108697 RVA: 0x00949972 File Offset: 0x00947B72
		// (set) Token: 0x0601A89A RID: 108698 RVA: 0x0094997A File Offset: 0x00947B7A
		public SqlserverBrokerTransmissionDeliverysmEvent Event { get; set; }

		// Token: 0x170085FF RID: 34303
		// (get) Token: 0x0601A89B RID: 108699 RVA: 0x00949983 File Offset: 0x00947B83
		// (set) Token: 0x0601A89C RID: 108700 RVA: 0x0094998B File Offset: 0x00947B8B
		public SqlserverBrokerTransmissionDeliverysmState State { get; set; }

		// Token: 0x17008600 RID: 34304
		// (get) Token: 0x0601A89D RID: 108701 RVA: 0x00949994 File Offset: 0x00947B94
		// (set) Token: 0x0601A89E RID: 108702 RVA: 0x0094999C File Offset: 0x00947B9C
		public Guid DialogId { get; set; }

		// Token: 0x17008601 RID: 34305
		// (get) Token: 0x0601A89F RID: 108703 RVA: 0x009499A5 File Offset: 0x00947BA5
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmission_deliverysm_event_begin";
			}
		}

		// Token: 0x0601A8A0 RID: 108704 RVA: 0x009499AC File Offset: 0x00947BAC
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
