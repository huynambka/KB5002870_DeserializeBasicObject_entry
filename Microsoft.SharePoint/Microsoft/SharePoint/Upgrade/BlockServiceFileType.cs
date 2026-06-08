using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003282 RID: 12930
	[TargetSchemaVersion("4.0.14.0")]
	internal class BlockServiceFileType : SPWebApplicationAction
	{
		// Token: 0x17009E16 RID: 40470
		// (get) Token: 0x0601E9B5 RID: 125365 RVA: 0x00A88430 File Offset: 0x00A86630
		public override string Description
		{
			get
			{
				return "Upgrades the blocked file types to include .svc";
			}
		}

		// Token: 0x0601E9B6 RID: 125366 RVA: 0x00A88438 File Offset: 0x00A86638
		public override void Upgrade()
		{
			SPWebApplication wssWebApplication = base.WssWebApplication;
			if (!wssWebApplication.BlockedFileExtensions.Contains("svc"))
			{
				wssWebApplication.BlockedFileExtensions.Add("svc");
			}
		}
	}
}
