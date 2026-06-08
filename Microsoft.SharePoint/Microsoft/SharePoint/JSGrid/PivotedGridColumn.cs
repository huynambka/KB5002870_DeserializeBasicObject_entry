using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JSGrid
{
	// Token: 0x02001C2E RID: 7214
	[DebuggerDisplay("ColumnKey = {ColumnKey}, Name = {Name}")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class PivotedGridColumn : BaseGridColumn
	{
		// Token: 0x17005733 RID: 22323
		// (get) Token: 0x06011DF8 RID: 73208 RVA: 0x006E580A File Offset: 0x006E3A0A
		// (set) Token: 0x06011DF9 RID: 73209 RVA: 0x006E5812 File Offset: 0x006E3A12
		public override IEnumerable<string> FieldKeys { get; set; }
	}
}
