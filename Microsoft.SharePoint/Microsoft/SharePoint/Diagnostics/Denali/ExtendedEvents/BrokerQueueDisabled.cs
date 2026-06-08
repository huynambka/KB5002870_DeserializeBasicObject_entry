using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002895 RID: 10389
	internal sealed class BrokerQueueDisabled : SqlDenaliExtendedEvent
	{
		// Token: 0x17007859 RID: 30809
		// (get) Token: 0x06018B1A RID: 101146 RVA: 0x0092A0C7 File Offset: 0x009282C7
		// (set) Token: 0x06018B1B RID: 101147 RVA: 0x0092A0CF File Offset: 0x009282CF
		public int QueueId { get; set; }

		// Token: 0x1700785A RID: 30810
		// (get) Token: 0x06018B1C RID: 101148 RVA: 0x0092A0D8 File Offset: 0x009282D8
		// (set) Token: 0x06018B1D RID: 101149 RVA: 0x0092A0E0 File Offset: 0x009282E0
		public uint DatabaseId { get; set; }

		// Token: 0x1700785B RID: 30811
		// (get) Token: 0x06018B1E RID: 101150 RVA: 0x0092A0E9 File Offset: 0x009282E9
		// (set) Token: 0x06018B1F RID: 101151 RVA: 0x0092A0F1 File Offset: 0x009282F1
		public string DatabaseName { get; set; }

		// Token: 0x1700785C RID: 30812
		// (get) Token: 0x06018B20 RID: 101152 RVA: 0x0092A0FA File Offset: 0x009282FA
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_queue_disabled";
			}
		}

		// Token: 0x06018B21 RID: 101153 RVA: 0x0092A104 File Offset: 0x00928304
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
				this.DatabaseName = value;
				return;
			default:
				return;
			}
		}
	}
}
