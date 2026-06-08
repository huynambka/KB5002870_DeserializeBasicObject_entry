using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B16 RID: 11030
	internal sealed class BrokerTransmissionTimerArmed : SqlExtendedEvent
	{
		// Token: 0x1700864C RID: 34380
		// (get) Token: 0x0601A942 RID: 108866 RVA: 0x0094A546 File Offset: 0x00948746
		// (set) Token: 0x0601A943 RID: 108867 RVA: 0x0094A54E File Offset: 0x0094874E
		public ulong AsbId { get; set; }

		// Token: 0x1700864D RID: 34381
		// (get) Token: 0x0601A944 RID: 108868 RVA: 0x0094A557 File Offset: 0x00948757
		// (set) Token: 0x0601A945 RID: 108869 RVA: 0x0094A55F File Offset: 0x0094875F
		public uint DatabaseId { get; set; }

		// Token: 0x1700864E RID: 34382
		// (get) Token: 0x0601A946 RID: 108870 RVA: 0x0094A568 File Offset: 0x00948768
		// (set) Token: 0x0601A947 RID: 108871 RVA: 0x0094A570 File Offset: 0x00948770
		public bool InitiatorFlag { get; set; }

		// Token: 0x1700864F RID: 34383
		// (get) Token: 0x0601A948 RID: 108872 RVA: 0x0094A579 File Offset: 0x00948779
		// (set) Token: 0x0601A949 RID: 108873 RVA: 0x0094A581 File Offset: 0x00948781
		public ulong UniqueId { get; set; }

		// Token: 0x17008650 RID: 34384
		// (get) Token: 0x0601A94A RID: 108874 RVA: 0x0094A58A File Offset: 0x0094878A
		// (set) Token: 0x0601A94B RID: 108875 RVA: 0x0094A592 File Offset: 0x00948792
		public SqlserverBrokerTransmissionTimer Timer { get; set; }

		// Token: 0x17008651 RID: 34385
		// (get) Token: 0x0601A94C RID: 108876 RVA: 0x0094A59B File Offset: 0x0094879B
		// (set) Token: 0x0601A94D RID: 108877 RVA: 0x0094A5A3 File Offset: 0x009487A3
		public Guid DialogId { get; set; }

		// Token: 0x17008652 RID: 34386
		// (get) Token: 0x0601A94E RID: 108878 RVA: 0x0094A5AC File Offset: 0x009487AC
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmission_timer_armed";
			}
		}

		// Token: 0x0601A94F RID: 108879 RVA: 0x0094A5B4 File Offset: 0x009487B4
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
				this.Timer = (SqlserverBrokerTransmissionTimer)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.DialogId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
