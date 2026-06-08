using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Deployment;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPDeploymentGetDataFileEventArgs : EventArgs
{
	public readonly string fileName;

	public readonly string fileContentMD5;

	public SPDeploymentGetDataFileEventArgs(string fileName, string fileContentMD5)
	{
		this.fileName = fileName;
		this.fileContentMD5 = fileContentMD5;
	}
}
