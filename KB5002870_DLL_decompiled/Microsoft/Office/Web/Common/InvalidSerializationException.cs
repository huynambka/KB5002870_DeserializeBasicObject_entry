using System;

namespace Microsoft.Office.Web.Common;

[Serializable]
public class InvalidSerializationException : OfficeServiceException
{
	public InvalidSerializationException()
	{
	}

	public InvalidSerializationException(string message)
		: base(message)
	{
	}

	public InvalidSerializationException(string message, Exception e)
		: base(message, e)
	{
	}
}
