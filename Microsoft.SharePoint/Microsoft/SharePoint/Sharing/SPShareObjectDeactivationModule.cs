using System;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001EA1 RID: 7841
	internal class SPShareObjectDeactivationModule : ISPShareOperationsModule
	{
		// Token: 0x17005E16 RID: 24086
		// (get) Token: 0x06013611 RID: 79377 RVA: 0x0077246E File Offset: 0x0077066E
		public string Name
		{
			get
			{
				return "SPShareObjectDeactivationModule";
			}
		}

		// Token: 0x06013612 RID: 79378 RVA: 0x00772475 File Offset: 0x00770675
		public bool Process(SPSharePipelineWorkingObject pipelineWorkingObject)
		{
			return pipelineWorkingObject.Share != null && pipelineWorkingObject.Share.Deactivate(pipelineWorkingObject.SystemWeb);
		}

		// Token: 0x06013613 RID: 79379 RVA: 0x00772492 File Offset: 0x00770692
		public bool RollBack(SPSharePipelineWorkingObject pipelineWorkingObject)
		{
			return pipelineWorkingObject.Share != null && pipelineWorkingObject.Share.Activate(pipelineWorkingObject.SystemWeb);
		}
	}
}
