using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008FC RID: 2300
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public interface ISPGroupMigrator
	{
		// Token: 0x06005F8D RID: 24461
		bool MigrateGroup(string oldName, string newName);
	}
}
