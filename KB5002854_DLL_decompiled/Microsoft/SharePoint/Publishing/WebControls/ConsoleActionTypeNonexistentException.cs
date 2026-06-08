using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class ConsoleActionTypeNonexistentException : Exception
{
	private string failedActionType;

	public string FailedType => failedActionType;

	public ConsoleActionTypeNonexistentException(string failedType, Exception innerException)
		: base(innerException.Message, innerException)
	{
		failedActionType = failedType;
	}
}
