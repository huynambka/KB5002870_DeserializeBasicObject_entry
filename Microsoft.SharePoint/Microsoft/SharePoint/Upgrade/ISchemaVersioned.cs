using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003055 RID: 12373
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public interface ISchemaVersioned
	{
		// Token: 0x170099F7 RID: 39415
		// (get) Token: 0x0601DEE0 RID: 122592
		// (set) Token: 0x0601DEE1 RID: 122593
		Version SchemaVersion { get; set; }

		// Token: 0x170099F8 RID: 39416
		// (get) Token: 0x0601DEE2 RID: 122594
		Version TargetSchemaVersion { get; }
	}
}
