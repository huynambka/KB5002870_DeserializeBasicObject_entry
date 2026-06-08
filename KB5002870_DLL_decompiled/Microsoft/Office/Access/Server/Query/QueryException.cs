namespace Microsoft.Office.Access.Server.Query;

internal class QueryException : AccessServerMessageIdException
{
	internal QueryException(AccessServerMessageId messageId, params object[] args)
		: base(messageId, args)
	{
	}
}
