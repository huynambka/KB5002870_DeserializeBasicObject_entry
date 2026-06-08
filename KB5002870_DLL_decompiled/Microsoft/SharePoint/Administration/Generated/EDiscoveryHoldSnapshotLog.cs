using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class EDiscoveryHoldSnapshotLog : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid EDiscoverySiteId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid CaseId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int ContainerType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid HoldId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int SourceType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int SourceId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid SiteId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid WebId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ExchangeDN { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int HoldStatus { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Email { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid ExchangeGuid { get; private set; }

	public EDiscoveryHoldSnapshotLog(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("EDiscoverySiteId", out var value) && value is Guid)
		{
			EDiscoverySiteId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("CaseId", out value) && value is Guid)
		{
			CaseId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("ContainerType", out value) && value is int)
		{
			ContainerType = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("HoldId", out value) && value is Guid)
		{
			HoldId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("SourceType", out value) && value is int)
		{
			SourceType = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("SourceId", out value) && value is int)
		{
			SourceId = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("SiteId", out value) && value is Guid)
		{
			SiteId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("WebId", out value) && value is Guid)
		{
			WebId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("ExchangeDN", out value))
		{
			ExchangeDN = value as string;
		}
		if (entry.CustomProperties.TryGetValue("HoldStatus", out value) && value is int)
		{
			HoldStatus = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("Email", out value))
		{
			Email = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ExchangeGuid", out value) && value is Guid)
		{
			ExchangeGuid = (Guid)value;
		}
	}
}
