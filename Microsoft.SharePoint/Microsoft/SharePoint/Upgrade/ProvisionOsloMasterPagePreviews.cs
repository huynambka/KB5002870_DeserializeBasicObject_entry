using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200330E RID: 13070
	[TargetSchemaVersion("15.0.20.0")]
	internal class ProvisionOsloMasterPagePreviews : SPWebWssAction
	{
		// Token: 0x17009EAA RID: 40618
		// (get) Token: 0x0601EB4B RID: 125771 RVA: 0x00A8C0F4 File Offset: 0x00A8A2F4
		public override string Description
		{
			get
			{
				return "Provision oslo master page preview files.";
			}
		}

		// Token: 0x0601EB4C RID: 125772 RVA: 0x00A8C0FC File Offset: 0x00A8A2FC
		public override void Upgrade()
		{
			base.Log.InfoTag(2458654U, "Provisioning oslo.preview file in site: {0}\r\nSite Url: {1}", new object[]
			{
				this.Web.Name,
				this.Web.Url
			});
			SPUtility.ProvisionMasterPage(this.Web, "oslo.preview", null, null, "oslo preview");
		}
	}
}
