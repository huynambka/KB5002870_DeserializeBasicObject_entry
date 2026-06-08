using System;
using System.Collections.Generic;
using Microsoft.SharePoint.WebTemplateExtensions.Model;

namespace Microsoft.SharePoint.WebTemplateExtensions.Actions;

internal interface IScriptActionHandler
{
	string Verb { get; }

	bool IsWebReusable { get; }

	void Execute(SPWeb web, ScriptAction recipeAction, IDictionary<Guid, string> binaryDataDict, Action<int, StageExecutionOutcome> updateProgress);

	ICollection<string> GetStages(ScriptAction action);
}
