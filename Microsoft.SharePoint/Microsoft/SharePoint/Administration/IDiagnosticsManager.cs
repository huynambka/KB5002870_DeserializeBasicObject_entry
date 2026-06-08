using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000639 RID: 1593
	[Obsolete("Use SPDiagnosticsServiceBase")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface IDiagnosticsManager
	{
		// Token: 0x06003F19 RID: 16153
		IEnumerable<IDiagnosticsLevel> GetItems();

		// Token: 0x06003F1A RID: 16154
		IDiagnosticsLevel GetItem(string name);

		// Token: 0x06003F1B RID: 16155
		void ResetItem(IDiagnosticsLevel item);

		// Token: 0x06003F1C RID: 16156
		void SetAll(TraceSeverity traceSeverity, EventSeverity eventSeverity);

		// Token: 0x06003F1D RID: 16157
		void SetAll(TraceSeverity traceSeverity);

		// Token: 0x06003F1E RID: 16158
		void ResetAll();

		// Token: 0x06003F1F RID: 16159
		void Update();
	}
}
