using System;

namespace Microsoft.Office.Access.Services.Database;

[Serializable]
internal class DatabaseStorageException : AccessServerMessageIdException
{
	internal DatabaseStorageException(AccessServerMessageId messageId)
		: this(messageId, null)
	{
	}

	internal DatabaseStorageException(AccessServerMessageId messageId, Exception innerException)
		: this(messageId, innerException, null)
	{
	}

	internal DatabaseStorageException(AccessServerMessageId messageId, Exception innerException, params object[] args)
		: base(messageId, innerException, args)
	{
	}
}
