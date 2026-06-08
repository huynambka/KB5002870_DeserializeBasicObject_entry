using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200329C RID: 12956
	[TargetSchemaVersion("16.0.15.0")]
	internal class SetNewMaxFileSize10G : SPWebApplicationAction
	{
		// Token: 0x17009E2D RID: 40493
		// (get) Token: 0x0601EA00 RID: 125440 RVA: 0x00A88D9B File Offset: 0x00A86F9B
		public override string Description
		{
			get
			{
				return "Set the new (10GB) maximum file size value.";
			}
		}

		// Token: 0x0601EA01 RID: 125441 RVA: 0x00A88DA4 File Offset: 0x00A86FA4
		public override void Upgrade()
		{
			SPWebApplication wssWebApplication = base.WssWebApplication;
			wssWebApplication.MaximumFileSize = 10240;
			wssWebApplication.Update();
		}
	}
}
