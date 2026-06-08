namespace Microsoft.Office.Access.Server.Query;

internal class QueryThrottleException : AccessServerMessageIdException
{
	internal QueryThrottleException(AccessServerMessageId exceptionId, params object[] args)
		: base(exceptionId, args)
	{
	}
}
