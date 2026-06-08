using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002961 RID: 10593
	internal sealed class HadrOnlineAvailabilityGroupRetryEnd : SqlDenaliExtendedEvent
	{
		// Token: 0x17007CD7 RID: 31959
		// (get) Token: 0x060194E2 RID: 103650 RVA: 0x009345F1 File Offset: 0x009327F1
		// (set) Token: 0x060194E3 RID: 103651 RVA: 0x009345F9 File Offset: 0x009327F9
		public uint RetryIntervalMs { get; set; }

		// Token: 0x17007CD8 RID: 31960
		// (get) Token: 0x060194E4 RID: 103652 RVA: 0x00934602 File Offset: 0x00932802
		// (set) Token: 0x060194E5 RID: 103653 RVA: 0x0093460A File Offset: 0x0093280A
		public uint RetryCount { get; set; }

		// Token: 0x17007CD9 RID: 31961
		// (get) Token: 0x060194E6 RID: 103654 RVA: 0x00934613 File Offset: 0x00932813
		// (set) Token: 0x060194E7 RID: 103655 RVA: 0x0093461B File Offset: 0x0093281B
		public string IdOrName { get; set; }

		// Token: 0x17007CDA RID: 31962
		// (get) Token: 0x060194E8 RID: 103656 RVA: 0x00934624 File Offset: 0x00932824
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_online_availability_group_retry_end";
			}
		}

		// Token: 0x060194E9 RID: 103657 RVA: 0x0093462C File Offset: 0x0093282C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.RetryIntervalMs = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.RetryCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.IdOrName = value;
				return;
			default:
				return;
			}
		}
	}
}
