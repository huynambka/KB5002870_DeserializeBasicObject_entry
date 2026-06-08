using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003260 RID: 12896
	[TargetSchemaVersion("15.0.2.0")]
	internal class ChangeAllowDownloadDefault : SPWebServiceAction
	{
		// Token: 0x17009DF6 RID: 40438
		// (get) Token: 0x0601E94F RID: 125263 RVA: 0x00A8765F File Offset: 0x00A8585F
		public override string Description
		{
			get
			{
				return "Change AllowDownload default.";
			}
		}

		// Token: 0x0601E950 RID: 125264 RVA: 0x00A87668 File Offset: 0x00A85868
		public override void Upgrade()
		{
			SPWebService webService = base.WebService;
			webService.AntivirusSettings.AllowDownload = true;
			webService.Update();
		}
	}
}
