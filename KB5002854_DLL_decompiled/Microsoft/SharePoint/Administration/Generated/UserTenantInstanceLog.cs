using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class UserTenantInstanceLog : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid TenantId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid SubscriptionId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid TenantInstanceId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid ProvisionedTenantInstanceId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string LiveId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string PDL { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool HasODB { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ProvisionedGeoLocation { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid DSGuid { get; private set; }

	public UserTenantInstanceLog(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("TenantId", out var value) && value is Guid)
		{
			TenantId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("SubscriptionId", out value) && value is Guid)
		{
			SubscriptionId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("TenantInstanceId", out value) && value is Guid)
		{
			TenantInstanceId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("ProvisionedTenantInstanceId", out value) && value is Guid)
		{
			ProvisionedTenantInstanceId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("LiveId", out value))
		{
			LiveId = value as string;
		}
		if (entry.CustomProperties.TryGetValue("PDL", out value))
		{
			PDL = value as string;
		}
		if (entry.CustomProperties.TryGetValue("HasODB", out value) && value is bool)
		{
			HasODB = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("ProvisionedGeoLocation", out value))
		{
			ProvisionedGeoLocation = value as string;
		}
		if (entry.CustomProperties.TryGetValue("DSGuid", out value) && value is Guid)
		{
			DSGuid = (Guid)value;
		}
	}
}
