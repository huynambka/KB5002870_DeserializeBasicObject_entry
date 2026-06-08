namespace Microsoft.Office.Access.Server.Administration;

internal class PowerShellException : AccessServerMessageIdException
{
	internal PowerShellException(AccessServerMessageId messageId, params object[] args)
		: base(messageId, args)
	{
	}
}
