using System;
using Microsoft.Office.Access.Services.DataServer.WebService;

namespace Microsoft.Office.Access.Services.DataServer;

[Serializable]
internal class SessionException : AccessServerMessageIdException
{
	internal static readonly SessionException RetryErrorInstance = InitStaticSessionException();

	internal static readonly AccessServiceSoap.AdsFaultException PublicRetryErrorInstance = AccessServiceSoap.AdsFaultException.FromEcsRecoverableException(RetryErrorInstance);

	internal SessionException(AccessServerMessageId messageId)
		: base(messageId)
	{
	}

	internal SessionException(AccessServerMessageId messageId, Exception innerException)
		: base(messageId, innerException)
	{
	}

	internal SessionException(AccessServerMessageId messageId, Exception innerException, params object[] args)
		: base(messageId, innerException, args)
	{
	}

	private static SessionException InitStaticSessionException()
	{
		return new SessionException(AccessServerMessageId.RetryError);
	}
}
