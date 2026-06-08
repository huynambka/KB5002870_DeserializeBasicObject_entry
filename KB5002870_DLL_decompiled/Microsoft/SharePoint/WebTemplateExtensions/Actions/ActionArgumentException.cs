using System;

namespace Microsoft.SharePoint.WebTemplateExtensions.Actions;

internal class ActionArgumentException : Exception
{
	internal StageExecutionOutcome Outcome { get; private set; }

	internal ActionArgumentException(StageExecutionOutcome outcome)
	{
		Outcome = outcome;
	}
}
