using System;
using System.Runtime.Serialization;

namespace Microsoft.Ceres.SearchCore.GraphServer;

[Serializable]
public class GraphServerException : Exception
{
	protected GraphServerException(SerializationInfo si, StreamingContext ctx)
		: base(si, ctx)
	{
	}

	public GraphServerException(string msg, Exception inner)
		: base(msg, inner)
	{
	}

	public GraphServerException(string msg)
		: base(msg)
	{
	}

	public GraphServerException()
	{
	}
}
