using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Visio.Server.IO;

[Serializable]
public class VsdxFileParseException : Exception
{
	public VsdxFileParseException()
	{
	}

	public VsdxFileParseException(string message)
		: base(message)
	{
	}

	public VsdxFileParseException(string message, Exception inner)
		: base(message, inner)
	{
	}

	protected VsdxFileParseException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
