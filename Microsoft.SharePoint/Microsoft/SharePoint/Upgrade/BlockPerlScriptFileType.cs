using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003284 RID: 12932
	[TargetSchemaVersion("4.0.16.0")]
	internal class BlockPerlScriptFileType : SPWebApplicationAction
	{
		// Token: 0x0601E9BB RID: 125371 RVA: 0x00A884C0 File Offset: 0x00A866C0
		public override void Upgrade()
		{
			SPWebApplication wssWebApplication = base.WssWebApplication;
			if (!wssWebApplication.BlockedFileExtensions.Contains("pl"))
			{
				wssWebApplication.BlockedFileExtensions.Add("pl");
			}
			if (!wssWebApplication.BlockedFileExtensions.Contains("mcf"))
			{
				wssWebApplication.BlockedFileExtensions.Add("mcf");
			}
			if (!wssWebApplication.BlockedFileExtensions.Contains("grp"))
			{
				wssWebApplication.BlockedFileExtensions.Add("grp");
			}
		}
	}
}
