using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class DLPPolicyLog : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid IncidentId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string CategoryIdentifiers { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string CustomData { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string InternalData { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Operation { get; private set; }

	public DLPPolicyLog(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("IncidentId", out var value) && value is Guid)
		{
			IncidentId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("CategoryIdentifiers", out value))
		{
			CategoryIdentifiers = value as string;
		}
		if (entry.CustomProperties.TryGetValue("CustomData", out value))
		{
			CustomData = value as string;
		}
		if (entry.CustomProperties.TryGetValue("InternalData", out value))
		{
			InternalData = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Operation", out value))
		{
			Operation = value as string;
		}
	}
}
