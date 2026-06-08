using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000CC6 RID: 3270
	// (Invoke) Token: 0x06008CA4 RID: 36004
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public delegate void SPRestoreCompleteEventHandler(object sender, SPRestoreEventArgs e);
}
