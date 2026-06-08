using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200329F RID: 12959
	[TargetSchemaVersion("16.0.18.0")]
	internal class UpgradeMaxInlineUploadSizeKBSettingTo4080 : SPWebApplicationAction
	{
		// Token: 0x17009E30 RID: 40496
		// (get) Token: 0x0601EA09 RID: 125449 RVA: 0x00A88E47 File Offset: 0x00A87047
		public override string Description
		{
			get
			{
				return "Sets MaxInlineUploadSizeKB to 4080.";
			}
		}

		// Token: 0x0601EA0A RID: 125450 RVA: 0x00A88E4E File Offset: 0x00A8704E
		public override void Upgrade()
		{
		}
	}
}
