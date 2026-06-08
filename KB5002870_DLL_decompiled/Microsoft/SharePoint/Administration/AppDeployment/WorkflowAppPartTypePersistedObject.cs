using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.AppDeployment;

[Guid("0382064A-1583-45FA-A1EC-E81DEBDA40A2")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class WorkflowAppPartTypePersistedObject : SPPersistedObject
{
	[Persisted]
	private string appPartAssemblyQualifiedTypeName;

	public string AppPartAssemblyQualifiedTypeName
	{
		get
		{
			return appPartAssemblyQualifiedTypeName;
		}
		set
		{
			appPartAssemblyQualifiedTypeName = value;
		}
	}

	public WorkflowAppPartTypePersistedObject()
	{
	}

	public WorkflowAppPartTypePersistedObject(string name, SPPersistedObject parent, Guid id)
		: base(name, parent, id)
	{
	}
}
