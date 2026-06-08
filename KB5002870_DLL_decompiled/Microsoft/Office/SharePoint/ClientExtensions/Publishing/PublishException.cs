using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.SharePoint.ClientExtensions.Publishing;

[Serializable]
public sealed class PublishException : Exception
{
	public PublishException()
	{
	}

	public PublishException(string message)
		: base(message)
	{
	}

	public PublishException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	public PublishException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
