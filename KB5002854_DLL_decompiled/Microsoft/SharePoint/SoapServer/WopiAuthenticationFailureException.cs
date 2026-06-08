using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.SoapServer;

[Serializable]
public class WopiAuthenticationFailureException : Exception
{
	public WopiAuthenticationFailureException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	public WopiAuthenticationFailureException(string message)
		: base(message)
	{
	}

	public WopiAuthenticationFailureException()
	{
	}

	protected WopiAuthenticationFailureException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
