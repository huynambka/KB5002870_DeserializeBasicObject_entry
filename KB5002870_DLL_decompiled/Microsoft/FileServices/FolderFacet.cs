using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "folder", RequiredRight = ResourceRight.None, ServerTypeId = "B565C4A4-9798-4F65-A6B3-0EBBAA8A4C8F", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class FolderFacet
{
	[ClientCallableProperty(Name = "childCount", RequiredRight = ResourceRight.None, SetProperty = false)]
	public int ChildrenCount { get; internal set; }

	internal FolderFacet()
	{
	}

	internal FolderFacet(int childrenCount)
	{
		ChildrenCount = childrenCount;
	}
}
