using System.Security.Permissions;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class SimpleTree
{
	private string[] parents;

	private string[][][] children;

	public SimpleTree(string[] parents, string[][][] children)
	{
		this.parents = parents;
		this.children = children;
	}

	public string[] GetParents()
	{
		return parents;
	}

	public string[][][] GetChildren()
	{
		return children;
	}
}
