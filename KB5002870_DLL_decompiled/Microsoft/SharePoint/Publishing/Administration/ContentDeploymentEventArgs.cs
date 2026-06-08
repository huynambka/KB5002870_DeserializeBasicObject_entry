using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ContentDeploymentEventArgs : EventArgs
{
	private ContentDeploymentJob job;

	public ContentDeploymentJob Job => job;

	public ContentDeploymentEventArgs(ContentDeploymentJob job)
	{
		this.job = job;
	}
}
