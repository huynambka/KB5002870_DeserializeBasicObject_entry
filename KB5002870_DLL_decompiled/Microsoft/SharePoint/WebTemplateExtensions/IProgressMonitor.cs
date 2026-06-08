using System;
using Microsoft.SharePoint.WebTemplateExtensions.Model;

namespace Microsoft.SharePoint.WebTemplateExtensions;

internal interface IProgressMonitor
{
	IProgressWriter ProgressWriter { get; }

	void UpdateProgress(SiteScript recipe, int recipeIndex, int actionIndex, int stageIndex, StageExecutionOutcome outcome);

	Action<int, StageExecutionOutcome> CreateProgressUpdater(SiteScript recipe, int recipeIndex, int actionIndex);
}
