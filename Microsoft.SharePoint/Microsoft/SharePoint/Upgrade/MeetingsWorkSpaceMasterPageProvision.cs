using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200330F RID: 13071
	[TargetSchemaVersion("15.0.22.0")]
	internal class MeetingsWorkSpaceMasterPageProvision : SPWebWssAction
	{
		// Token: 0x17009EAB RID: 40619
		// (get) Token: 0x0601EB4E RID: 125774 RVA: 0x00A8C162 File Offset: 0x00A8A362
		public override string Description
		{
			get
			{
				return "Upgrade actions that must act on all meetings workspace webs to provision the new master page.";
			}
		}

		// Token: 0x0601EB4F RID: 125775 RVA: 0x00A8C16C File Offset: 0x00A8A36C
		public override void Upgrade()
		{
			if (this.Web.WebTemplateId == 2)
			{
				base.Log.InfoTag(2458655U, "Provisioning MWSV15 master page in site: {0}\r\nSite Url: {1}", new object[]
				{
					this.Web.Name,
					this.Web.Url
				});
				SPUtility.ProvisionMasterPage(this.Web, "mwsdefaultv15.master", string.Empty, string.Empty, "MWS V15");
				this.Web.ExecuteVisualUpgrade();
			}
		}
	}
}
