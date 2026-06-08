using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200329A RID: 12954
	[TargetSchemaVersion("16.0.13.0")]
	internal class ClearBlockedFileExtensionsAction : SPWebApplicationAction
	{
		// Token: 0x17009E2B RID: 40491
		// (get) Token: 0x0601E9FA RID: 125434 RVA: 0x00A88C6B File Offset: 0x00A86E6B
		public override string Description
		{
			get
			{
				return "Clears the blocked file extensions list.";
			}
		}

		// Token: 0x0601E9FB RID: 125435 RVA: 0x00A88C74 File Offset: 0x00A86E74
		public override void Upgrade()
		{
			if (!SPGlobal.IsSPO)
			{
				return;
			}
			SPWebApplication wssWebApplication = base.WssWebApplication;
			string[] array = new string[] { "ashx", "asmx", "json", "soap", "svc", "xamlx" };
			ICollection<string> blockedFileExtensions = wssWebApplication.BlockedFileExtensions;
			ICollection<string> blockedAspNetExtensions = wssWebApplication.BlockedAspNetExtensions;
			foreach (string text in array)
			{
				if (!blockedAspNetExtensions.Contains(text))
				{
					blockedAspNetExtensions.Add(text);
				}
				if (blockedFileExtensions.Contains(text))
				{
					blockedFileExtensions.Remove(text);
				}
			}
		}
	}
}
