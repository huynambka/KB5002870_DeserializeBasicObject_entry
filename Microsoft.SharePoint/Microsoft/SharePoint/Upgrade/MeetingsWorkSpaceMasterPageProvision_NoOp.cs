using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003242 RID: 12866
	[TargetSchemaVersion("15.0.26.0")]
	internal class MeetingsWorkSpaceMasterPageProvision_NoOp : SPSiteWssAction
	{
		// Token: 0x17009DCD RID: 40397
		// (get) Token: 0x0601E8E0 RID: 125152 RVA: 0x00A85CF4 File Offset: 0x00A83EF4
		public override string Description
		{
			get
			{
				return "Upgrade actions that must act on all meetings workspace webs to provision the new master page.";
			}
		}

		// Token: 0x0601E8E1 RID: 125153 RVA: 0x00A85CFB File Offset: 0x00A83EFB
		public override void Upgrade()
		{
		}
	}
}
