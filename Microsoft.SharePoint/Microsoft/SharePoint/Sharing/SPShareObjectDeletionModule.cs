using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E9F RID: 7839
	internal class SPShareObjectDeletionModule : ISPShareOperationsModule
	{
		// Token: 0x17005E14 RID: 24084
		// (get) Token: 0x06013609 RID: 79369 RVA: 0x007723E0 File Offset: 0x007705E0
		public string Name
		{
			get
			{
				return "SPShareObjectDeletionModule";
			}
		}

		// Token: 0x0601360A RID: 79370 RVA: 0x007723E7 File Offset: 0x007705E7
		public bool Process(SPSharePipelineWorkingObject pipelineWorkingObject)
		{
			return pipelineWorkingObject.Share != null && pipelineWorkingObject.Share.Delete(pipelineWorkingObject.SystemWeb);
		}

		// Token: 0x0601360B RID: 79371 RVA: 0x00772404 File Offset: 0x00770604
		public bool RollBack(SPSharePipelineWorkingObject pipelineWorkingObject)
		{
			ULS.SendTraceTag(19522974U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Rollback of share deletion is not possible. Share has been deleted permenantly.");
			return true;
		}
	}
}
