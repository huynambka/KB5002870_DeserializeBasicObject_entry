using System;
using System.Security.Permissions;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class SearchApplicationNotSelectedException : Exception
{
	public SearchApplicationNotSelectedException()
		: base(StringResourceManager.GetString(LocStringId.SearchAppNotSelectedException))
	{
	}
}
