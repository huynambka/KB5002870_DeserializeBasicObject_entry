using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing;

[ClientCallableType(IsBeta = true, ValueObject = true, ServerTypeId = "DC0D8514-F3B7-48CD-8E21-3FF6A489B052", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class DomainRestrictionSettings
{
	[ClientCallableProperty(Name = "domainRestrictionMode")]
	public SharingDomainRestrictionMode DomainRestrictionMode { get; set; }

	[ClientCallableProperty(Name = "restrictedDomains")]
	public string RestrictedDomains { get; set; }

	[ClientCallableProperty(Name = "domainRestrictionModeAtSite")]
	public SharingDomainRestrictionMode DomainRestrictionModeAtSite { get; set; }

	[ClientCallableProperty(Name = "restrictedDomainsAtSite")]
	public string RestrictedDomainsAtSite { get; set; }
}
