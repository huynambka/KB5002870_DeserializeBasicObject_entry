using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.AppDeployment;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class DatabaseProviderTypePersistedObject : SPPersistedObject
{
	[Persisted]
	private string providerAssemblyQualifiedTypeName;

	[Persisted]
	private string publicAzureProviderAssemblyQualifiedTypeName;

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

	public string WindowsAzureProviderAssemblyQualifiedTypeName
	{
		get
		{
			return publicAzureProviderAssemblyQualifiedTypeName;
		}
		set
		{
			publicAzureProviderAssemblyQualifiedTypeName = value;
		}
	}

	public DatabaseProviderTypePersistedObject()
	{
	}

	public DatabaseProviderTypePersistedObject(string name, SPPersistedObject parent, Guid id)
		: base(name, parent, id)
	{
	}
}
