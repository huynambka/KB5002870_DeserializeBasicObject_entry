using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002898 RID: 10392
	internal sealed class BrokerTransmissionAcksmEventBegin : SqlDenaliExtendedEvent
	{
		// Token: 0x1700786F RID: 30831
		// (get) Token: 0x06018B49 RID: 101193 RVA: 0x0092A40A File Offset: 0x0092860A
		// (set) Token: 0x06018B4A RID: 101194 RVA: 0x0092A412 File Offset: 0x00928612
		public ulong AsbId { get; set; }

		// Token: 0x17007870 RID: 30832
		// (get) Token: 0x06018B4B RID: 101195 RVA: 0x0092A41B File Offset: 0x0092861B
		// (set) Token: 0x06018B4C RID: 101196 RVA: 0x0092A423 File Offset: 0x00928623
		public uint DatabaseId { get; set; }

		// Token: 0x17007871 RID: 30833
		// (get) Token: 0x06018B4D RID: 101197 RVA: 0x0092A42C File Offset: 0x0092862C
		// (set) Token: 0x06018B4E RID: 101198 RVA: 0x0092A434 File Offset: 0x00928634
		public bool InitiatorFlag { get; set; }

		// Token: 0x17007872 RID: 30834
		// (get) Token: 0x06018B4F RID: 101199 RVA: 0x0092A43D File Offset: 0x0092863D
		// (set) Token: 0x06018B50 RID: 101200 RVA: 0x0092A445 File Offset: 0x00928645
		public ulong UniqueId { get; set; }

		// Token: 0x17007873 RID: 30835
		// (get) Token: 0x06018B51 RID: 101201 RVA: 0x0092A44E File Offset: 0x0092864E
		// (set) Token: 0x06018B52 RID: 101202 RVA: 0x0092A456 File Offset: 0x00928656
		public SqlserverBrokerTransmissionAcksmEvent Event { get; set; }

		// Token: 0x17007874 RID: 30836
		// (get) Token: 0x06018B53 RID: 101203 RVA: 0x0092A45F File Offset: 0x0092865F
		// (set) Token: 0x06018B54 RID: 101204 RVA: 0x0092A467 File Offset: 0x00928667
		public SqlserverBrokerTransmissionAcksmState State { get; set; }

		// Token: 0x17007875 RID: 30837
		// (get) Token: 0x06018B55 RID: 101205 RVA: 0x0092A470 File Offset: 0x00928670
		// (set) Token: 0x06018B56 RID: 101206 RVA: 0x0092A478 File Offset: 0x00928678
		public Guid DialogId { get; set; }

		// Token: 0x17007876 RID: 30838
		// (get) Token: 0x06018B57 RID: 101207 RVA: 0x0092A481 File Offset: 0x00928681
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmission_acksm_event_begin";
			}
		}

		// Token: 0x06018B58 RID: 101208 RVA: 0x0092A488 File Offset: 0x00928688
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
