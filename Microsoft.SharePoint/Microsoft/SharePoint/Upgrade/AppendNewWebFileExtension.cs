using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003283 RID: 12931
	[TargetSchemaVersion("4.0.15.0", FromBuild = "14.0.4514.1000", ToBuild = "15.0.0.0")]
	internal class AppendNewWebFileExtension : SPWebApplicationAction
	{
		// Token: 0x17009E17 RID: 40471
		// (get) Token: 0x0601E9B8 RID: 125368 RVA: 0x00A88476 File Offset: 0x00A86676
		public override string Description
		{
			get
			{
				return "Upgrades the Web file extension to include xsf";
			}
		}

		// Token: 0x0601E9B9 RID: 125369 RVA: 0x00A88480 File Offset: 0x00A86680
		public override void Upgrade()
		{
			SPWebApplication wssWebApplication = base.WssWebApplication;
			if (!wssWebApplication.WebFileExtensions.Contains("xsf"))
			{
				wssWebApplication.WebFileExtensions.Add("xsf");
			}
		}
	}
}
