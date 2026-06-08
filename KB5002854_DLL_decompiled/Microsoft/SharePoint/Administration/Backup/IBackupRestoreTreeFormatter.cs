using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Backup;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IBackupRestoreTreeFormatter
{
	string PreChildren(SPBackupRestoreObject obj, int depth);

	string PostChildren(SPBackupRestoreObject obj, int depth);

	string PreObject(SPBackupRestoreObject obj, int depth);

	string Object(SPBackupRestoreObject obj, int depth);

	string PostObject(SPBackupRestoreObject obj, int depth);
}
