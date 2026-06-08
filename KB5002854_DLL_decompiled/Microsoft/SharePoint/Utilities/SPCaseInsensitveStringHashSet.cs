using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPCaseInsensitveStringHashSet : HashSet<string>
{
	public SPCaseInsensitveStringHashSet()
		: base((IEqualityComparer<string>)StringComparer.OrdinalIgnoreCase)
	{
	}
}
