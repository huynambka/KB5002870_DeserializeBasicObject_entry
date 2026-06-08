using System;
using Microsoft.SharePoint.WebTemplateExtensions.Model;

namespace Microsoft.SharePoint.WebTemplateExtensions;

internal class ProgressMonitor : IProgressMonitor
{
	private int _ordinalStageIndex;

	public IProgressWriter ProgressWriter { get; private set; }

	public ProgressMonitor(IProgressWriter progressWriter = null)
	{
		ProgressWriter = progressWriter;
	}

	public void UpdateProgress(SiteScript recipe, int recipeIndex, int actionIndex, int stageIndex, StageExecutionOutcome outcome)
	{
		if (actionIndex < 0 || actionIndex >= recipe.actions.Count)
		{
			throw new ArgumentException("actionIndex");
		}
		if (stageIndex < 0 || stageIndex >= recipe.actions[actionIndex].stages.Count)
		{
			throw new ArgumentException("stageIndex");
		}
		if (ProgressWriter != null)
		{
			ProgressWriter.WriteProgress(recipe, recipeIndex, actionIndex, stageIndex, _ordinalStageIndex, outcome);
		}
		_ordinalStageIndex++;
	}

	public Action<int, StageExecutionOutcome> CreateProgressUpdater(SiteScript recipe, int recipeIndex, int actionIndex)
	{
		return delegate(int stageIndex, StageExecutionOutcome outcome)
		{
			UpdateProgress(recipe, recipeIndex, actionIndex, stageIndex, outcome);
		};
	}
}
