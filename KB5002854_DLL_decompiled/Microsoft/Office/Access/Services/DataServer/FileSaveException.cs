using System;

namespace Microsoft.Office.Access.Services.DataServer;

[Serializable]
internal class FileSaveException : AccessServerMessageIdException
{
	internal FileSaveException(AccessServerMessageId messageId)
		: base(messageId)
	{
	}

	internal FileSaveException(AccessServerMessageId messageId, params object[] args)
		: base(messageId, args)
	{
	}
}
