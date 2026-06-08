using System;

namespace Microsoft.Office.Access.Services.Administration;

[Serializable]
internal class PowerShellException : AccessServerMessageIdException
{
	internal PowerShellException(AccessServerMessageId messageId, params object[] args)
		: base(messageId, args)
	{
	}
}
