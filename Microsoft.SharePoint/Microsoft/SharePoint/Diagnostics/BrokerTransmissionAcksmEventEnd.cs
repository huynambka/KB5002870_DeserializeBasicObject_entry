using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B07 RID: 11015
	internal sealed class BrokerTransmissionAcksmEventEnd : SqlExtendedEvent
	{
		// Token: 0x170085EA RID: 34282
		// (get) Token: 0x0601A86F RID: 108655 RVA: 0x009496CE File Offset: 0x009478CE
		// (set) Token: 0x0601A870 RID: 108656 RVA: 0x009496D6 File Offset: 0x009478D6
		public ulong AsbId { get; set; }

		// Token: 0x170085EB RID: 34283
		// (get) Token: 0x0601A871 RID: 108657 RVA: 0x009496DF File Offset: 0x009478DF
		// (set) Token: 0x0601A872 RID: 108658 RVA: 0x009496E7 File Offset: 0x009478E7
		public uint DatabaseId { get; set; }

		// Token: 0x170085EC RID: 34284
		// (get) Token: 0x0601A873 RID: 108659 RVA: 0x009496F0 File Offset: 0x009478F0
		// (set) Token: 0x0601A874 RID: 108660 RVA: 0x009496F8 File Offset: 0x009478F8
		public bool InitiatorFlag { get; set; }

		// Token: 0x170085ED RID: 34285
		// (get) Token: 0x0601A875 RID: 108661 RVA: 0x00949701 File Offset: 0x00947901
		// (set) Token: 0x0601A876 RID: 108662 RVA: 0x00949709 File Offset: 0x00947909
		public ulong UniqueId { get; set; }

		// Token: 0x170085EE RID: 34286
		// (get) Token: 0x0601A877 RID: 108663 RVA: 0x00949712 File Offset: 0x00947912
		// (set) Token: 0x0601A878 RID: 108664 RVA: 0x0094971A File Offset: 0x0094791A
		public SqlserverBrokerTransmissionAcksmEvent Event { get; set; }

		// Token: 0x170085EF RID: 34287
		// (get) Token: 0x0601A879 RID: 108665 RVA: 0x00949723 File Offset: 0x00947923
		// (set) Token: 0x0601A87A RID: 108666 RVA: 0x0094972B File Offset: 0x0094792B
		public SqlserverBrokerTransmissionAcksmState State { get; set; }

		// Token: 0x170085F0 RID: 34288
		// (get) Token: 0x0601A87B RID: 108667 RVA: 0x00949734 File Offset: 0x00947934
		// (set) Token: 0x0601A87C RID: 108668 RVA: 0x0094973C File Offset: 0x0094793C
		public Guid DialogId { get; set; }

		// Token: 0x170085F1 RID: 34289
		// (get) Token: 0x0601A87D RID: 108669 RVA: 0x00949745 File Offset: 0x00947945
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmission_acksm_event_end";
			}
		}

		// Token: 0x0601A87E RID: 108670 RVA: 0x0094974C File Offset: 0x0094794C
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
				this.Event = (SqlserverBrokerTransmissionAcksmEvent)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.State = (SqlserverBrokerTransmissionAcksmState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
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
