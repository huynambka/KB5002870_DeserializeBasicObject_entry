using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class HierarchyTreeNodeCollection : ICollection<TreeNode>, IEnumerable<TreeNode>, IEnumerable
{
	private TreeNodeCollection nodes;

	public int Count => nodes.Count;

	public bool IsReadOnly => false;

	internal HierarchyTreeNodeCollection(TreeNodeCollection nodes)
	{
		this.nodes = nodes;
	}

	public void Add(TreeNode child)
	{
		nodes.Add(child);
	}

	public void Clear()
	{
		nodes.Clear();
	}

	public bool Contains(TreeNode node)
	{
		return nodes.Contains(node);
	}

	public void CopyTo(TreeNode[] array, int index)
	{
		nodes.CopyTo(array, index);
	}

	public IEnumerator<TreeNode> GetEnumerator()
	{
		List<TreeNode> list = new List<TreeNode>();
		foreach (TreeNode node in nodes)
		{
			list.Add(node);
		}
		return list.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return nodes.GetEnumerator();
	}

	public bool Remove(TreeNode node)
	{
		bool flag = Contains(node);
		if (flag)
		{
			nodes.Remove(node);
		}
		return flag;
	}
}
