using System;
using System.Runtime.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class BpmDevException : BpmException
{
	public BpmDevException()
	{
	}

	public BpmDevException(string msg)
		: base(msg)
	{
	}

	public BpmDevException(string msg, ErrorCode errorCode)
		: base(msg, errorCode)
	{
	}

	public BpmDevException(string msg, Exception exception)
		: base(msg, exception)
	{
	}

	public BpmDevException(string msg, Exception exception, ErrorCode errorCode)
		: base(msg, exception, errorCode)
	{
	}

	protected BpmDevException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
