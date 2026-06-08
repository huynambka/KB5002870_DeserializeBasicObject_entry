using Microsoft.FileServices.FileHandlerApi;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "availableOn", RequiredRight = ResourceRight.None, ServerTypeId = "D49B8B17-55F1-41EE-B0C5-FD0ECF4442E5", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class ActionAvailableFacet
{
	[ClientCallable(Name = "file", RequiredRight = ResourceRight.None)]
	public ActionAvailableFileFacet ActionAvailableFileFacet { get; internal set; }

	[ClientCallable(Name = "folder", RequiredRight = ResourceRight.None)]
	public ActionAvailableFolderFacet ActionAvailableFolderFacet { get; internal set; }

	[ClientCallable(Name = "allowMultiSelect", RequiredRight = ResourceRight.None)]
	public bool AllowMultiSelect { get; internal set; }

	[ClientCallable(Name = "web", RequiredRight = ResourceRight.None)]
	public ActionAvailableWebFacet ActionAvailableWebFacet { get; internal set; }

	internal ActionAvailableFacet()
	{
	}

	internal ActionAvailableFacet(AvailableOnFacet availableOn)
	{
		if (availableOn.File != null)
		{
			ActionAvailableFileFacet = new ActionAvailableFileFacet(availableOn.File);
		}
		if (availableOn.AllowFolders)
		{
			ActionAvailableFolderFacet = new ActionAvailableFolderFacet();
		}
		AllowMultiSelect = availableOn.AllowMultiSelect;
		if (availableOn.Web != null)
		{
			ActionAvailableWebFacet = new ActionAvailableWebFacet();
		}
	}
}
