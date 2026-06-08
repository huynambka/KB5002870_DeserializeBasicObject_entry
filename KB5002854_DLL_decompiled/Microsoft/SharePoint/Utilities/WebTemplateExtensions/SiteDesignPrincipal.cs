using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities.WebTemplateExtensions;

[ClientCallableType(Name = "SiteDesignPrincipal", ServerTypeId = "b2b6f227-ec09-48c6-8e98-2a668af1c9c7", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
internal class SiteDesignPrincipal
{
	[ClientCallable]
	public string DisplayName { get; set; }

	[ClientCallable]
	public string PrincipalName { get; set; }

	[ClientCallable]
	public SiteDesignPrincipalRights Rights { get; set; }

	internal SiteDesignPrincipal(string principalName, string displayName, SiteDesignPrincipalRights rights)
	{
		PrincipalName = principalName;
		DisplayName = displayName;
		Rights = rights;
	}
}
