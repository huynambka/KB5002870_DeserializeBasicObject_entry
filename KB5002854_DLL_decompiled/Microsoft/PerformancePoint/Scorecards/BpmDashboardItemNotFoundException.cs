using System;
using System.Runtime.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class BpmDashboardItemNotFoundException : BpmException
{
	public BpmDashboardItemNotFoundException()
	{
	}

	public BpmDashboardItemNotFoundException(string msg, Exception exception)
		: base(msg, exception)
	{
	}

	public BpmDashboardItemNotFoundException(string msg)
		: base(msg)
	{
	}

	protected BpmDashboardItemNotFoundException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
