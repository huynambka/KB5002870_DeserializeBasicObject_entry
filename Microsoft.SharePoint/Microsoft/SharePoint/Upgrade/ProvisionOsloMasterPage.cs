using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200330C RID: 13068
	[TargetSchemaVersion("15.0.15.0")]
	internal class ProvisionOsloMasterPage : SPWebWssAction
	{
		// Token: 0x17009EA8 RID: 40616
		// (get) Token: 0x0601EB45 RID: 125765 RVA: 0x00A8BF58 File Offset: 0x00A8A158
		public override string Description
		{
			get
			{
				return "Provision Oslo master page for O15 onto all webs.";
			}
		}

		// Token: 0x0601EB46 RID: 125766 RVA: 0x00A8BF60 File Offset: 0x00A8A160
		public override void Upgrade()
		{
			base.Log.InfoTag(2458650U, "Provisioning Oslo master page in site: {0}\r\nSite Url: {1}", new object[]
			{
				this.Web.Name,
				this.Web.Url
			});
			SPUtility.ProvisionMasterPage(this.Web, "oslo.master", null, null, "oslo");
		}
	}
}
