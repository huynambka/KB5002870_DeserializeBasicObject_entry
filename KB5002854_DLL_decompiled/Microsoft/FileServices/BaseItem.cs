using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "baseItem", RequiredRight = ResourceRight.None, ServerTypeId = "B5440645-7115-4E35-9AF7-E2F257D1AD77", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal abstract class BaseItem
{
	[ClientCallableProperty(Name = "createdBy", RequiredRight = ResourceRight.None, SetProperty = false)]
	public virtual IdentitySet CreatedBy { get; set; }

	[ClientCallableProperty(Name = "createdDateTime", RequiredRight = ResourceRight.None, SetProperty = false)]
	public virtual DateTime? CreatedDateTime { get; set; }

	[ClientCallableProperty(Name = "description", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public virtual string Description { get; set; }

	[ClientCallableProperty(Name = "eTag", RequiredRight = ResourceRight.None, SetProperty = false)]
	public virtual string ETag { get; set; }

	[ClientCallableProperty(Name = "id", RequiredRight = ResourceRight.None, SetProperty = false)]
	public virtual string Id { get; set; }

	[ClientCallableProperty(Name = "lastModifiedBy", RequiredRight = ResourceRight.None, SetProperty = false)]
	public virtual IdentitySet LastModifiedBy { get; set; }

	[ClientCallableProperty(Name = "lastModifiedDateTime", RequiredRight = ResourceRight.None, SetProperty = false)]
	public virtual DateTime? LastModifiedDateTime { get; set; }

	[ClientCallableProperty(Name = "name", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public virtual string Name { get; set; }

	[ClientCallableProperty(Name = "parentReference", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public virtual ItemReference ParentReference { get; set; }

	[ClientCallableProperty(Name = "webUrl", RequiredRight = ResourceRight.None, SetProperty = false)]
	public virtual string WebUrl { get; set; }
}
