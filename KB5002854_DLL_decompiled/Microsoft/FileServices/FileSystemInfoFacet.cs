using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "fileSystemInfo", RequiredRight = ResourceRight.None, ServerTypeId = "DBACCD14-A609-4BFE-AAB8-AEFA6DE0983B", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class FileSystemInfoFacet
{
	[ClientCallableProperty(Name = "createdDateTime", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public DateTime? CreatedDateTime { get; set; }

	[ClientCallableProperty(Name = "lastModifiedDateTime", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public DateTime? LastModifiedDateTime { get; set; }

	internal FileSystemInfoFacet()
	{
	}

	internal FileSystemInfoFacet(DateTime? createdDateTime, DateTime? lastModifiedDateTime)
	{
		CreatedDateTime = createdDateTime;
		LastModifiedDateTime = lastModifiedDateTime;
	}
}
