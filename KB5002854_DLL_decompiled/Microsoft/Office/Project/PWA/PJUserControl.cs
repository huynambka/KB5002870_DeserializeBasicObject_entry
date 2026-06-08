using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class PJUserControl : UserControl
{
	public PJWebPage PjWebPage => (PJWebPage)(object)Page;

	public PJContext PjContext => ((PJBasePage)(object)Page).PjContext;
}
