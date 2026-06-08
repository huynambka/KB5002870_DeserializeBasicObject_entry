using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JSGrid
{
	// Token: 0x02001C2A RID: 7210
	[DebuggerDisplay("Start = {Start}, Length = {Length}")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class Range
	{
		// Token: 0x17005717 RID: 22295
		// (get) Token: 0x06011DB9 RID: 73145 RVA: 0x006E541A File Offset: 0x006E361A
		// (set) Token: 0x06011DBA RID: 73146 RVA: 0x006E5422 File Offset: 0x006E3622
		public int Start { get; private set; }

		// Token: 0x17005718 RID: 22296
		// (get) Token: 0x06011DBB RID: 73147 RVA: 0x006E542B File Offset: 0x006E362B
		// (set) Token: 0x06011DBC RID: 73148 RVA: 0x006E5433 File Offset: 0x006E3633
		public int Length { get; private set; }

		// Token: 0x06011DBD RID: 73149 RVA: 0x006E543C File Offset: 0x006E363C
		public Range(int start, int length)
		{
			this.Start = start;
			this.Length = length;
		}

		// Token: 0x17005719 RID: 22297
		// (get) Token: 0x06011DBE RID: 73150 RVA: 0x006E5452 File Offset: 0x006E3652
		public IEnumerable<int> Values
		{
			get
			{
				return Enumerable.Range(this.Start, this.Length);
			}
		}
	}
}
