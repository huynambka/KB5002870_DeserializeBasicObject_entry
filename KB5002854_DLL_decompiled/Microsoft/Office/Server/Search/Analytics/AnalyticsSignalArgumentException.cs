using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Analytics;

[Serializable]
internal class AnalyticsSignalArgumentException : ApplicationException
{
	internal const string ExceptionIdentifier = "{B9B1C366-ADE3-44CE-BBE8-D5DECDE0C337}";

	public AnalyticsSignalArgumentException()
	{
	}

	public AnalyticsSignalArgumentException(string message)
		: base("{B9B1C366-ADE3-44CE-BBE8-D5DECDE0C337}" + message)
	{
	}

	public AnalyticsSignalArgumentException(string message, Exception inner)
		: base("{B9B1C366-ADE3-44CE-BBE8-D5DECDE0C337}" + message, inner)
	{
	}

	protected AnalyticsSignalArgumentException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
