using System.Security.Permissions;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Infrastructure;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class SharePointTimeZone : Microsoft.Office.Server.Utilities.SharePointTimeZone
{
	public SharePointTimeZone(int nID)
		: base(nID)
	{
	}
}
