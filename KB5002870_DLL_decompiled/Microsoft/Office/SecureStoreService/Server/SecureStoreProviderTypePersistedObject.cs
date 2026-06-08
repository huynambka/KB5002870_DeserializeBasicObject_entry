using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.SecureStoreService.Server;

[Guid("39B2A8E2-269E-43ba-89DF-F54428E6E6DE")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SecureStoreProviderTypePersistedObject : SPPersistedObject
{
	[Persisted]
	private string providerAssemblyQualifiedTypeName;

	public string ProviderAssemblyQualifiedTypeName
	{
		get
		{
			return providerAssemblyQualifiedTypeName;
		}
		set
		{
			providerAssemblyQualifiedTypeName = value;
		}
	}

	public SecureStoreProviderTypePersistedObject()
	{
	}

	public SecureStoreProviderTypePersistedObject(string name, SPPersistedObject parent, Guid guid)
		: base(name, parent, guid)
	{
	}
}
