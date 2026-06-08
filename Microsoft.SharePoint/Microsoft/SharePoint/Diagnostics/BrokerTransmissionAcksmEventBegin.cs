using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B06 RID: 11014
	internal sealed class BrokerTransmissionAcksmEventBegin : SqlExtendedEvent
	{
		// Token: 0x170085E2 RID: 34274
		// (get) Token: 0x0601A85E RID: 108638 RVA: 0x0094959E File Offset: 0x0094779E
		// (set) Token: 0x0601A85F RID: 108639 RVA: 0x009495A6 File Offset: 0x009477A6
		public ulong AsbId { get; set; }

		// Token: 0x170085E3 RID: 34275
		// (get) Token: 0x0601A860 RID: 108640 RVA: 0x009495AF File Offset: 0x009477AF
		// (set) Token: 0x0601A861 RID: 108641 RVA: 0x009495B7 File Offset: 0x009477B7
		public uint DatabaseId { get; set; }

		// Token: 0x170085E4 RID: 34276
		// (get) Token: 0x0601A862 RID: 108642 RVA: 0x009495C0 File Offset: 0x009477C0
		// (set) Token: 0x0601A863 RID: 108643 RVA: 0x009495C8 File Offset: 0x009477C8
		public bool InitiatorFlag { get; set; }

		// Token: 0x170085E5 RID: 34277
		// (get) Token: 0x0601A864 RID: 108644 RVA: 0x009495D1 File Offset: 0x009477D1
		// (set) Token: 0x0601A865 RID: 108645 RVA: 0x009495D9 File Offset: 0x009477D9
		public ulong UniqueId { get; set; }

		// Token: 0x170085E6 RID: 34278
		// (get) Token: 0x0601A866 RID: 108646 RVA: 0x009495E2 File Offset: 0x009477E2
		// (set) Token: 0x0601A867 RID: 108647 RVA: 0x009495EA File Offset: 0x009477EA
		public SqlserverBrokerTransmissionAcksmEvent Event { get; set; }

		// Token: 0x170085E7 RID: 34279
		// (get) Token: 0x0601A868 RID: 108648 RVA: 0x009495F3 File Offset: 0x009477F3
		// (set) Token: 0x0601A869 RID: 108649 RVA: 0x009495FB File Offset: 0x009477FB
		public SqlserverBrokerTransmissionAcksmState State { get; set; }

		// Token: 0x170085E8 RID: 34280
		// (get) Token: 0x0601A86A RID: 108650 RVA: 0x00949604 File Offset: 0x00947804
		// (set) Token: 0x0601A86B RID: 108651 RVA: 0x0094960C File Offset: 0x0094780C
		public Guid DialogId { get; set; }

		// Token: 0x170085E9 RID: 34281
		// (get) Token: 0x0601A86C RID: 108652 RVA: 0x00949615 File Offset: 0x00947815
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmission_acksm_event_begin";
			}
		}

		// Token: 0x0601A86D RID: 108653 RVA: 0x0094961C File Offset: 0x0094781C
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
