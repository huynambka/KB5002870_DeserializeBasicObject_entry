using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002899 RID: 10393
	internal sealed class BrokerTransmissionAcksmEventEnd : SqlDenaliExtendedEvent
	{
		// Token: 0x17007877 RID: 30839
		// (get) Token: 0x06018B5A RID: 101210 RVA: 0x0092A53A File Offset: 0x0092873A
		// (set) Token: 0x06018B5B RID: 101211 RVA: 0x0092A542 File Offset: 0x00928742
		public ulong AsbId { get; set; }

		// Token: 0x17007878 RID: 30840
		// (get) Token: 0x06018B5C RID: 101212 RVA: 0x0092A54B File Offset: 0x0092874B
		// (set) Token: 0x06018B5D RID: 101213 RVA: 0x0092A553 File Offset: 0x00928753
		public uint DatabaseId { get; set; }

		// Token: 0x17007879 RID: 30841
		// (get) Token: 0x06018B5E RID: 101214 RVA: 0x0092A55C File Offset: 0x0092875C
		// (set) Token: 0x06018B5F RID: 101215 RVA: 0x0092A564 File Offset: 0x00928764
		public bool InitiatorFlag { get; set; }

		// Token: 0x1700787A RID: 30842
		// (get) Token: 0x06018B60 RID: 101216 RVA: 0x0092A56D File Offset: 0x0092876D
		// (set) Token: 0x06018B61 RID: 101217 RVA: 0x0092A575 File Offset: 0x00928775
		public ulong UniqueId { get; set; }

		// Token: 0x1700787B RID: 30843
		// (get) Token: 0x06018B62 RID: 101218 RVA: 0x0092A57E File Offset: 0x0092877E
		// (set) Token: 0x06018B63 RID: 101219 RVA: 0x0092A586 File Offset: 0x00928786
		public SqlserverBrokerTransmissionAcksmEvent Event { get; set; }

		// Token: 0x1700787C RID: 30844
		// (get) Token: 0x06018B64 RID: 101220 RVA: 0x0092A58F File Offset: 0x0092878F
		// (set) Token: 0x06018B65 RID: 101221 RVA: 0x0092A597 File Offset: 0x00928797
		public SqlserverBrokerTransmissionAcksmState State { get; set; }

		// Token: 0x1700787D RID: 30845
		// (get) Token: 0x06018B66 RID: 101222 RVA: 0x0092A5A0 File Offset: 0x009287A0
		// (set) Token: 0x06018B67 RID: 101223 RVA: 0x0092A5A8 File Offset: 0x009287A8
		public Guid DialogId { get; set; }

		// Token: 0x1700787E RID: 30846
		// (get) Token: 0x06018B68 RID: 101224 RVA: 0x0092A5B1 File Offset: 0x009287B1
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmission_acksm_event_end";
			}
		}

		// Token: 0x06018B69 RID: 101225 RVA: 0x0092A5B8 File Offset: 0x009287B8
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
