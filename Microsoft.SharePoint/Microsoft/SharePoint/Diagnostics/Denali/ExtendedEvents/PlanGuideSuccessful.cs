using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029DD RID: 10717
	internal sealed class PlanGuideSuccessful : SqlDenaliExtendedEvent
	{
		// Token: 0x1700809D RID: 32925
		// (get) Token: 0x06019CEA RID: 105706 RVA: 0x0093D309 File Offset: 0x0093B509
		// (set) Token: 0x06019CEB RID: 105707 RVA: 0x0093D311 File Offset: 0x0093B511
		public int ObjectId { get; set; }

		// Token: 0x1700809E RID: 32926
		// (get) Token: 0x06019CEC RID: 105708 RVA: 0x0093D31A File Offset: 0x0093B51A
		// (set) Token: 0x06019CED RID: 105709 RVA: 0x0093D322 File Offset: 0x0093B522
		public string PlanGuideName { get; set; }

		// Token: 0x1700809F RID: 32927
		// (get) Token: 0x06019CEE RID: 105710 RVA: 0x0093D32B File Offset: 0x0093B52B
		public override string EventName
		{
			get
			{
				return "sqlserver.plan_guide_successful";
			}
		}

		// Token: 0x06019CEF RID: 105711 RVA: 0x0093D334 File Offset: 0x0093B534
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
