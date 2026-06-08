using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200323C RID: 12860
	[TargetSchemaVersion("4.0.25.0")]
	internal class ChangeTypeOfProjectTaskListAssignToField : SPSiteWssAction
	{
		// Token: 0x17009DC7 RID: 40391
		// (get) Token: 0x0601E8CE RID: 125134 RVA: 0x00A85294 File Offset: 0x00A83494
		public override string Description
		{
			get
			{
				return "Placeholder action for the last SPSitWssAction for sites with compatibility level 14.";
			}
		}

		// Token: 0x0601E8CF RID: 125135 RVA: 0x00A8529B File Offset: 0x00A8349B
		public override void Upgrade()
		{
		}
	}
}
