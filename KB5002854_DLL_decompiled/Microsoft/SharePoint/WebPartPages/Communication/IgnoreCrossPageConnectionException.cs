using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.WebPartPages.Communication;

[Serializable]
internal class IgnoreCrossPageConnectionException : WebPartPageUserException
{
	public IgnoreCrossPageConnectionException()
	{
	}

	public IgnoreCrossPageConnectionException(string message)
		: base(message)
	{
	}

	protected IgnoreCrossPageConnectionException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	public IgnoreCrossPageConnectionException(string message, Exception inner)
		: base(message, inner)
	{
	}
}
