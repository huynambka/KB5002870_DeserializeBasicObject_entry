using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing;

[ClientCallableType(IsBeta = true, ValueObject = true, ServerTypeId = "A07D70B0-03A8-4AAE-89F0-C07C460C1F67", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal class SharingAbilityStatus
{
	[ClientCallableProperty(Name = "enabled", SetProperty = false)]
	internal bool Enabled { get; set; }

	[ClientCallableProperty(Name = "disabledReason", SetProperty = false)]
	internal SharingCapabilityDisabledReason DisabledReason { get; set; }
}
