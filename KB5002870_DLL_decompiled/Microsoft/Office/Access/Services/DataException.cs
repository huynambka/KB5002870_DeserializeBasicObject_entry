using System;

namespace Microsoft.Office.Access.Services;

[Serializable]
internal class DataException : AccessServerMessageIdException
{
	internal DataException(AccessServerMessageId messageId, params object[] args)
		: base(messageId, args)
	{
	}
}
