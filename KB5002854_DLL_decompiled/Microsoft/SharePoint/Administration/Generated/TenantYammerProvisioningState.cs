using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class TenantYammerProvisioningState : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid TenantSiteSubscriptionID { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool IsYammerDefaultEligibleOnNewTenant { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool IsYammerDomainActivated { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool LogEligibilityOnly { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool IsSiteSubscriptionYammerEnabled { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool IsCNHosted { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string LicenseType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ZoneType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public DateTime CreatedTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public DateTime CreatedTimeThresholdDate { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public DateTime YammerDomainActivatedEffective { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public DateTime NewTenantEligibilityEvaluated { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public DateTime YammerSwitchLastChangeEffective { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string TenantVersion { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string PreferredLanguage { get; private set; }

	public TenantYammerProvisioningState(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("TenantSiteSubscriptionID", out var value) && value is Guid)
		{
			TenantSiteSubscriptionID = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("IsYammerDefaultEligibleOnNewTenant", out value) && value is bool)
		{
			IsYammerDefaultEligibleOnNewTenant = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("IsYammerDomainActivated", out value) && value is bool)
		{
			IsYammerDomainActivated = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("LogEligibilityOnly", out value) && value is bool)
		{
			LogEligibilityOnly = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("IsSiteSubscriptionYammerEnabled", out value) && value is bool)
		{
			IsSiteSubscriptionYammerEnabled = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("IsCNHosted", out value) && value is bool)
		{
			IsCNHosted = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("LicenseType", out value))
		{
			LicenseType = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ZoneType", out value))
		{
			ZoneType = value as string;
		}
		if (entry.CustomProperties.TryGetValue("CreatedTime", out value) && value is DateTime)
		{
			CreatedTime = (DateTime)value;
		}
		if (entry.CustomProperties.TryGetValue("CreatedTimeThresholdDate", out value) && value is DateTime)
		{
			CreatedTimeThresholdDate = (DateTime)value;
		}
		if (entry.CustomProperties.TryGetValue("YammerDomainActivatedEffective", out value) && value is DateTime)
		{
			YammerDomainActivatedEffective = (DateTime)value;
		}
		if (entry.CustomProperties.TryGetValue("NewTenantEligibilityEvaluated", out value) && value is DateTime)
		{
			NewTenantEligibilityEvaluated = (DateTime)value;
		}
		if (entry.CustomProperties.TryGetValue("YammerSwitchLastChangeEffective", out value) && value is DateTime)
		{
			YammerSwitchLastChangeEffective = (DateTime)value;
		}
		if (entry.CustomProperties.TryGetValue("TenantVersion", out value))
		{
			TenantVersion = value as string;
		}
		if (entry.CustomProperties.TryGetValue("PreferredLanguage", out value))
		{
			PreferredLanguage = value as string;
		}
	}
}
