using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "fileHandler", RequiredRight = ResourceRight.None, ServerTypeId = "42251B27-84F6-46B9-AC03-E25E49D30574", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class FileHandlerFacet
{
	[ClientCallable(Name = "actionMenuDisplayName", RequiredRight = ResourceRight.None)]
	public string ActionMenuDisplayName { get; internal set; }

	[ClientCallable(Name = "appIcon", RequiredRight = ResourceRight.None)]
	public DisplayIconFacet AppIcon { get; internal set; }

	[ClientCallable(Name = "fileTypeIcon", RequiredRight = ResourceRight.None)]
	public DisplayIconFacet FileTypeIcon { get; internal set; }

	[ClientCallable(Name = "fileTypeIconUrl", RequiredRight = ResourceRight.None)]
	public string FileTypeIconUrl { get; internal set; }

	[ClientCallable(Name = "fileTypeDisplayName", RequiredRight = ResourceRight.None)]
	public string FileTypeDisplayName { get; internal set; }

	[ClientCallable(Name = "version", RequiredRight = ResourceRight.None)]
	public int Version { get; internal set; }
}
