using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPExternalApplicationRequestResult
{
	public abstract byte[] ClientHash { get; }

	public abstract Control GetContentControl(string initParameters);
}
