using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029DE RID: 10718
	internal sealed class PlanGuideUnsuccessful : SqlDenaliExtendedEvent
	{
		// Token: 0x170080A0 RID: 32928
		// (get) Token: 0x06019CF1 RID: 105713 RVA: 0x0093D373 File Offset: 0x0093B573
		// (set) Token: 0x06019CF2 RID: 105714 RVA: 0x0093D37B File Offset: 0x0093B57B
		public int ObjectId { get; set; }

		// Token: 0x170080A1 RID: 32929
		// (get) Token: 0x06019CF3 RID: 105715 RVA: 0x0093D384 File Offset: 0x0093B584
		// (set) Token: 0x06019CF4 RID: 105716 RVA: 0x0093D38C File Offset: 0x0093B58C
		public string PlanGuideName { get; set; }

		// Token: 0x170080A2 RID: 32930
		// (get) Token: 0x06019CF5 RID: 105717 RVA: 0x0093D395 File Offset: 0x0093B595
		public override string EventName
		{
			get
			{
				return "sqlserver.plan_guide_unsuccessful";
			}
		}

		// Token: 0x06019CF6 RID: 105718 RVA: 0x0093D39C File Offset: 0x0093B59C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.ObjectId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.PlanGuideName = value;
				return;
			default:
				return;
			}
		}
	}
}
