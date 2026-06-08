namespace Microsoft.Office.Access.Server.Macro;

internal class MacroWorkflowLimitException : MacroExecutionException
{
	internal MacroWorkflowLimitException()
		: base(-4004, AccessServerMessageId.MacroExecutionException_MacroLimitExceeded)
	{
	}
}
