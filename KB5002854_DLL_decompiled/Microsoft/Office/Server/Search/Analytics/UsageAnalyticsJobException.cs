using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Analytics;

[Serializable]
public class UsageAnalyticsJobException : Exception
{
	public UsageAnalyticsJobException()
	{
	}

	public UsageAnalyticsJobException(string message)
		: base(message)
	{
	}

	public UsageAnalyticsJobException(string message, Exception inner)
		: base(message, inner)
	{
	}

	protected UsageAnalyticsJobException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
