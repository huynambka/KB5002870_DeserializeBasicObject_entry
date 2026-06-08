using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020013E5 RID: 5093
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPFieldTemplateUsage
	{
		// Token: 0x17003D72 RID: 15730
		// (get) Token: 0x0600CB79 RID: 52089 RVA: 0x00517F77 File Offset: 0x00516177
		// (set) Token: 0x0600CB7A RID: 52090 RVA: 0x00517F7F File Offset: 0x0051617F
		public Guid WebID { get; internal set; }

		// Token: 0x17003D73 RID: 15731
		// (get) Token: 0x0600CB7B RID: 52091 RVA: 0x00517F88 File Offset: 0x00516188
		// (set) Token: 0x0600CB7C RID: 52092 RVA: 0x00517F90 File Offset: 0x00516190
		public Guid ListID { get; internal set; }
	}
}
