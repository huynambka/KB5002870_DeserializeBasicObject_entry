using System;
using System.Runtime.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class BpmWarning : BpmException
{
	public BpmWarning()
	{
	}

	public BpmWarning(string msg)
		: base(msg)
	{
	}

	public BpmWarning(string msg, ErrorCode errorCode)
		: base(msg, errorCode)
	{
	}

	public BpmWarning(string msg, Exception exception)
		: base(msg, exception)
	{
	}

	public BpmWarning(string msg, Exception exception, ErrorCode errorCode)
		: base(msg, exception, errorCode)
	{
	}

	protected BpmWarning(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
