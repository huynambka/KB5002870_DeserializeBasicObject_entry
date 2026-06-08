using System.Collections.Generic;
using Microsoft.SharePoint.Utilities.WebTemplateExtensions;
using Microsoft.SharePoint.WebTemplateExtensions.Model;

namespace Microsoft.SharePoint.WebTemplateExtensions;

internal interface IProgressWriter
{
	IReadOnlyList<SiteScriptActionResult> ActionResults { get; }

	void WriteStages(SiteDesign siteDesign);

	void WriteProgress(SiteScript recipe, int recipeIndex, int actionIndex, int stageIndex, int ordinalStageIndex, StageExecutionOutcome outcome);
}
