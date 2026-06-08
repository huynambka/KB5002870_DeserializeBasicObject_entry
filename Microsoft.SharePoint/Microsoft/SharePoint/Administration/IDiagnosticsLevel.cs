using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000638 RID: 1592
	[Obsolete("Use SPDiagnosticsCategory")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface IDiagnosticsLevel
	{
		// Token: 0x17001162 RID: 4450
		// (get) Token: 0x06003F12 RID: 16146
		string Name { get; }

		// Token: 0x17001163 RID: 4451
		// (get) Token: 0x06003F13 RID: 16147
		string Id { get; }

		// Token: 0x17001164 RID: 4452
		// (get) Token: 0x06003F14 RID: 16148
		// (set) Token: 0x06003F15 RID: 16149
		TraceSeverity TraceSeverity { get; set; }

		// Token: 0x17001165 RID: 4453
		// (get) Token: 0x06003F16 RID: 16150
		// (set) Token: 0x06003F17 RID: 16151
		EventSeverity EventSeverity { get; set; }

		// Token: 0x17001166 RID: 4454
		// (get) Token: 0x06003F18 RID: 16152
		bool Hidden { get; }
	}
}
