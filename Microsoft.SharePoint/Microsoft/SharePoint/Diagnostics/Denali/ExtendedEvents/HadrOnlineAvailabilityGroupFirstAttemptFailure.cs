using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002960 RID: 10592
	internal sealed class HadrOnlineAvailabilityGroupFirstAttemptFailure : SqlDenaliExtendedEvent
	{
		// Token: 0x17007CD3 RID: 31955
		// (get) Token: 0x060194D9 RID: 103641 RVA: 0x00934561 File Offset: 0x00932761
		// (set) Token: 0x060194DA RID: 103642 RVA: 0x00934569 File Offset: 0x00932769
		public uint RetryIntervalMs { get; set; }

		// Token: 0x17007CD4 RID: 31956
		// (get) Token: 0x060194DB RID: 103643 RVA: 0x00934572 File Offset: 0x00932772
		// (set) Token: 0x060194DC RID: 103644 RVA: 0x0093457A File Offset: 0x0093277A
		public uint MaxRetryCount { get; set; }

		// Token: 0x17007CD5 RID: 31957
		// (get) Token: 0x060194DD RID: 103645 RVA: 0x00934583 File Offset: 0x00932783
		// (set) Token: 0x060194DE RID: 103646 RVA: 0x0093458B File Offset: 0x0093278B
		public string IdOrName { get; set; }

		// Token: 0x17007CD6 RID: 31958
		// (get) Token: 0x060194DF RID: 103647 RVA: 0x00934594 File Offset: 0x00932794
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_online_availability_group_first_attempt_failure";
			}
		}

		// Token: 0x060194E0 RID: 103648 RVA: 0x0093459C File Offset: 0x0093279C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.RetryIntervalMs = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.MaxRetryCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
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
