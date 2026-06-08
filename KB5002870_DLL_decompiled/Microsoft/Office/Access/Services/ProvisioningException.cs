using System;

namespace Microsoft.Office.Access.Services;

[Serializable]
internal class ProvisioningException : AccessServerMessageIdException
{
	internal AccessServerMessageId ServerMessageId { get; set; }

	internal ProvisioningException(string message)
		: base(message)
	{
	}

	internal ProvisioningException(AccessServerMessageId messageId)
		: base(messageId)
	{
		ServerMessageId = messageId;
	}

	internal ProvisioningException(AccessServerMessageId messageId, params object[] args)
		: base(messageId, args)
	{
		ServerMessageId = messageId;
	}
}
