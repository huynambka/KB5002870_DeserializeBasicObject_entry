using System;
using System.Runtime.Serialization;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint;

[Serializable]
internal class IncorrectWebMethodException : WebPartPageUserException
{
	public IncorrectWebMethodException()
	{
	}

	public IncorrectWebMethodException(string message)
		: base(message)
	{
	}

	protected IncorrectWebMethodException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
