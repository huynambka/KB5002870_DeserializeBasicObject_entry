using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200330A RID: 13066
	[TargetSchemaVersion("15.0.10.0")]
	internal class ProvisionMasterPagePreviews : SPWebWssAction
	{
		// Token: 0x17009EA6 RID: 40614
		// (get) Token: 0x0601EB3F RID: 125759 RVA: 0x00A8BDFD File Offset: 0x00A89FFD
		public override string Description
		{
			get
			{
				return "Provision master page preview files.";
			}
		}

		// Token: 0x0601EB40 RID: 125760 RVA: 0x00A8BE04 File Offset: 0x00A8A004
		public override void Upgrade()
		{
			SPWeb web = this.Web;
			base.Log.InfoTag(2458647U, "Provisioning seattle.preview file in site: {0}\r\nSite Url: {1}", new object[] { web.Name, web.Url });
			SPUtility.ProvisionMasterPage(web, "seattle.preview", null, null, "seattle preview");
		}
	}
}
