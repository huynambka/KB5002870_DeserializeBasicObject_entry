using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPRequestThrottleClassifier : SPAutoSerializingObject
{
	public abstract SPRequestThrottleLevel ThrottleLevel { get; }

	public abstract bool Match(HttpRequest request);
}
