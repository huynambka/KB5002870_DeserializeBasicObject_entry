using System;

namespace Microsoft.Office.Access.Services.Administration;

[Serializable]
internal class ManagementUIException : AccessServerMessageIdException
{
	internal ManagementUIException(AccessServerMessageId messageId, params object[] args)
		: base(messageId, args)
	{
	}
}
