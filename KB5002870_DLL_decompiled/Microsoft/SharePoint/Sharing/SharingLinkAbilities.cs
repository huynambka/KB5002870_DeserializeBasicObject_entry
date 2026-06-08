using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing;

[ClientCallableType(IsBeta = true, ValueObject = true, ServerTypeId = "C6DA9A62-B159-43B8-8C38-144F3E70D14F", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class SharingLinkAbilities
{
	[ClientCallableProperty(Name = "canGetReadLink", SetProperty = false)]
	internal SharingAbilityStatus CanGetReadLink { get; set; }

	[ClientCallableProperty(Name = "canGetEditLink", SetProperty = false)]
	internal SharingAbilityStatus CanGetEditLink { get; set; }

	[ClientCallableProperty(Name = "canManageReadLink", SetProperty = false)]
	internal SharingAbilityStatus CanManageReadLink { get; set; }

	[ClientCallableProperty(Name = "canManageEditLink", SetProperty = false)]
	internal SharingAbilityStatus CanManageEditLink { get; set; }

	[ClientCallableProperty(Name = "canHaveExternalUsers", SetProperty = false)]
	internal SharingAbilityStatus CanHaveExternalUsers { get; set; }

	[ClientCallableProperty(Name = "linkExpiration", SetProperty = false)]
	internal SharingLinkExpirationAbilityStatus LinkExpiration { get; set; }

	[ClientCallableProperty(Name = "passwordProtected", SetProperty = false)]
	internal SharingLinkPasswordAbilityStatus PasswordProtected { get; set; }
}
