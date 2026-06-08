using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class HierarchyTree : WebControl, INamingContainer
{
	private TreeView tree;

	private Panel treeContainer;

	private HierarchyTreeNodeCollection nodes;

	public string ClientTreeName => ClientID + "_HierTree";

	public HierarchyTreeNodeCollection Nodes
	{
		get
		{
			if (nodes == null)
			{
				EnsureChildControls();
				nodes = new HierarchyTreeNodeCollection(tree.Nodes);
			}
			return nodes;
		}
	}

	public event TreeNodeEventHandler TreeNodePopulate;

	internal EwrTreeNode FindNode(string value)
	{
		return FindSubNode(tree.Nodes, value) as EwrTreeNode;
	}

	protected override void CreateChildControls()
	{
		treeContainer = new Panel();
		treeContainer.ID = "TreeContainer";
		Controls.Add(treeContainer);
		tree = new TreeView();
		tree.ID = "TreeView";
		tree.ShowCheckBoxes = TreeNodeTypes.All;
		tree.ShowExpandCollapse = true;
		tree.ExpandDepth = 0;
		tree.TreeNodePopulate += tree_TreeNodePopulate;
		tree.PopulateNodesFromClient = true;
		treeContainer.Controls.Add(tree);
	}

	protected override void OnPreRender(EventArgs e)
	{
		CssClass = "ms-vb";
		FixTreeCheckState();
		ScriptLink.Register(Page, "BITreeView.js", false);
		string text = "var " + ClientTreeName + "=createEwrTreeView('" + treeContainer.ClientID + "');";
		SPPageContentManager.RegisterStartupScript(Page, GetType(), "initTree" + ClientID, text);
		base.OnPreRender(e);
	}

	private static TreeNode FindSubNode(TreeNodeCollection nodes, string value)
	{
		foreach (TreeNode node in nodes)
		{
			if (node.Value == value)
			{
				return node;
			}
			TreeNode treeNode2 = FindSubNode(node.ChildNodes, value);
			if (treeNode2 != null)
			{
				return treeNode2;
			}
		}
		return null;
	}

	private void FixTreeCheckState()
	{
		foreach (EwrTreeNode node in Nodes)
		{
			PropagateChecked(node);
		}
		foreach (EwrTreeNode node2 in Nodes)
		{
			node2.EwrChecked = GetEffectiveCheckState(node2);
		}
	}

	private void PropagateChecked(EwrTreeNode node)
	{
		foreach (EwrTreeNode childNode in node.ChildNodes)
		{
			if (node.Checked)
			{
				childNode.EwrChecked = EwrTreeNode.EwrNodeCheckState.Checked;
			}
			PropagateChecked(childNode);
		}
	}

	private EwrTreeNode.EwrNodeCheckState GetEffectiveCheckState(EwrTreeNode node)
	{
		if (node.ChildNodes.Count == 0)
		{
			if (!node.Checked)
			{
				return EwrTreeNode.EwrNodeCheckState.NotChecked;
			}
			return EwrTreeNode.EwrNodeCheckState.Checked;
		}
		bool flag = true;
		bool flag2 = true;
		foreach (EwrTreeNode childNode in node.ChildNodes)
		{
			switch (childNode.EwrChecked = GetEffectiveCheckState(childNode))
			{
			case EwrTreeNode.EwrNodeCheckState.Checked:
				flag2 = false;
				break;
			case EwrTreeNode.EwrNodeCheckState.NotChecked:
				flag = false;
				break;
			case EwrTreeNode.EwrNodeCheckState.Partial:
				flag = false;
				flag2 = false;
				break;
			default:
				throw new InvalidOperationException();
			}
		}
		if (flag)
		{
			return EwrTreeNode.EwrNodeCheckState.Checked;
		}
		if (flag2)
		{
			return EwrTreeNode.EwrNodeCheckState.NotChecked;
		}
		return EwrTreeNode.EwrNodeCheckState.Partial;
	}

	private void tree_TreeNodePopulate(object sender, TreeNodeEventArgs e)
	{
		if (this.TreeNodePopulate != null)
		{
			this.TreeNodePopulate(sender, e);
		}
	}
}
