using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JSGrid
{
	// Token: 0x02001C37 RID: 7223
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SliceUpdate
	{
		// Token: 0x17005746 RID: 22342
		// (get) Token: 0x06011E35 RID: 73269 RVA: 0x006E5C06 File Offset: 0x006E3E06
		// (set) Token: 0x06011E36 RID: 73270 RVA: 0x006E5C0E File Offset: 0x006E3E0E
		public IEnumerable<GridField> GridFields { get; set; }

		// Token: 0x17005747 RID: 22343
		// (get) Token: 0x06011E37 RID: 73271 RVA: 0x006E5C17 File Offset: 0x006E3E17
		// (set) Token: 0x06011E38 RID: 73272 RVA: 0x006E5C1F File Offset: 0x006E3E1F
		public IEnumerable<PivotedGridColumn> PivotedColumns { get; set; }

		// Token: 0x17005748 RID: 22344
		// (get) Token: 0x06011E39 RID: 73273 RVA: 0x006E5C28 File Offset: 0x006E3E28
		// (set) Token: 0x06011E3A RID: 73274 RVA: 0x006E5C30 File Offset: 0x006E3E30
		public IEnumerable<GridColumn> GridColumns { get; set; }

		// Token: 0x17005749 RID: 22345
		// (get) Token: 0x06011E3B RID: 73275 RVA: 0x006E5C39 File Offset: 0x006E3E39
		// (set) Token: 0x06011E3C RID: 73276 RVA: 0x006E5C41 File Offset: 0x006E3E41
		public Func<string, string> GetAfterColumnKey { get; set; }

		// Token: 0x1700574A RID: 22346
		// (get) Token: 0x06011E3D RID: 73277 RVA: 0x006E5C4A File Offset: 0x006E3E4A
		// (set) Token: 0x06011E3E RID: 73278 RVA: 0x006E5C52 File Offset: 0x006E3E52
		public IDictionary<object, IDictionary<string, object>> NewValues { get; set; }
	}
}
