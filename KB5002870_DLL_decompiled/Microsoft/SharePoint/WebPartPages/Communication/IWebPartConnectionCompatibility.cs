using System.Security.Permissions;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages.Communication;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IWebPartConnectionCompatibility
{
	bool IsCompatibleWith(System.Web.UI.WebControls.WebParts.WebPart consumerWebPart, ConnectionPoint srcConnectionPoint, ConnectionPoint targetConnectionPoint);
}
