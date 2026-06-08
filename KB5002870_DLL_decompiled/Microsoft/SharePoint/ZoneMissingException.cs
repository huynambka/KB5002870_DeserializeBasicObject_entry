using System.Runtime.Serialization;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint;

internal class ZoneMissingException : WebPartPageUserException
{
	internal ZoneMissingException(string message)
		: base(message)
	{
	}

	protected ZoneMissingException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
