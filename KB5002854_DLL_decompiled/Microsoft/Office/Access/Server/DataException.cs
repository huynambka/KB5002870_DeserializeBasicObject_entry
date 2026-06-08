namespace Microsoft.Office.Access.Server;

internal class DataException : AccessServerMessageIdException
{
	internal DataException(AccessServerMessageId messageId, params object[] args)
		: base(messageId, args)
	{
	}
}
