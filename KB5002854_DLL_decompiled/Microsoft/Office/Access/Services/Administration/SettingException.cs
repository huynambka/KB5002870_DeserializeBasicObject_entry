using System;

namespace Microsoft.Office.Access.Services.Administration;

[Serializable]
internal class SettingException : AccessServerMessageIdException
{
	internal SettingException(AccessServerMessageId messageId, params object[] args)
		: base(messageId, args)
	{
	}
}
