using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000C87 RID: 3207
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface IBackupRestoreTreeFormatter
	{
		// Token: 0x060089A4 RID: 35236
		string PreChildren(SPBackupRestoreObject obj, int depth);

		// Token: 0x060089A5 RID: 35237
		string PostChildren(SPBackupRestoreObject obj, int depth);

		// Token: 0x060089A6 RID: 35238
		string PreObject(SPBackupRestoreObject obj, int depth);

		// Token: 0x060089A7 RID: 35239
		string Object(SPBackupRestoreObject obj, int depth);

		// Token: 0x060089A8 RID: 35240
		string PostObject(SPBackupRestoreObject obj, int depth);
	}
}
