using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(RequiredRight = ResourceRight.None, ServerTypeId = "5D7C5BAA-E90D-4B0B-979E-EFC0397CC128", ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, ValueObject = true)]
internal class FileSystemItemInformation
{
	[ClientCallableProperty(Name = "file", RequiredRight = ResourceRight.None)]
	public FileFacet File { get; set; }

	[ClientCallableProperty(Name = "folder", RequiredRight = ResourceRight.None)]
	public FolderFacet Folder { get; set; }

	[ClientCallableProperty(Name = "name", RequiredRight = ResourceRight.None)]
	public string Name { get; set; }

	[ClientCallableProperty(Name = "fileSystemInfo", RequiredRight = ResourceRight.None)]
	public FileSystemInfoFacet FileSystemInfo { get; set; }

	[ClientCallableProperty(Name = "remoteItem", RequiredRight = ResourceRight.None)]
	public RemoteItemFacet RemoteItem { get; set; }

	[ClientCallableInstanceAnnotation("name", "conflictBehavior", "When used on a PUT or POST call that sets metadata and content, specifies what to do if an existing file with the same name already exists. Possible values are 'fail' (default) or 'replace'.", "oneDrive.item")]
	public string NameConflictBehavior { get; set; }

	[ClientCallableProperty(Name = "parentReference", RequiredRight = ResourceRight.None)]
	public ItemReference ParentInfo { get; set; }

	[ClientCallableProperty(Name = "package", RequiredRight = ResourceRight.None)]
	public PackageFacet Package { get; set; }

	[ClientCallableInstanceAnnotation("content", "sourceUrl", "When used on a PUT or POST call to an Item, causes the item's content to be copied from the URL specified in the attribute.", "oneDrive.item")]
	public string SourceUrl { get; set; }

	public FileSystemItemInformation()
	{
	}

	public FileSystemItemInformation(IDictionary<string, object> parameters)
	{
		if (parameters.TryGetValue("file", out var value))
		{
			File = value as FileFacet;
		}
		if (parameters.TryGetValue("folder", out value))
		{
			Folder = value as FolderFacet;
		}
		if (parameters.TryGetValue("name", out value))
		{
			Name = value as string;
		}
		if (parameters.TryGetValue("fileSystemInfo", out value))
		{
			FileSystemInfo = value as FileSystemInfoFacet;
		}
		if (parameters.TryGetValue("remoteItem", out value))
		{
			RemoteItem = value as RemoteItemFacet;
		}
		if (parameters.TryGetValue("name.conflictBehavior", out value) || parameters.TryGetValue("microsoft.graph.conflictBehavior", out value))
		{
			NameConflictBehavior = value as string;
		}
		if (parameters.TryGetValue("package", out value))
		{
			Package = value as PackageFacet;
		}
		if (parameters.TryGetValue("parentReference", out value))
		{
			ParentInfo = value as ItemReference;
		}
		if (parameters.TryGetValue("sourceUrl", out value))
		{
			SourceUrl = value as string;
		}
	}
}
