using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x020007EB RID: 2027
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface IDatabaseSnapshotRestore
	{
		// Token: 0x06004F93 RID: 20371
		void OnPreRestore(SPDatabaseSnapshotRestoreEvent args);

		// Token: 0x06004F94 RID: 20372
		void OnPostRestore(SPDatabaseSnapshotRestoreEvent args);
	}
}
