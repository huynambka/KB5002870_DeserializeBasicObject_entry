using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing;

[ClientCallableType(IsBeta = true, ValueObject = true, ServerTypeId = "BAE25567-A77A-4B28-B922-A0B70D1D2211", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class SharingAbilities
{
	[ClientCallableProperty(Name = "directSharingAbilities", SetProperty = false)]
	internal DirectSharingAbilities DirectSharingAbilities { get; set; }

	[ClientCallableProperty(Name = "anonymousLinkAbilities", SetProperty = false)]
	internal SharingLinkAbilities AnonymousLinkAbilities { get; set; }

	[ClientCallableProperty(Name = "organizationLinkAbilities", SetProperty = false)]
	internal SharingLinkAbilities OrganizationLinkAbilities { get; set; }

	[ClientCallableProperty(Name = "peopleSharingLinkAbilities", SetProperty = false)]
	internal SharingLinkAbilities PeopleSharingLinkAbilities { get; set; }
}
