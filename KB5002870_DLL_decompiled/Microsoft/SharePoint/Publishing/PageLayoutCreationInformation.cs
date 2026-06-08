using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Publishing;

[ClientCallableType(ServerTypeId = "D36987C1-DDF0-4e73-8B1A-E7E444EF3D3F", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
public class PageLayoutCreationInformation
{
	internal bool isCategoryLayout;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public SPWeb Web { get; set; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string MasterPageUrl { get; set; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string NewPageLayoutEditablePath { get; set; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string NewPageLayoutNameWithoutExtension { get; set; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string AssociatedContentTypeId { get; set; }

	public CatalogConnectionSettings AssociatedCatalog { get; set; }

	public bool IsCategoryLayout
	{
		get
		{
			return isCategoryLayout;
		}
		set
		{
			isCategoryLayout = value;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public PageLayoutCreationInformation()
	{
	}
}
