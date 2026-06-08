using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPSiteCreationProvider
{
	public abstract IEnumerable<SPContentDatabase> SelectContentDatabases(SPSiteCreationParameters creationParameters, IEnumerable<SPContentDatabase> contentDatabases);
}
