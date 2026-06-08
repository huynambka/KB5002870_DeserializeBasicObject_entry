using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000864 RID: 2148
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface IBackupRestoreConfiguration : IBackupRestore
	{
		// Token: 0x17001891 RID: 6289
		// (get) Token: 0x0600580A RID: 22538
		bool CanBackupRestoreAsConfiguration { get; }
	}
}
