using System;
using System.Security.Permissions;

namespace Microsoft.Office.Server.Search.RefinementUtilities;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[Serializable]
public class InvalidSchemaException : Exception
{
	public InvalidSchemaException(string message)
		: base(message)
	{
	}
}
