using System;
using System.Collections.Generic;
using Microsoft.SharePoint.WebTemplateExtensions.Model;

namespace Microsoft.SharePoint.WebTemplateExtensions.Actions
{
	// Token: 0x020038DF RID: 14559
	internal interface IScriptActionHandler
	{
		// Token: 0x1700A963 RID: 43363
		// (get) Token: 0x06021B86 RID: 138118
		string Verb { get; }

		// Token: 0x1700A964 RID: 43364
		// (get) Token: 0x06021B87 RID: 138119
		bool IsWebReusable { get; }

		// Token: 0x06021B88 RID: 138120
		void Execute(SPWeb web, ScriptAction recipeAction, IDictionary<Guid, string> binaryDataDict, Action<int, StageExecutionOutcome> updateProgress);

		// Token: 0x06021B89 RID: 138121
		ICollection<string> GetStages(ScriptAction action);
	}
}
