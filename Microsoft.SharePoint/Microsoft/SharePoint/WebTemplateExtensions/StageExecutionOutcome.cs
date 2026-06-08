using System;

namespace Microsoft.SharePoint.WebTemplateExtensions
{
	// Token: 0x02003907 RID: 14599
	internal class StageExecutionOutcome
	{
		// Token: 0x06021C62 RID: 138338 RVA: 0x00BC7CB6 File Offset: 0x00BC5EB6
		public StageExecutionOutcome(StageExecutionOutcome.Outcomes outcome)
		{
			this.Outcome = outcome;
		}

		// Token: 0x06021C63 RID: 138339 RVA: 0x00BC7CC5 File Offset: 0x00BC5EC5
		public StageExecutionOutcome(StageExecutionOutcome.Outcomes outcome, string text)
			: this(outcome)
		{
			this.Text = text;
		}

		// Token: 0x0401B286 RID: 111238
		public StageExecutionOutcome.Outcomes Outcome;

		// Token: 0x0401B287 RID: 111239
		public string Text;

		// Token: 0x02003908 RID: 14600
		public enum Outcomes
		{
			// Token: 0x0401B289 RID: 111241
			Success,
			// Token: 0x0401B28A RID: 111242
			Failed,
			// Token: 0x0401B28B RID: 111243
			NoOp,
			// Token: 0x0401B28C RID: 111244
			SucceededWithException
		}
	}
}
