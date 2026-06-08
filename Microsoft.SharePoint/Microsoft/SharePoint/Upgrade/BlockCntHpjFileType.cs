using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003278 RID: 12920
	[TargetSchemaVersion("3.2.1.0")]
	internal class BlockCntHpjFileType : SPWebApplicationAction
	{
		// Token: 0x0601E999 RID: 125337 RVA: 0x00A87D04 File Offset: 0x00A85F04
		public override void Upgrade()
		{
			SPWebApplication wssWebApplication = base.WssWebApplication;
			if (!wssWebApplication.BlockedFileExtensions.Contains("cnt"))
			{
				wssWebApplication.BlockedFileExtensions.Add("cnt");
			}
			if (!wssWebApplication.BlockedFileExtensions.Contains("hpj"))
			{
				wssWebApplication.BlockedFileExtensions.Add("hpj");
			}
		}
	}
}
