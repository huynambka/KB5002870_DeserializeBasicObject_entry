using System;

namespace Microsoft.Office.Access.Services.Design.Tables;

[Serializable]
internal class TableException : ApplicationDesignException
{
	internal TableException(string message)
		: base(message)
	{
	}

	internal TableException(AccessServerMessageId messageId, params object[] args)
		: base(messageId, args)
	{
	}

	internal TableException(AccessServerMessageId messageId, Exception innerException, params object[] args)
		: base(messageId, innerException, args)
	{
	}
}
