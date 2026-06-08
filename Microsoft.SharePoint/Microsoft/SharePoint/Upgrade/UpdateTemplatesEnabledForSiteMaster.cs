using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003275 RID: 12917
	[TargetSchemaVersion("16.0.24.0")]
	internal sealed class UpdateTemplatesEnabledForSiteMaster : SPWebServiceAction
	{
		// Token: 0x17009E0B RID: 40459
		// (get) Token: 0x0601E98E RID: 125326 RVA: 0x00A87C9D File Offset: 0x00A85E9D
		public override string Description
		{
			get
			{
				return "Upgrade action to add REDIRECTSITE#0 into TemplatesEnabledForSiteMaster ";
			}
		}

		// Token: 0x0601E98F RID: 125327 RVA: 0x00A87CA4 File Offset: 0x00A85EA4
		public override void Upgrade()
		{
		}

		// Token: 0x0401938B RID: 103307
		private static readonly Guid enableRedirectSiteTemplateKillSwitch = new Guid("C49E916B-82D6-4A38-AB09-2058948D20B8");
	}
}
