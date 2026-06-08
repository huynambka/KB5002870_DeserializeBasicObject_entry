using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class FlightingEvent : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid EventId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public DateTime EventTimestampUtc { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string EventType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string EventVersion { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int EventSerializer { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string FeatureId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string FlightId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string EventData { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string EventProperties { get; private set; }

	public FlightingEvent(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("EventId", out var value) && value is Guid)
		{
			EventId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("EventTimestampUtc", out value) && value is DateTime)
		{
			EventTimestampUtc = (DateTime)value;
		}
		if (entry.CustomProperties.TryGetValue("EventType", out value))
		{
			EventType = value as string;
		}
		if (entry.CustomProperties.TryGetValue("EventVersion", out value))
		{
			EventVersion = value as string;
		}
		if (entry.CustomProperties.TryGetValue("EventSerializer", out value) && value is int)
		{
			EventSerializer = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("FeatureId", out value))
		{
			FeatureId = value as string;
		}
		if (entry.CustomProperties.TryGetValue("FlightId", out value))
		{
			FlightId = value as string;
		}
		if (entry.CustomProperties.TryGetValue("EventData", out value))
		{
			EventData = value as string;
		}
		if (entry.CustomProperties.TryGetValue("EventProperties", out value))
		{
			EventProperties = value as string;
		}
	}
}
