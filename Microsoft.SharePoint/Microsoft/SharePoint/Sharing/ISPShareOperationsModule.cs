using System;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E8E RID: 7822
	internal interface ISPShareOperationsModule
	{
		// Token: 0x17005DD1 RID: 24017
		// (get) Token: 0x0601355A RID: 79194
		string Name { get; }

		// Token: 0x0601355B RID: 79195
		bool Process(SPSharePipelineWorkingObject pipelineWorkspace);

		// Token: 0x0601355C RID: 79196
		bool RollBack(SPSharePipelineWorkingObject pipelineWorkingObject);
	}
}
