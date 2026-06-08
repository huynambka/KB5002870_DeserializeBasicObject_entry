using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Analytics;

[Serializable]
internal class AnalyticsJobDefinitionException : Exception
{
	public AnalyticsJobDefinitionException()
	{
	}

	public AnalyticsJobDefinitionException(string msg)
		: base(msg)
	{
	}

	public AnalyticsJobDefinitionException(string msg, Exception inner)
		: base(msg, inner)
	{
	}

	protected AnalyticsJobDefinitionException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
