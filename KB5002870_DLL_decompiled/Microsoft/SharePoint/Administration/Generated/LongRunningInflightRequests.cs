using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class LongRunningInflightRequests : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string AppPool { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long TimeElapsed { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Host { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Url { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Verb { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid RequestCorrelationId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long Duration { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long CPUDuration { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long IISLatency { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long ManagedMemoryBytes { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long LOH { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int QueryCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long QueryDurationSum { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int ServiceCallCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long ServiceCallDurationSum { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string IISModule { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long TimeInModule { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string RequestId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public DateTime RequestStartTimeUTC { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public DateTime CBLogTimeUTC { get; private set; }

	public LongRunningInflightRequests(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("AppPool", out var value))
		{
			AppPool = value as string;
		}
		if (entry.CustomProperties.TryGetValue("TimeElapsed", out value) && value is long)
		{
			TimeElapsed = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("Host", out value))
		{
			Host = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Url", out value))
		{
			Url = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Verb", out value))
		{
			Verb = value as string;
		}
		if (entry.CustomProperties.TryGetValue("RequestCorrelationId", out value) && value is Guid)
		{
			RequestCorrelationId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("Duration", out value) && value is long)
		{
			Duration = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("CPUDuration", out value) && value is long)
		{
			CPUDuration = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("IISLatency", out value) && value is long)
		{
			IISLatency = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("ManagedMemoryBytes", out value) && value is long)
		{
			ManagedMemoryBytes = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("LOH", out value) && value is long)
		{
			LOH = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("QueryCount", out value) && value is int)
		{
			QueryCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("QueryDurationSum", out value) && value is long)
		{
			QueryDurationSum = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("ServiceCallCount", out value) && value is int)
		{
			ServiceCallCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("ServiceCallDurationSum", out value) && value is long)
		{
			ServiceCallDurationSum = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("IISModule", out value))
		{
			IISModule = value as string;
		}
		if (entry.CustomProperties.TryGetValue("TimeInModule", out value) && value is long)
		{
			TimeInModule = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("RequestId", out value))
		{
			RequestId = value as string;
		}
		if (entry.CustomProperties.TryGetValue("RequestStartTimeUTC", out value) && value is DateTime)
		{
			RequestStartTimeUTC = (DateTime)value;
		}
		if (entry.CustomProperties.TryGetValue("CBLogTimeUTC", out value) && value is DateTime)
		{
			CBLogTimeUTC = (DateTime)value;
		}
	}
}
