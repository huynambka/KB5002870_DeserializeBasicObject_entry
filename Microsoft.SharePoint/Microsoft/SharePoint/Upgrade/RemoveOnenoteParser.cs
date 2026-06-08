using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003261 RID: 12897
	[TargetSchemaVersion("15.0.3.0")]
	internal class RemoveOnenoteParser : SPWebServiceAction
	{
		// Token: 0x17009DF7 RID: 40439
		// (get) Token: 0x0601E952 RID: 125266 RVA: 0x00A87696 File Offset: 0x00A85896
		public override string Description
		{
			get
			{
				return "Remove the Onenote Parser.";
			}
		}

		// Token: 0x0601E953 RID: 125267 RVA: 0x00A876A0 File Offset: 0x00A858A0
		public override void Upgrade()
		{
			SPWebService webService = base.WebService;
			webService.PluggableParsers.Remove("OneNote.SPDocumentParser.OneParser");
			webService.Update();
		}
	}
}
