using System;
using System.Runtime.Serialization;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint;

internal class MaxServerControlsExceededException : WebPartPageUserException
{
	public MaxServerControlsExceededException()
	{
	}

	public MaxServerControlsExceededException(string message)
		: base(message)
	{
	}

	public MaxServerControlsExceededException(string message, Exception inner)
		: base(message, inner)
	{
	}

	protected MaxServerControlsExceededException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
