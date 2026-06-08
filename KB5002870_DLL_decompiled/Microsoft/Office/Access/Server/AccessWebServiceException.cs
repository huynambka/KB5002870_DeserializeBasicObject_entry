using System;

namespace Microsoft.Office.Access.Server;

internal sealed class AccessWebServiceException : AccessServerMessageIdException
{
	internal AccessWebServiceException()
		: base(AccessServerMessageId.InternalError)
	{
	}

	internal AccessWebServiceException(string message)
		: base(message)
	{
	}

	internal AccessWebServiceException(AccessServerMessageId messageId, params object[] args)
		: base(messageId, args)
	{
	}

	internal AccessWebServiceException(AccessServerMessageId messageId, Exception innerException)
		: base(messageId, innerException)
	{
	}
}
