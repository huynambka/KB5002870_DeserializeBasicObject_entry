using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class ConsoleNodeTypeNonexistentException : Exception
{
	private string failedNodeType;

	public string FailedType => failedNodeType;

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public ConsoleNodeTypeNonexistentException(string failedType, Exception innerException)
		: base(innerException.Message, innerException)
	{
		failedNodeType = failedType;
	}
}
