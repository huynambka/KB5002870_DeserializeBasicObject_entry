using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Backup;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IBackupRestore
{
	string Name { get; set; }

	Guid Id { get; set; }

	bool CanSelectForBackup { get; set; }

	ulong DiskSizeRequired { get; }

	bool CanSelectForRestore { get; set; }

	bool CanRenameOnRestore { get; }

	bool OnAbort(object sender, SPBackupRestoreInformation args);

	bool OnPrepareBackup(object sender, SPBackupInformation args);

	bool OnBackup(object sender, SPBackupInformation args);

	bool OnBackupComplete(object sender, SPBackupInformation args);

	void AddBackupObjects(SPBackupRestoreObject parent);

	bool OnPreRestore(object sender, SPRestoreInformation args);

	bool OnRestore(object sender, SPRestoreInformation args);

	bool OnPostRestore(object sender, SPRestoreInformation args);
}
