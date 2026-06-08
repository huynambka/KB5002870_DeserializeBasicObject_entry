using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Visio.Server.IO;

[Serializable]
public class VsdxFileSaveException : Exception
{
	public VsdxFileSaveException()
	{
	}

	public VsdxFileSaveException(string message)
		: base(message)
	{
	}

	public VsdxFileSaveException(string message, Exception inner)
		: base(message, inner)
	{
	}

	protected VsdxFileSaveException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
