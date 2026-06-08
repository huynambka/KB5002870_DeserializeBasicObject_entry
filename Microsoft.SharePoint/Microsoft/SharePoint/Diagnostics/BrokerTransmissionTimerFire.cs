using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B17 RID: 11031
	internal sealed class BrokerTransmissionTimerFire : SqlExtendedEvent
	{
		// Token: 0x17008653 RID: 34387
		// (get) Token: 0x0601A951 RID: 108881 RVA: 0x0094A650 File Offset: 0x00948850
		// (set) Token: 0x0601A952 RID: 108882 RVA: 0x0094A658 File Offset: 0x00948858
		public ulong AsbId { get; set; }

		// Token: 0x17008654 RID: 34388
		// (get) Token: 0x0601A953 RID: 108883 RVA: 0x0094A661 File Offset: 0x00948861
		// (set) Token: 0x0601A954 RID: 108884 RVA: 0x0094A669 File Offset: 0x00948869
		public uint DatabaseId { get; set; }

		// Token: 0x17008655 RID: 34389
		// (get) Token: 0x0601A955 RID: 108885 RVA: 0x0094A672 File Offset: 0x00948872
		// (set) Token: 0x0601A956 RID: 108886 RVA: 0x0094A67A File Offset: 0x0094887A
		public bool InitiatorFlag { get; set; }

		// Token: 0x17008656 RID: 34390
		// (get) Token: 0x0601A957 RID: 108887 RVA: 0x0094A683 File Offset: 0x00948883
		// (set) Token: 0x0601A958 RID: 108888 RVA: 0x0094A68B File Offset: 0x0094888B
		public ulong UniqueId { get; set; }

		// Token: 0x17008657 RID: 34391
		// (get) Token: 0x0601A959 RID: 108889 RVA: 0x0094A694 File Offset: 0x00948894
		// (set) Token: 0x0601A95A RID: 108890 RVA: 0x0094A69C File Offset: 0x0094889C
		public SqlserverBrokerTransmissionTimer Timer { get; set; }

		// Token: 0x17008658 RID: 34392
		// (get) Token: 0x0601A95B RID: 108891 RVA: 0x0094A6A5 File Offset: 0x009488A5
		// (set) Token: 0x0601A95C RID: 108892 RVA: 0x0094A6AD File Offset: 0x009488AD
		public Guid DialogId { get; set; }

		// Token: 0x17008659 RID: 34393
		// (get) Token: 0x0601A95D RID: 108893 RVA: 0x0094A6B6 File Offset: 0x009488B6
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmission_timer_fire";
			}
		}

		// Token: 0x0601A95E RID: 108894 RVA: 0x0094A6C0 File Offset: 0x009488C0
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
