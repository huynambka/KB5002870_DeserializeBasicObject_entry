using System;

namespace Microsoft.SharePoint.WebTemplateExtensions.Actions
{
	// Token: 0x020038E5 RID: 14565
	internal class ActionArgumentException : Exception
	{
		// Token: 0x1700A96D RID: 43373
		// (get) Token: 0x06021BB8 RID: 138168 RVA: 0x00BC04C0 File Offset: 0x00BBE6C0
		// (set) Token: 0x06021BB9 RID: 138169 RVA: 0x00BC04C8 File Offset: 0x00BBE6C8
		internal StageExecutionOutcome Outcome { get; private set; }

		// Token: 0x06021BBA RID: 138170 RVA: 0x00BC04D1 File Offset: 0x00BBE6D1
		internal ActionArgumentException(StageExecutionOutcome outcome)
		{
			this.Outcome = outcome;
		}
	}
}
