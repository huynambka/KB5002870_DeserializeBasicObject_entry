using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

public class DomainListTreeView : TreeView
{
	protected override TreeNode CreateNode()
	{
		return new DomainListTreeNode();
	}
}
