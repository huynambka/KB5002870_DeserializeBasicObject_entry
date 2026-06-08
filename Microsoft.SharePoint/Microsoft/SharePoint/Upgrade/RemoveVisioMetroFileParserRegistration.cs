using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200326D RID: 12909
	[TargetSchemaVersion("16.0.10.0")]
	internal class RemoveVisioMetroFileParserRegistration : SPWebServiceAction
	{
		// Token: 0x17009E03 RID: 40451
		// (get) Token: 0x0601E976 RID: 125302 RVA: 0x00A879F7 File Offset: 0x00A85BF7
		public override string Description
		{
			get
			{
				return "Remove SPDocumentParser.OfficeParser for Visio Metro files.";
			}
		}

		// Token: 0x0601E977 RID: 125303 RVA: 0x00A87A00 File Offset: 0x00A85C00
		public override void Upgrade()
		{
			string[] array = new string[] { "vsdx", "vsdm", "vstx", "vstm", "vssx", "vssm" };
			bool flag = false;
			SPWebService webService = base.WebService;
			base.Log.InfoTag(17842253U, "Unregistering Visio Metro extensions for WebService: " + webService.Name);
			foreach (string text in array)
			{
				if (webService.PluggableParsers.Remove(text))
				{
					flag = true;
				}
			}
			if (flag)
			{
				base.Log.InfoTag(17842254U, "Committing new info to DB");
				webService.Update();
			}
		}
	}
}
