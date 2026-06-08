namespace Microsoft.Office.Access.Server.Data;

internal sealed class EntityThrottleException : AccessServerMessageIdException
{
	internal EntityThrottleException(string listName)
		: base(AccessServerMessageId.DataException_MaxRecordsInTableExceeded, listName)
	{
	}
}
