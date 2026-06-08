using System;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001EA0 RID: 7840
	internal class SPShareObjectActivationModule : ISPShareOperationsModule
	{
		// Token: 0x17005E15 RID: 24085
		// (get) Token: 0x0601360D RID: 79373 RVA: 0x00772425 File Offset: 0x00770625
		public string Name
		{
			get
			{
				return "SPShareObjectActivationModule";
			}
		}

		// Token: 0x0601360E RID: 79374 RVA: 0x0077242C File Offset: 0x0077062C
		public bool Process(SPSharePipelineWorkingObject pipelineWorkingObject)
		{
			return pipelineWorkingObject.Share != null && pipelineWorkingObject.Share.Activate(pipelineWorkingObject.SystemWeb);
		}

		// Token: 0x0601360F RID: 79375 RVA: 0x00772449 File Offset: 0x00770649
		public bool RollBack(SPSharePipelineWorkingObject pipelineWorkingObject)
		{
			return pipelineWorkingObject.Share != null && pipelineWorkingObject.Share.Deactivate(pipelineWorkingObject.SystemWeb);
		}
	}
}
