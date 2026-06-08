namespace Microsoft.Office.Access.Server.Macro;

internal class MacroRecursionLimitException : MacroExecutionException
{
	internal MacroRecursionLimitException(AccessServerMessageId messageId)
		: base(-20341, messageId)
	{
	}

	internal MacroRecursionLimitException(AccessServerMessageId messageId, params object[] args)
		: base(-20341, messageId, args)
	{
	}
}
