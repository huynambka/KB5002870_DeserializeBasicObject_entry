using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class RUMExtended : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ActionName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int ActionId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid ActionGuid { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long ActionDate { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int ActionType { get; private set; }

	public RUMExtended(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("ActionName", out var value))
		{
			ActionName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ActionId", out value) && value is int)
		{
			ActionId = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("ActionGuid", out value) && value is Guid)
		{
			ActionGuid = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("ActionDate", out value) && value is long)
		{
			ActionDate = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("ActionType", out value) && value is int)
		{
			ActionType = (int)value;
		}
	}
}
