using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200327A RID: 12922
	[TargetSchemaVersion("4.0.4.0", FromBuild = "12.0.0.4518", ToBuild = "16.0.0.0")]
	internal class EnsureWebApplicationJobs : SPWebApplicationAction
	{
		// Token: 0x17009E0F RID: 40463
		// (get) Token: 0x0601E99E RID: 125342 RVA: 0x00A87E54 File Offset: 0x00A86054
		public override string Description
		{
			get
			{
				return "Ensure default job definitions exist for the web application.";
			}
		}

		// Token: 0x0601E99F RID: 125343 RVA: 0x00A87E5C File Offset: 0x00A8605C
		public override void Upgrade()
		{
			SPWebApplication wssWebApplication = base.WssWebApplication;
			if (!(wssWebApplication is SPAdministrationWebApplication))
			{
				SPTimerService.EnsureDefaultWebApplicationJobs(wssWebApplication);
			}
		}
	}
}
