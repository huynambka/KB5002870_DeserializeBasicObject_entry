using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class RenderingTemplateContainer : Control, IDataItemContainer, INamingContainer
{
	public object DataItem
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return null;
		}
	}

	public int DataItemIndex
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return 0;
		}
	}

	public int DisplayIndex
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return 0;
		}
	}
}
