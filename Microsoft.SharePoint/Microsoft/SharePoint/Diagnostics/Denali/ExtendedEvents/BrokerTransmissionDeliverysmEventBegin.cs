using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200289B RID: 10395
	internal sealed class BrokerTransmissionDeliverysmEventBegin : SqlDenaliExtendedEvent
	{
		// Token: 0x17007887 RID: 30855
		// (get) Token: 0x06018B7C RID: 101244 RVA: 0x0092A79A File Offset: 0x0092899A
		// (set) Token: 0x06018B7D RID: 101245 RVA: 0x0092A7A2 File Offset: 0x009289A2
		public ulong AsbId { get; set; }

		// Token: 0x17007888 RID: 30856
		// (get) Token: 0x06018B7E RID: 101246 RVA: 0x0092A7AB File Offset: 0x009289AB
		// (set) Token: 0x06018B7F RID: 101247 RVA: 0x0092A7B3 File Offset: 0x009289B3
		public uint DatabaseId { get; set; }

		// Token: 0x17007889 RID: 30857
		// (get) Token: 0x06018B80 RID: 101248 RVA: 0x0092A7BC File Offset: 0x009289BC
		// (set) Token: 0x06018B81 RID: 101249 RVA: 0x0092A7C4 File Offset: 0x009289C4
		public bool InitiatorFlag { get; set; }

		// Token: 0x1700788A RID: 30858
		// (get) Token: 0x06018B82 RID: 101250 RVA: 0x0092A7CD File Offset: 0x009289CD
		// (set) Token: 0x06018B83 RID: 101251 RVA: 0x0092A7D5 File Offset: 0x009289D5
		public ulong UniqueId { get; set; }

		// Token: 0x1700788B RID: 30859
		// (get) Token: 0x06018B84 RID: 101252 RVA: 0x0092A7DE File Offset: 0x009289DE
		// (set) Token: 0x06018B85 RID: 101253 RVA: 0x0092A7E6 File Offset: 0x009289E6
		public SqlserverBrokerTransmissionDeliverysmEvent Event { get; set; }

		// Token: 0x1700788C RID: 30860
		// (get) Token: 0x06018B86 RID: 101254 RVA: 0x0092A7EF File Offset: 0x009289EF
		// (set) Token: 0x06018B87 RID: 101255 RVA: 0x0092A7F7 File Offset: 0x009289F7
		public SqlserverBrokerTransmissionDeliverysmState State { get; set; }

		// Token: 0x1700788D RID: 30861
		// (get) Token: 0x06018B88 RID: 101256 RVA: 0x0092A800 File Offset: 0x00928A00
		// (set) Token: 0x06018B89 RID: 101257 RVA: 0x0092A808 File Offset: 0x00928A08
		public Guid DialogId { get; set; }

		// Token: 0x1700788E RID: 30862
		// (get) Token: 0x06018B8A RID: 101258 RVA: 0x0092A811 File Offset: 0x00928A11
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmission_deliverysm_event_begin";
			}
		}

		// Token: 0x06018B8B RID: 101259 RVA: 0x0092A818 File Offset: 0x00928A18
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
