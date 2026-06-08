using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200289A RID: 10394
	internal sealed class BrokerTransmissionDeliverysmActionFire : SqlDenaliExtendedEvent
	{
		// Token: 0x1700787F RID: 30847
		// (get) Token: 0x06018B6B RID: 101227 RVA: 0x0092A66A File Offset: 0x0092886A
		// (set) Token: 0x06018B6C RID: 101228 RVA: 0x0092A672 File Offset: 0x00928872
		public ulong AsbId { get; set; }

		// Token: 0x17007880 RID: 30848
		// (get) Token: 0x06018B6D RID: 101229 RVA: 0x0092A67B File Offset: 0x0092887B
		// (set) Token: 0x06018B6E RID: 101230 RVA: 0x0092A683 File Offset: 0x00928883
		public uint DatabaseId { get; set; }

		// Token: 0x17007881 RID: 30849
		// (get) Token: 0x06018B6F RID: 101231 RVA: 0x0092A68C File Offset: 0x0092888C
		// (set) Token: 0x06018B70 RID: 101232 RVA: 0x0092A694 File Offset: 0x00928894
		public bool InitiatorFlag { get; set; }

		// Token: 0x17007882 RID: 30850
		// (get) Token: 0x06018B71 RID: 101233 RVA: 0x0092A69D File Offset: 0x0092889D
		// (set) Token: 0x06018B72 RID: 101234 RVA: 0x0092A6A5 File Offset: 0x009288A5
		public ulong UniqueId { get; set; }

		// Token: 0x17007883 RID: 30851
		// (get) Token: 0x06018B73 RID: 101235 RVA: 0x0092A6AE File Offset: 0x009288AE
		// (set) Token: 0x06018B74 RID: 101236 RVA: 0x0092A6B6 File Offset: 0x009288B6
		public SqlserverBrokerTransmissionDeliverysmEvent Event { get; set; }

		// Token: 0x17007884 RID: 30852
		// (get) Token: 0x06018B75 RID: 101237 RVA: 0x0092A6BF File Offset: 0x009288BF
		// (set) Token: 0x06018B76 RID: 101238 RVA: 0x0092A6C7 File Offset: 0x009288C7
		public SqlserverBrokerTransmissionDeliverysmAction Action { get; set; }

		// Token: 0x17007885 RID: 30853
		// (get) Token: 0x06018B77 RID: 101239 RVA: 0x0092A6D0 File Offset: 0x009288D0
		// (set) Token: 0x06018B78 RID: 101240 RVA: 0x0092A6D8 File Offset: 0x009288D8
		public Guid DialogId { get; set; }

		// Token: 0x17007886 RID: 30854
		// (get) Token: 0x06018B79 RID: 101241 RVA: 0x0092A6E1 File Offset: 0x009288E1
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmission_deliverysm_action_fire";
			}
		}

		// Token: 0x06018B7A RID: 101242 RVA: 0x0092A6E8 File Offset: 0x009288E8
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
				this.Action = (SqlserverBrokerTransmissionDeliverysmAction)Convert.ToInt32(value, CultureInfo.InvariantCulture);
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
