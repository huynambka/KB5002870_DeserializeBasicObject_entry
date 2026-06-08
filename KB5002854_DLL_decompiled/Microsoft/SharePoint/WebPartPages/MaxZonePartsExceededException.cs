using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.WebPartPages;

[Serializable]
internal class MaxZonePartsExceededException : WebPartPageUserException
{
	public MaxZonePartsExceededException()
	{
	}

	public MaxZonePartsExceededException(string message)
		: base(message)
	{
	}

	public MaxZonePartsExceededException(string message, Exception inner)
		: base(message, inner)
	{
	}

	protected MaxZonePartsExceededException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
