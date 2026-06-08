using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class NotConsoleActionException : Exception
{
	private string type;

	public string ObjectType => type;

	public NotConsoleActionException(string invalidType)
	{
		type = invalidType;
	}
}
