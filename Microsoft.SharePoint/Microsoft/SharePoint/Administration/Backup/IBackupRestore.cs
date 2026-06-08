using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x020002B4 RID: 692
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public interface IBackupRestore
	{
		// Token: 0x17000878 RID: 2168
		// (get) Token: 0x0600226D RID: 8813
		// (set) Token: 0x0600226E RID: 8814
		string Name { get; set; }

		// Token: 0x17000879 RID: 2169
		// (get) Token: 0x0600226F RID: 8815
		// (set) Token: 0x06002270 RID: 8816
		Guid Id { get; set; }

		// Token: 0x1700087A RID: 2170
		// (get) Token: 0x06002271 RID: 8817
		// (set) Token: 0x06002272 RID: 8818
		bool CanSelectForBackup { get; set; }

		// Token: 0x1700087B RID: 2171
		// (get) Token: 0x06002273 RID: 8819
		ulong DiskSizeRequired { get; }

		// Token: 0x1700087C RID: 2172
		// (get) Token: 0x06002274 RID: 8820
		// (set) Token: 0x06002275 RID: 8821
		bool CanSelectForRestore { get; set; }

		// Token: 0x1700087D RID: 2173
		// (get) Token: 0x06002276 RID: 8822
		bool CanRenameOnRestore { get; }

		// Token: 0x06002277 RID: 8823
		bool OnAbort(object sender, SPBackupRestoreInformation args);

		// Token: 0x06002278 RID: 8824
		bool OnPrepareBackup(object sender, SPBackupInformation args);

		// Token: 0x06002279 RID: 8825
		bool OnBackup(object sender, SPBackupInformation args);

		// Token: 0x0600227A RID: 8826
		bool OnBackupComplete(object sender, SPBackupInformation args);

		// Token: 0x0600227B RID: 8827
		void AddBackupObjects(SPBackupRestoreObject parent);

		// Token: 0x0600227C RID: 8828
		bool OnPreRestore(object sender, SPRestoreInformation args);

		// Token: 0x0600227D RID: 8829
		bool OnRestore(object sender, SPRestoreInformation args);

		// Token: 0x0600227E RID: 8830
		bool OnPostRestore(object sender, SPRestoreInformation args);
	}
}
