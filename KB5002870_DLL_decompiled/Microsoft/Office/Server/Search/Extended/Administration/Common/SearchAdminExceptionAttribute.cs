using System;
using System.Security.Permissions;

namespace Microsoft.Office.Server.Search.Extended.Administration.Common;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
internal sealed class SearchAdminExceptionAttribute : Attribute
{
	internal string SearchAdminExceptionString { get; set; }

	internal SearchAdminExceptionAttribute(string value)
	{
		SearchAdminExceptionString = value;
	}
}
