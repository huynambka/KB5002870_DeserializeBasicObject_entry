using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003274 RID: 12916
	[TargetSchemaVersion("16.0.21.0")]
	internal class UpdateSuitenavSettings : SPWebServiceAction
	{
		// Token: 0x17009E0A RID: 40458
		// (get) Token: 0x0601E98B RID: 125323 RVA: 0x00A87C8C File Offset: 0x00A85E8C
		public override string Description
		{
			get
			{
				return "Update SPWebService SuiteNav Settings.";
			}
		}

		// Token: 0x0601E98C RID: 125324 RVA: 0x00A87C93 File Offset: 0x00A85E93
		public override void Upgrade()
		{
		}
	}
}
