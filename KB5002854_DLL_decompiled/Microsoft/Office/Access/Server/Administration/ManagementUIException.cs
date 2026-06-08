namespace Microsoft.Office.Access.Server.Administration;

internal class ManagementUIException : AccessServerMessageIdException
{
	internal ManagementUIException(AccessServerMessageId messageId, params object[] args)
		: base(messageId, args)
	{
	}
}
