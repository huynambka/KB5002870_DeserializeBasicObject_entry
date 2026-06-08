using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200214B RID: 8523
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class SPCaseInsensitveStringHashSet : HashSet<string>
	{
		// Token: 0x06014DC7 RID: 85447 RVA: 0x00809F23 File Offset: 0x00808123
		public SPCaseInsensitveStringHashSet()
			: base(StringComparer.OrdinalIgnoreCase)
		{
		}
	}
}
