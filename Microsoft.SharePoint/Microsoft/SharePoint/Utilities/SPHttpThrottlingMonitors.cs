using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002050 RID: 8272
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPHttpThrottlingMonitors : ReadOnlyCollection<SPPerformanceMonitorCreationData>
	{
		// Token: 0x0601459A RID: 83354 RVA: 0x007DFA3F File Offset: 0x007DDC3F
		public SPHttpThrottlingMonitors(IList<SPPerformanceMonitorCreationData> list)
			: base(list)
		{
		}
	}
}
