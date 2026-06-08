using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Backup;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPBackupInformation : SPBackupRestoreInformation
{
	public bool IsDifferentialBackupRequested
	{
		get
		{
			return GetParameterAsBool("SPRequestDifferentialBackup", defaultValue: false);
		}
		set
		{
			SetParameter("SPRequestDifferentialBackup", value.ToString());
		}
	}

	internal SPBackupInformation(SPBackupRestore br, SPBackupRestoreObject self)
		: base(br, self)
	{
	}
}
