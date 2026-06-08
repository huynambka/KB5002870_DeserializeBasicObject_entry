using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003262 RID: 12898
	[TargetSchemaVersion("15.0.4.0")]
	internal class AddPOTMParser : SPWebServiceAction
	{
		// Token: 0x17009DF8 RID: 40440
		// (get) Token: 0x0601E955 RID: 125269 RVA: 0x00A876D3 File Offset: 0x00A858D3
		public override string Description
		{
			get
			{
				return "Add SPDocumentParser.OfficeParser for POTM files.";
			}
		}

		// Token: 0x0601E956 RID: 125270 RVA: 0x00A876DC File Offset: 0x00A858DC
		public override void Upgrade()
		{
			SPWebService webService = base.WebService;
			SPDocumentParser spdocumentParser = new SPDocumentParser("SharePoint.SPDocumentParser.OfficeParser", "potm");
			webService.PluggableParsers.Add("potm", spdocumentParser);
			webService.Update();
		}

		// Token: 0x04019389 RID: 103305
		private const string ProgID = "SharePoint.SPDocumentParser.OfficeParser";

		// Token: 0x0401938A RID: 103306
		private const string Ext = "potm";
	}
}
