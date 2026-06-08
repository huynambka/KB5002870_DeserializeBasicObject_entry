using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Administration;

[Guid("383C3978-3A59-49f3-AA36-22455E51A476")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SocialDatabase : Microsoft.Office.Server.Administration.BaseDatabase
{
	public SocialDatabase()
	{
	}

	internal SocialDatabase(SPDatabaseParameters parameters)
	{
	}

	public override void Provision()
	{
	}
}
