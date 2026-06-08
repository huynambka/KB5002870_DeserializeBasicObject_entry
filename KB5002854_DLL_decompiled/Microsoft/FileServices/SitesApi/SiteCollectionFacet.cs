using Microsoft.FileServices.StsomWrappers;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices.SitesApi;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "siteCollection", RequiredRight = ResourceRight.None, ServerTypeId = "576840EC-53DA-41C1-9404-3FA363FBE302", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal class SiteCollectionFacet
{
	[ClientCallableProperty(Name = "hostName", RequiredRight = ResourceRight.None, SetProperty = false)]
	public string HostName { get; set; }

	[ClientCallableProperty(Name = "dataLocationCode", RequiredRight = ResourceRight.None, SetProperty = false)]
	public string DataLocationCode { get; set; }

	[ClientCallableProperty(Name = "root", RequiredRight = ResourceRight.None, SetProperty = false)]
	public RootFacet Root { get; set; }

	public SiteCollectionFacet()
	{
	}

	public SiteCollectionFacet(ISPSiteWrapper siteWrapper)
	{
		HostName = siteWrapper.HostName;
	}
}
