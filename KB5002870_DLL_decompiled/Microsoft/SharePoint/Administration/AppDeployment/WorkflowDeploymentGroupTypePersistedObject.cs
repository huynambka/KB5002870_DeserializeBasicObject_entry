using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.AppDeployment;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class WorkflowDeploymentGroupTypePersistedObject : SPPersistedObject
{
	[Persisted]
	private string deploymentGroupAssemblyQualifiedTypeName;

	public string DeploymentGroupAssemblyQualifiedTypeName
	{
		get
		{
			return deploymentGroupAssemblyQualifiedTypeName;
		}
		set
		{
			deploymentGroupAssemblyQualifiedTypeName = value;
		}
	}

	public WorkflowDeploymentGroupTypePersistedObject()
	{
	}

	public WorkflowDeploymentGroupTypePersistedObject(string name, SPPersistedObject parent, Guid id)
		: base(name, parent, id)
	{
	}
}
