using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002897 RID: 10391
	internal sealed class BrokerTransmissionAcksmActionFire : SqlDenaliExtendedEvent
	{
		// Token: 0x17007867 RID: 30823
		// (get) Token: 0x06018B38 RID: 101176 RVA: 0x0092A2DA File Offset: 0x009284DA
		// (set) Token: 0x06018B39 RID: 101177 RVA: 0x0092A2E2 File Offset: 0x009284E2
		public ulong AsbId { get; set; }

		// Token: 0x17007868 RID: 30824
		// (get) Token: 0x06018B3A RID: 101178 RVA: 0x0092A2EB File Offset: 0x009284EB
		// (set) Token: 0x06018B3B RID: 101179 RVA: 0x0092A2F3 File Offset: 0x009284F3
		public uint DatabaseId { get; set; }

		// Token: 0x17007869 RID: 30825
		// (get) Token: 0x06018B3C RID: 101180 RVA: 0x0092A2FC File Offset: 0x009284FC
		// (set) Token: 0x06018B3D RID: 101181 RVA: 0x0092A304 File Offset: 0x00928504
		public bool InitiatorFlag { get; set; }

		// Token: 0x1700786A RID: 30826
		// (get) Token: 0x06018B3E RID: 101182 RVA: 0x0092A30D File Offset: 0x0092850D
		// (set) Token: 0x06018B3F RID: 101183 RVA: 0x0092A315 File Offset: 0x00928515
		public ulong UniqueId { get; set; }

		// Token: 0x1700786B RID: 30827
		// (get) Token: 0x06018B40 RID: 101184 RVA: 0x0092A31E File Offset: 0x0092851E
		// (set) Token: 0x06018B41 RID: 101185 RVA: 0x0092A326 File Offset: 0x00928526
		public SqlserverBrokerTransmissionAcksmEvent Event { get; set; }

		// Token: 0x1700786C RID: 30828
		// (get) Token: 0x06018B42 RID: 101186 RVA: 0x0092A32F File Offset: 0x0092852F
		// (set) Token: 0x06018B43 RID: 101187 RVA: 0x0092A337 File Offset: 0x00928537
		public SqlserverBrokerTransmissionAcksmAction Action { get; set; }

		// Token: 0x1700786D RID: 30829
		// (get) Token: 0x06018B44 RID: 101188 RVA: 0x0092A340 File Offset: 0x00928540
		// (set) Token: 0x06018B45 RID: 101189 RVA: 0x0092A348 File Offset: 0x00928548
		public Guid DialogId { get; set; }

		// Token: 0x1700786E RID: 30830
		// (get) Token: 0x06018B46 RID: 101190 RVA: 0x0092A351 File Offset: 0x00928551
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmission_acksm_action_fire";
			}
		}

		// Token: 0x06018B47 RID: 101191 RVA: 0x0092A358 File Offset: 0x00928558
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
				this.Action = (SqlserverBrokerTransmissionAcksmAction)Convert.ToInt32(value, CultureInfo.InvariantCulture);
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
