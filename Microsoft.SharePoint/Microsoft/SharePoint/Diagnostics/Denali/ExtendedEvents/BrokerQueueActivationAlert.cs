using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002894 RID: 10388
	internal sealed class BrokerQueueActivationAlert : SqlDenaliExtendedEvent
	{
		// Token: 0x17007854 RID: 30804
		// (get) Token: 0x06018B0F RID: 101135 RVA: 0x0092A00F File Offset: 0x0092820F
		// (set) Token: 0x06018B10 RID: 101136 RVA: 0x0092A017 File Offset: 0x00928217
		public int QueueId { get; set; }

		// Token: 0x17007855 RID: 30805
		// (get) Token: 0x06018B11 RID: 101137 RVA: 0x0092A020 File Offset: 0x00928220
		// (set) Token: 0x06018B12 RID: 101138 RVA: 0x0092A028 File Offset: 0x00928228
		public uint DatabaseId { get; set; }

		// Token: 0x17007856 RID: 30806
		// (get) Token: 0x06018B13 RID: 101139 RVA: 0x0092A031 File Offset: 0x00928231
		// (set) Token: 0x06018B14 RID: 101140 RVA: 0x0092A039 File Offset: 0x00928239
		public ulong TimeSinceReceiveSecs { get; set; }

		// Token: 0x17007857 RID: 30807
		// (get) Token: 0x06018B15 RID: 101141 RVA: 0x0092A042 File Offset: 0x00928242
		// (set) Token: 0x06018B16 RID: 101142 RVA: 0x0092A04A File Offset: 0x0092824A
		public string DatabaseName { get; set; }

		// Token: 0x17007858 RID: 30808
		// (get) Token: 0x06018B17 RID: 101143 RVA: 0x0092A053 File Offset: 0x00928253
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_queue_activation_alert";
			}
		}

		// Token: 0x06018B18 RID: 101144 RVA: 0x0092A05C File Offset: 0x0092825C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.QueueId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.TimeSinceReceiveSecs = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.DatabaseName = value;
				return;
			default:
				return;
			}
		}
	}
}
