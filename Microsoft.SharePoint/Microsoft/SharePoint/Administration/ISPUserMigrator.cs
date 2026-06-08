using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A49 RID: 2633
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface ISPUserMigrator
	{
		// Token: 0x06006DEF RID: 28143
		bool MigrateUserAccount(string oldLogin, string newLogin, bool enforceSidHistory);
	}
}
