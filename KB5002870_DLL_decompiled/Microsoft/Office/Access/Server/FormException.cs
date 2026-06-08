namespace Microsoft.Office.Access.Server;

internal sealed class FormException : AccessServerMessageIdException
{
	internal FormException(AccessServerMessageId exceptionMessageId)
		: base(exceptionMessageId)
	{
	}
}
