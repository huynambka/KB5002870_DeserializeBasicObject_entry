using System;
using System.Runtime.Serialization;

namespace Microsoft.Ceres.SearchCore.FastServer;

[Serializable]
public class FastServerException : Exception
{
	protected FastServerException(SerializationInfo si, StreamingContext ctx)
		: base(si, ctx)
	{
	}

	public FastServerException(string msg, Exception inner)
		: base(msg, inner)
	{
	}

	public FastServerException(string msg)
		: base(msg)
	{
	}

	public FastServerException()
	{
	}
}
