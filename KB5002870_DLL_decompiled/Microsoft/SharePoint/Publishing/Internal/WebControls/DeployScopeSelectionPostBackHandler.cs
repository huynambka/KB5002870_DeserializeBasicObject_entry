using System;
using System.Security.Permissions;
using System.Web.UI;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class DeployScopeSelectionPostBackHandler : Control, IPostBackEventHandler
{
	private const string SelectEventPrefix = "Select=";

	private const string SelectTreeEventPrefix = "SelectTree=";

	private const string UnselectEventPrefix = "Unselect=";

	private const string UnselectTreeEventPrefix = "UnselectTree=";

	private const string EventDelimiter = "=";

	private string treeViewId;

	public string TreeViewId
	{
		get
		{
			return treeViewId;
		}
		set
		{
			treeViewId = value;
		}
	}

	void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
	{
		DeployTreeView deployTreeView = findTargetTreeView();
		string targetSmtObjectId = eventArgument.Substring(checked(eventArgument.IndexOf("=", StringComparison.Ordinal) + 1));
		if (deployTreeView.TraverseToTreeNode(deployTreeView.Nodes[0], targetSmtObjectId) is DeployTreeNode deployTreeNode)
		{
			if (eventArgument.IndexOf("Select=", StringComparison.Ordinal) == 0)
			{
				deployTreeNode.MultiSelectNode();
			}
			else if (eventArgument.IndexOf("SelectTree=", StringComparison.Ordinal) == 0)
			{
				deployTreeNode.MultiSelectNodeWithSubTree();
			}
			else if (eventArgument.IndexOf("Unselect=", StringComparison.Ordinal) == 0)
			{
				deployTreeNode.UnselectNode();
			}
			else if (eventArgument.IndexOf("UnselectTree=", StringComparison.Ordinal) == 0)
			{
				deployTreeNode.UnselectTree();
			}
		}
	}

	private DeployTreeView findTargetTreeView()
	{
		Control control = FindControl(TreeViewId);
		if (control == null)
		{
			throw new ArgumentException(Resources.GetString("SmtPostBackHandlerCannotFindTreeView"));
		}
		if (!(control is DeployTreeView result))
		{
			throw new ArgumentException(Resources.GetString("SmtPostBackHandlerFoundTypeMismatchedControl"));
		}
		return result;
	}
}
