using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class SPUnifiedAuditEntry : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string OrgId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Workload { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Operation { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string UserKey { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SerializedData { get; private set; }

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
	public string EventData { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string EventProperties { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long SequenceNumber { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ProcessAuditingIdentity { get; private set; }

	public SPUnifiedAuditEntry(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("OrgId", out var value))
		{
			OrgId = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Workload", out value))
		{
			Workload = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Operation", out value))
		{
			Operation = value as string;
		}
		if (entry.CustomProperties.TryGetValue("UserKey", out value))
		{
			UserKey = value as string;
		}
		if (entry.CustomProperties.TryGetValue("SerializedData", out value))
		{
			SerializedData = value as string;
		}
		if (entry.CustomProperties.TryGetValue("EventId", out value) && value is Guid)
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
		if (entry.CustomProperties.TryGetValue("EventData", out value))
		{
			EventData = value as string;
		}
		if (entry.CustomProperties.TryGetValue("EventProperties", out value))
		{
			EventProperties = value as string;
		}
		if (entry.CustomProperties.TryGetValue("SequenceNumber", out value) && value is long)
		{
			SequenceNumber = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("ProcessAuditingIdentity", out value))
		{
			ProcessAuditingIdentity = value as string;
		}
	}
}
