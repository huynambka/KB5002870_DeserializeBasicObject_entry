using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200289C RID: 10396
	internal sealed class BrokerTransmissionDeliverysmEventEnd : SqlDenaliExtendedEvent
	{
		// Token: 0x1700788F RID: 30863
		// (get) Token: 0x06018B8D RID: 101261 RVA: 0x0092A8CA File Offset: 0x00928ACA
		// (set) Token: 0x06018B8E RID: 101262 RVA: 0x0092A8D2 File Offset: 0x00928AD2
		public ulong AsbId { get; set; }

		// Token: 0x17007890 RID: 30864
		// (get) Token: 0x06018B8F RID: 101263 RVA: 0x0092A8DB File Offset: 0x00928ADB
		// (set) Token: 0x06018B90 RID: 101264 RVA: 0x0092A8E3 File Offset: 0x00928AE3
		public uint DatabaseId { get; set; }

		// Token: 0x17007891 RID: 30865
		// (get) Token: 0x06018B91 RID: 101265 RVA: 0x0092A8EC File Offset: 0x00928AEC
		// (set) Token: 0x06018B92 RID: 101266 RVA: 0x0092A8F4 File Offset: 0x00928AF4
		public bool InitiatorFlag { get; set; }

		// Token: 0x17007892 RID: 30866
		// (get) Token: 0x06018B93 RID: 101267 RVA: 0x0092A8FD File Offset: 0x00928AFD
		// (set) Token: 0x06018B94 RID: 101268 RVA: 0x0092A905 File Offset: 0x00928B05
		public ulong UniqueId { get; set; }

		// Token: 0x17007893 RID: 30867
		// (get) Token: 0x06018B95 RID: 101269 RVA: 0x0092A90E File Offset: 0x00928B0E
		// (set) Token: 0x06018B96 RID: 101270 RVA: 0x0092A916 File Offset: 0x00928B16
		public SqlserverBrokerTransmissionDeliverysmEvent Event { get; set; }

		// Token: 0x17007894 RID: 30868
		// (get) Token: 0x06018B97 RID: 101271 RVA: 0x0092A91F File Offset: 0x00928B1F
		// (set) Token: 0x06018B98 RID: 101272 RVA: 0x0092A927 File Offset: 0x00928B27
		public SqlserverBrokerTransmissionDeliverysmState State { get; set; }

		// Token: 0x17007895 RID: 30869
		// (get) Token: 0x06018B99 RID: 101273 RVA: 0x0092A930 File Offset: 0x00928B30
		// (set) Token: 0x06018B9A RID: 101274 RVA: 0x0092A938 File Offset: 0x00928B38
		public Guid DialogId { get; set; }

		// Token: 0x17007896 RID: 30870
		// (get) Token: 0x06018B9B RID: 101275 RVA: 0x0092A941 File Offset: 0x00928B41
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmission_deliverysm_event_end";
			}
		}

		// Token: 0x06018B9C RID: 101276 RVA: 0x0092A948 File Offset: 0x00928B48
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
