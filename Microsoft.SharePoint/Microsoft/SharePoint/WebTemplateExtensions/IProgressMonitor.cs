using System;
using Microsoft.SharePoint.WebTemplateExtensions.Model;

namespace Microsoft.SharePoint.WebTemplateExtensions
{
	// Token: 0x020038F8 RID: 14584
	internal interface IProgressMonitor
	{
		// Token: 0x1700A990 RID: 43408
		// (get) Token: 0x06021C44 RID: 138308
		IProgressWriter ProgressWriter { get; }

		// Token: 0x06021C45 RID: 138309
		void UpdateProgress(SiteScript recipe, int recipeIndex, int actionIndex, int stageIndex, StageExecutionOutcome outcome);

		// Token: 0x06021C46 RID: 138310
		Action<int, StageExecutionOutcome> CreateProgressUpdater(SiteScript recipe, int recipeIndex, int actionIndex);
	}
}
