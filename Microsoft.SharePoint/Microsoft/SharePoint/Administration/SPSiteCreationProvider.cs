using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009DF RID: 2527
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPSiteCreationProvider
	{
		// Token: 0x06006965 RID: 26981
		public abstract IEnumerable<SPContentDatabase> SelectContentDatabases(SPSiteCreationParameters creationParameters, IEnumerable<SPContentDatabase> contentDatabases);
	}
}
