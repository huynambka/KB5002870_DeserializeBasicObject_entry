using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001ED8 RID: 7896
	internal class SPSharePrincipalAccessRemovalModule : ISPShareOperationsModule
	{
		// Token: 0x17005EC4 RID: 24260
		// (get) Token: 0x0601390B RID: 80139 RVA: 0x00791057 File Offset: 0x0078F257
		public string Name
		{
			get
			{
				return "SPSharePrincipalAccessRemovalModule";
			}
		}

		// Token: 0x0601390C RID: 80140 RVA: 0x0079105E File Offset: 0x0078F25E
		public bool Process(SPSharePipelineWorkingObject pipelineWorkingObject)
		{
			return true;
		}

		// Token: 0x0601390D RID: 80141 RVA: 0x00791061 File Offset: 0x0078F261
		public bool RollBack(SPSharePipelineWorkingObject pipelineWorkingObject)
		{
			ULS.SendTraceTag(22057108U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Rollback of sharing principal access removal is not possible. Sharing link access has been deleted permenantly.");
			return true;
		}
	}
}
