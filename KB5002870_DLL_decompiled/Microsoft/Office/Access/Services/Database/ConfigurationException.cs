using System;

namespace Microsoft.Office.Access.Services.Database;

[Serializable]
internal class ConfigurationException : AccessServerMessageIdException
{
	internal ConfigurationException(string message)
		: base(message)
	{
	}

	internal ConfigurationException(AccessServerMessageId messageId)
		: base(messageId)
	{
	}

	internal ConfigurationException(AccessServerMessageId messageId, params object[] args)
		: base(messageId, args)
	{
	}
}
