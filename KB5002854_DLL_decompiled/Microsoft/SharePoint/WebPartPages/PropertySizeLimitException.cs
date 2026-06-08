using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.WebPartPages;

[Serializable]
internal class PropertySizeLimitException : WebPartPageUserException
{
	internal PropertySizeLimitException(string message)
		: base(message)
	{
	}

	protected PropertySizeLimitException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
