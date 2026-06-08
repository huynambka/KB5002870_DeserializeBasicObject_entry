using System;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "baseItemVersion", RequiredRight = ResourceRight.None, ServerTypeId = "44EA4DE6-8F07-4A6A-AC74-CA59677E584D", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal abstract class BaseVersion
{
	[ClientCallableProperty(Name = "id", RequiredRight = ResourceRight.None, SetProperty = false)]
	public virtual string Id { get; set; }

	[ClientCallableProperty(Name = "lastModifiedDateTime", RequiredRight = ResourceRight.None)]
	[DataMember]
	public virtual DateTime LastModifiedDateTime { get; set; }

	[ClientCallableProperty(Name = "lastModifiedBy", RequiredRight = ResourceRight.None, RequiredForHttpPutRequest = false, SetProperty = false)]
	[DataMember]
	public virtual IdentitySet LastModifiedBy { get; set; }

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, Name = "publication", RequiredRight = ResourceRight.None, SetProperty = false)]
	public virtual PublicationFacet PublicationFacet { get; set; }

	[ClientCallableMethod(RemoveThisObjectFromParentCollection = true, ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredRight = ResourceRight.None)]
	public virtual void DeleteVersion()
	{
		throw new NotImplementedException();
	}

	[ClientCallableMethod(Name = "restoreVersion", RequiredRight = ResourceRight.None)]
	public virtual void RestoreVersion()
	{
		throw new NotImplementedException();
	}
}
