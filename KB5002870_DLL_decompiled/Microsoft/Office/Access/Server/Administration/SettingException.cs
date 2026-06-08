namespace Microsoft.Office.Access.Server.Administration;

internal class SettingException : AccessServerMessageIdException
{
	internal SettingException(AccessServerMessageId messageId, params object[] args)
		: base(messageId, args)
	{
	}
}
