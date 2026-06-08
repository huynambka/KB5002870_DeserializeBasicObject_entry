using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200328D RID: 12941
	[TargetSchemaVersion("15.0.11.0")]
	internal class BlockJSONAndVSIXAndXAMLXFileType : SPWebApplicationAction
	{
		// Token: 0x17009E1E RID: 40478
		// (get) Token: 0x0601E9D3 RID: 125395 RVA: 0x00A88839 File Offset: 0x00A86A39
		public override string Description
		{
			get
			{
				return "Add a few unsafe file types to the blocked extensions list.";
			}
		}

		// Token: 0x0601E9D4 RID: 125396 RVA: 0x00A88840 File Offset: 0x00A86A40
		public override void Upgrade()
		{
			SPWebApplication wssWebApplication = base.WssWebApplication;
			if (!wssWebApplication.BlockedFileExtensions.Contains("json"))
			{
				wssWebApplication.BlockedFileExtensions.Add("json");
			}
			if (!wssWebApplication.BlockedFileExtensions.Contains("vsix"))
			{
				wssWebApplication.BlockedFileExtensions.Add("vsix");
			}
			if (!wssWebApplication.BlockedFileExtensions.Contains("xamlx"))
			{
				wssWebApplication.BlockedFileExtensions.Add("xamlx");
			}
		}
	}
}
