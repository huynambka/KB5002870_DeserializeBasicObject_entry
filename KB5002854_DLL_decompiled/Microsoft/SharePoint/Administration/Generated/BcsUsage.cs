using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class BcsUsage : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string BcsRequestName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string BcsSystem { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string BcsMethod { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string BcsLobsystemId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string BcsEntityId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int BcsEntityCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string BcsReservedFieldOne { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string BcsReservedFieldTwo { get; private set; }

	public BcsUsage(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("BcsRequestName", out var value))
		{
			BcsRequestName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("BcsSystem", out value))
		{
			BcsSystem = value as string;
		}
		if (entry.CustomProperties.TryGetValue("BcsMethod", out value))
		{
			BcsMethod = value as string;
		}
		if (entry.CustomProperties.TryGetValue("BcsLobsystemId", out value))
		{
			BcsLobsystemId = value as string;
		}
		if (entry.CustomProperties.TryGetValue("BcsEntityId", out value))
		{
			BcsEntityId = value as string;
		}
		if (entry.CustomProperties.TryGetValue("BcsEntityCount", out value) && value is int)
		{
			BcsEntityCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("BcsReservedFieldOne", out value))
		{
			BcsReservedFieldOne = value as string;
		}
		if (entry.CustomProperties.TryGetValue("BcsReservedFieldTwo", out value))
		{
			BcsReservedFieldTwo = value as string;
		}
	}
}
