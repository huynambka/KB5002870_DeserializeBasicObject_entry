using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing;

[ClientCallableType(IsBeta = true, ValueObject = true, ServerTypeId = "1F935920-81AE-4BCC-9B37-6AAEA648F3FD", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class SharingLinkExpirationAbilityStatus : SharingAbilityStatus
{
	[ClientCallableProperty(Name = "defaultExpirationInDays", SetProperty = false)]
	internal int DefaultExpirationInDays { get; set; }
}
