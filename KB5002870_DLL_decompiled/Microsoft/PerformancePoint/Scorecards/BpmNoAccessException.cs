using System;
using System.Runtime.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class BpmNoAccessException : BpmException
{
	public BpmNoAccessException()
	{
	}

	public BpmNoAccessException(string msg, Exception exception)
		: base(msg, exception)
	{
	}

	public BpmNoAccessException(string msg)
		: base(msg)
	{
	}

	protected BpmNoAccessException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
