using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing;

[ClientCallableType(IsBeta = true, ValueObject = true, ServerTypeId = "75FDF241-5BBC-4C55-975A-D4BCD063D8BE", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class DirectSharingAbilities
{
	[ClientCallableProperty(Name = "canAddInternalPrincipal", SetProperty = false)]
	internal SharingAbilityStatus CanAddInternalPrincipal { get; set; }

	[ClientCallableProperty(Name = "canAddExternalPrincipal", SetProperty = false)]
	internal SharingAbilityStatus CanAddExternalPrincipal { get; set; }

	[ClientCallableProperty(Name = "canRequestGrantAccess", SetProperty = false)]
	internal SharingAbilityStatus CanRequestGrantAccess { get; set; }
}
