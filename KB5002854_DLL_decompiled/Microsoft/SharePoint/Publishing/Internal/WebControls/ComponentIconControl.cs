using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Publishing.Internal.CodeBehind;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ComponentIconControl : Control
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Controls.Clear();
		Image image = new Image();
		image.ID = "ComponentIconControlImage";
		image.ImageUrl = ((SnippetMasterPage)Page.Master).ComponentObject.Icon;
		Controls.Add(image);
		base.CreateChildControls();
	}
}
