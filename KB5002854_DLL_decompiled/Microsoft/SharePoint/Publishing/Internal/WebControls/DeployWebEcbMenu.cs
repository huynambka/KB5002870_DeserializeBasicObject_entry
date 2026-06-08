using System.Web.UI;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal class DeployWebEcbMenu : DeployEcbMenu
{
	private const string WebMenuTemplate = "WebMenuTemplate";

	internal DeployWebEcbMenu(Control ownerControl, ObjectSerializer treeViewObject, DeployTreeNode treeNode, string menuPrefix)
		: base(ownerControl, treeViewObject, treeNode)
	{
		((Menu)this).TemplateId = menuPrefix + "WebMenuTemplate";
	}

	protected override void setupTypeSpecificMenu()
	{
		base.setupTypeSpecificMenu();
	}
}
