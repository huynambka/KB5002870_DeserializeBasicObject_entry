using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Utilities.WebTemplateExtensions;
using Microsoft.SharePoint.WebTemplateExtensions.Model;

namespace Microsoft.SharePoint.WebTemplateExtensions
{
	// Token: 0x020038F9 RID: 14585
	internal interface IProgressWriter
	{
		// Token: 0x06021C47 RID: 138311
		void WriteStages(SiteDesign siteDesign);

		// Token: 0x1700A991 RID: 43409
		// (get) Token: 0x06021C48 RID: 138312
		IReadOnlyList<SiteScriptActionResult> ActionResults { get; }

		// Token: 0x06021C49 RID: 138313
		void WriteProgress(SiteScript recipe, int recipeIndex, int actionIndex, int stageIndex, int ordinalStageIndex, StageExecutionOutcome outcome);
	}
}
