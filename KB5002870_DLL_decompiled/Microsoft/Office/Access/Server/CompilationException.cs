namespace Microsoft.Office.Access.Server;

internal class CompilationException : AccessServerMessageIdException
{
	internal CompilationException(string message)
		: base(message)
	{
	}

	internal CompilationException(AccessServerMessageId messageId, params object[] args)
		: base(messageId, args)
	{
	}
}
