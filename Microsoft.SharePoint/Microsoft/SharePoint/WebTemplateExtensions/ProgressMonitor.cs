using System;
using Microsoft.SharePoint.WebTemplateExtensions.Model;

namespace Microsoft.SharePoint.WebTemplateExtensions
{
	// Token: 0x020038FB RID: 14587
	internal class ProgressMonitor : IProgressMonitor
	{
		// Token: 0x1700A992 RID: 43410
		// (get) Token: 0x06021C4B RID: 138315 RVA: 0x00BC6FC8 File Offset: 0x00BC51C8
		// (set) Token: 0x06021C4C RID: 138316 RVA: 0x00BC6FD0 File Offset: 0x00BC51D0
		public IProgressWriter ProgressWriter { get; private set; }

		// Token: 0x06021C4D RID: 138317 RVA: 0x00BC6FD9 File Offset: 0x00BC51D9
		public ProgressMonitor(IProgressWriter progressWriter = null)
		{
			this.ProgressWriter = progressWriter;
		}

		// Token: 0x06021C4E RID: 138318 RVA: 0x00BC6FE8 File Offset: 0x00BC51E8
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
			if (this.ProgressWriter != null)
			{
				this.ProgressWriter.WriteProgress(recipe, recipeIndex, actionIndex, stageIndex, this._ordinalStageIndex, outcome);
			}
			this._ordinalStageIndex++;
		}

		// Token: 0x06021C4F RID: 138319 RVA: 0x00BC7094 File Offset: 0x00BC5294
		public Action<int, StageExecutionOutcome> CreateProgressUpdater(SiteScript recipe, int recipeIndex, int actionIndex)
		{
			return delegate(int stageIndex, StageExecutionOutcome outcome)
			{
				this.UpdateProgress(recipe, recipeIndex, actionIndex, stageIndex, outcome);
			};
		}

		// Token: 0x0401B255 RID: 111189
		private int _ordinalStageIndex;
	}
}
