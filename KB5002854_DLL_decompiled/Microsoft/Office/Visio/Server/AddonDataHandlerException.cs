using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Visio.Server;

[Serializable]
public class AddonDataHandlerException : Exception
{
	public AddonDataHandlerException()
	{
	}

	public AddonDataHandlerException(string message)
		: base(message)
	{
	}

	public AddonDataHandlerException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected AddonDataHandlerException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
