using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.WebPartPages.Communication;

[Serializable]
internal class ConnectionFailedException : WebPartPageUserException
{
	public ConnectionFailedException()
	{
	}

	public ConnectionFailedException(string message)
		: base(message)
	{
	}

	public ConnectionFailedException(string message, Exception inner)
		: base(message, inner)
	{
	}

	protected ConnectionFailedException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
