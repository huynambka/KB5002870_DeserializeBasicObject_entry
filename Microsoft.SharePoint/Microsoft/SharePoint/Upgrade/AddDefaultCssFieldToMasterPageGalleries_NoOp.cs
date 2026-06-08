using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003243 RID: 12867
	[TargetSchemaVersion("15.0.27.0")]
	internal class AddDefaultCssFieldToMasterPageGalleries_NoOp : SPSiteWssAction
	{
		// Token: 0x17009DCE RID: 40398
		// (get) Token: 0x0601E8E3 RID: 125155 RVA: 0x00A85D05 File Offset: 0x00A83F05
		public override string Description
		{
			get
			{
				return "Add CustomCssFile field to masterpage galleries in all webs.";
			}
		}

		// Token: 0x0601E8E4 RID: 125156 RVA: 0x00A85D0C File Offset: 0x00A83F0C
		public override void Upgrade()
		{
		}
	}
}
