using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class TenantModernSearchSwitch : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid TenantId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool Enabled { get; private set; }

	public TenantModernSearchSwitch(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("TenantId", out var value) && value is Guid)
		{
			TenantId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("Enabled", out value) && value is bool)
		{
			Enabled = (bool)value;
		}
	}
}
