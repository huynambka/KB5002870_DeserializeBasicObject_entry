using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

[Serializable]
internal class ExchangeSyncEmailAddressInvalidException : Exception
{
	public ExchangeSyncEmailAddressInvalidException()
	{
	}

	public ExchangeSyncEmailAddressInvalidException(string message)
		: base(message)
	{
	}

	public ExchangeSyncEmailAddressInvalidException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	public ExchangeSyncEmailAddressInvalidException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
