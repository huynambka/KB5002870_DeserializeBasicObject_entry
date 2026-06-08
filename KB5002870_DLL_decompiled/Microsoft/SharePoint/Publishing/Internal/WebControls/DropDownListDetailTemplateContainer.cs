using System.Security.Permissions;
using System.Web.UI;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class DropDownListDetailTemplateContainer : Control, INamingContainer
{
	private DropDownListWithDetails parent;

	public DropDownListWithDetails MasterControl => parent;

	public DropDownListDetailTemplateContainer(DropDownListWithDetails parent)
	{
		this.parent = parent;
	}
}
