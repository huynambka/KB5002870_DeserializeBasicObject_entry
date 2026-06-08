using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JSGrid
{
	// Token: 0x02001C28 RID: 7208
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class PagingFilter
	{
		// Token: 0x17005713 RID: 22291
		// (get) Token: 0x06011DAD RID: 73133 RVA: 0x006E5297 File Offset: 0x006E3497
		// (set) Token: 0x06011DAE RID: 73134 RVA: 0x006E529F File Offset: 0x006E349F
		internal IEnumerable<Range> Ranges { get; private set; }

		// Token: 0x17005714 RID: 22292
		// (get) Token: 0x06011DAF RID: 73135 RVA: 0x006E52A8 File Offset: 0x006E34A8
		// (set) Token: 0x06011DB0 RID: 73136 RVA: 0x006E52B0 File Offset: 0x006E34B0
		internal int FirstVisibleCount { get; private set; }

		// Token: 0x06011DB1 RID: 73137 RVA: 0x006E52B9 File Offset: 0x006E34B9
		public PagingFilter(int firstVisibleCount)
		{
			this.FirstVisibleCount = firstVisibleCount;
		}

		// Token: 0x06011DB2 RID: 73138 RVA: 0x006E52C8 File Offset: 0x006E34C8
		public PagingFilter(IEnumerable<Range> ranges)
		{
			this.Ranges = ((ranges != null) ? ranges : new Range[0]);
		}
	}
}
