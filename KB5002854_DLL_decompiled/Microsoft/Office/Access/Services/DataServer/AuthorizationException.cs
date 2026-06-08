using System;

namespace Microsoft.Office.Access.Services.DataServer;

[Serializable]
internal class AuthorizationException : AccessServerMessageIdException
{
	internal AuthorizationException(AccessServerMessageId messageId, params object[] args)
		: base(messageId, args)
	{
	}
}
