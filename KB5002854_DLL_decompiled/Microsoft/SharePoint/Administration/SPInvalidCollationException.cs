using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Serializable]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPInvalidCollationException : ArgumentException
{
	internal SPInvalidCollationException(string expectedCollation)
		: base(SPResource.GetString("InvalidDatabaseCollation", expectedCollation))
	{
	}
}
