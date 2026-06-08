using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Deployment;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal sealed class DeployTreeNode : EcbEnabledTreeNode
{
	private const string MenuPrefix = "TV";

	private static string[] imageUrls = new string[6] { "/_layouts/images/DeployUnselected.gif", "/_layouts/images/DeployUnselectedSomeChildren.gif", "/_layouts/images/DeploySelectedNoChildren.gif", "/_layouts/images/DeploySelectedSomeChildren.gif", "/_layouts/images/DeploySelectedAllChildren.gif", "/_layouts/images/DeploySelectedViaAncestor.gif" };

	private static string[] imageToolTipFormatStrings = new string[6]
	{
		Resources.GetString("DeployScopeNodeUnselectedToolTip"),
		Resources.GetString("DeployScopeNodeUnselectedSomeChildrenToolTip"),
		Resources.GetString("DeployScopeNodeSelectedNoChildrenToolTip"),
		Resources.GetString("DeployScopeNodeSelectedSomeChildrenToolTip"),
		Resources.GetString("DeployScopeNodeSelectedAllChildrenToolTip"),
		Resources.GetString("DeployScopeNodeSelectedViaAncestoreToolTip")
	};

	private DeployTreeNodeSelectState selectState = DeployTreeNodeSelectState.Unknown;

	internal DeployTreeNodeSelectState SelectState
	{
		get
		{
			if (selectState == DeployTreeNodeSelectState.Unknown)
			{
				selectState = getSelectStateFromViewState();
			}
			return selectState;
		}
		set
		{
			if (value != selectState)
			{
				selectState = value;
				base.ImageUrl = imageUrls[(int)value];
				base.ImageToolTip = imageToolTipFormatStrings[(int)value];
				ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(ownerTreeView.SPSite, base.Value);
				int num = (int)value;
				objectSerializer.UserData = num.ToString(CultureInfo.InvariantCulture);
				base.Value = objectSerializer.Id;
				ObjectSerializer objectSerializer2 = ObjectSerializer.GetObjectSerializer(ownerTreeView.SPSite, base.Value);
				switch (selectState)
				{
				case DeployTreeNodeSelectState.SelectedWithEntireSubtree:
					((DeployTreeView)ownerTreeView).SelectNode(objectSerializer2.Web.ID, (SPDeploymentObjectType)1, objectSerializer2.Web.ServerRelativeUrl, excludeChildren: false);
					break;
				case DeployTreeNodeSelectState.SelectedWithNoChildrenSelected:
				case DeployTreeNodeSelectState.SelectedWithOneOrMoreChildrenSelected:
					((DeployTreeView)ownerTreeView).SelectNode(objectSerializer2.Web.ID, (SPDeploymentObjectType)1, objectSerializer2.Web.ServerRelativeUrl, excludeChildren: true);
					break;
				case DeployTreeNodeSelectState.Unselected:
				case DeployTreeNodeSelectState.UnselectedWithOneOrMoreChildrenSelected:
					((DeployTreeView)ownerTreeView).UnselectNode(objectSerializer2.Web.ID);
					break;
				}
			}
		}
	}

	internal DeployTreeNode(EcbEnabledTreeView owner, DeployTreeNodeSelectState selectState)
		: base(owner)
	{
		base.ImageUrl = imageUrls[(int)selectState];
		base.ImageToolTip = imageToolTipFormatStrings[(int)selectState];
		base.NavigateUrl = string.Empty;
	}

	internal DeployTreeNode(EcbEnabledTreeView owner, SPWeb web, DeployTreeNodeSelectState selectState)
		: base(owner, web)
	{
		SelectState = selectState;
		base.NavigateUrl = string.Empty;
	}

	internal DeployTreeNode(EcbEnabledTreeView owner, PublishingWeb area, DeployTreeNodeSelectState selectState)
		: base(owner, area)
	{
		SelectState = selectState;
		base.NavigateUrl = string.Empty;
	}

	internal DeployTreeNode(EcbEnabledTreeView owner, TreeNode parentTreeNode)
		: base(owner, parentTreeNode)
	{
		DeployTreeNode deployTreeNode = (DeployTreeNode)parentTreeNode;
		if (deployTreeNode != null && (deployTreeNode.SelectState == DeployTreeNodeSelectState.SelectedWithEntireSubtree || deployTreeNode.SelectState == DeployTreeNodeSelectState.SelectedViaAncestor))
		{
			SelectState = DeployTreeNodeSelectState.SelectedViaAncestor;
		}
		else if (deployTreeNode != null && (deployTreeNode.SelectState == DeployTreeNodeSelectState.SelectedWithNoChildrenSelected || deployTreeNode.SelectState == DeployTreeNodeSelectState.Unselected))
		{
			SelectState = DeployTreeNodeSelectState.Unselected;
		}
		else
		{
			SelectState = DeployTreeNodeSelectState.Unknown;
		}
		base.NavigateUrl = string.Empty;
	}

	protected override TreeViewEcbMenu createEcbMenu(Control ownerTreeView, ObjectSerializer treeViewObject, ObjectSerializer treeViewObjectParent)
	{
		DeployEcbMenu deployEcbMenu = null;
		return DeployEcbMenuFactory.CreateDeployEcbMenu(ownerTreeView, treeViewObject, this, "TV");
	}

	internal void MultiSelectNode()
	{
		switch (SelectState)
		{
		case DeployTreeNodeSelectState.Unselected:
			SelectState = DeployTreeNodeSelectState.SelectedWithNoChildrenSelected;
			break;
		case DeployTreeNodeSelectState.UnselectedWithOneOrMoreChildrenSelected:
			SelectState = DeployTreeNodeSelectState.SelectedWithOneOrMoreChildrenSelected;
			break;
		}
		UpdateParentsWithSelectedChild();
	}

	internal void MultiSelectNodeWithSubTree()
	{
		foreach (TreeNode childNode in base.ChildNodes)
		{
			DeployTreeNode deployTreeNode = (DeployTreeNode)childNode;
			deployTreeNode.MultiSelectNodeViaAncestor();
		}
		SelectState = DeployTreeNodeSelectState.SelectedWithEntireSubtree;
		UpdateParentsWithSelectedChild();
	}

	internal void MultiSelectNodeViaAncestor()
	{
		foreach (TreeNode childNode in base.ChildNodes)
		{
			DeployTreeNode deployTreeNode = (DeployTreeNode)childNode;
			deployTreeNode.MultiSelectNodeViaAncestor();
		}
		SelectState = DeployTreeNodeSelectState.SelectedViaAncestor;
	}

	internal void UnselectNode()
	{
		DeployTreeNodeSelectState deployTreeNodeSelectState = SelectState;
		if (SelectState == DeployTreeNodeSelectState.SelectedWithEntireSubtree || SelectState == DeployTreeNodeSelectState.SelectedViaAncestor)
		{
			foreach (TreeNode childNode in base.ChildNodes)
			{
				DeployTreeNode deployTreeNode = (DeployTreeNode)childNode;
				deployTreeNode.UnselectNode();
			}
			SelectState = DeployTreeNodeSelectState.Unselected;
		}
		else if (SelectState == DeployTreeNodeSelectState.SelectedWithOneOrMoreChildrenSelected)
		{
			SelectState = DeployTreeNodeSelectState.UnselectedWithOneOrMoreChildrenSelected;
		}
		else if (SelectState == DeployTreeNodeSelectState.SelectedViaAncestor || SelectState == DeployTreeNodeSelectState.SelectedWithNoChildrenSelected)
		{
			SelectState = DeployTreeNodeSelectState.Unselected;
		}
		if (deployTreeNodeSelectState == DeployTreeNodeSelectState.SelectedWithNoChildrenSelected || deployTreeNodeSelectState == DeployTreeNodeSelectState.SelectedWithEntireSubtree)
		{
			((DeployTreeNode)base.Parent)?.CheckIfChildrenSelected();
		}
	}

	internal void UnselectTree()
	{
		unselectTreeInternal();
		Collection<SPExportObject> collection = new Collection<SPExportObject>();
		ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(ownerTreeView.SPSite, base.Value);
		string serverRelativeUrl = objectSerializer.Web.ServerRelativeUrl;
		DeployTreeView.ParentChildRelationship parentChildRelationship = DeployTreeView.ParentChildRelationship.Unknown;
		foreach (SPExportObject selectedWeb in ((DeployTreeView)ownerTreeView).SelectedWebs)
		{
			parentChildRelationship = DeployTreeView.GetParentChildRelationship(serverRelativeUrl, selectedWeb.Url);
			if (parentChildRelationship == DeployTreeView.ParentChildRelationship.Child || parentChildRelationship == DeployTreeView.ParentChildRelationship.Self)
			{
				DeployTreeView.AddToSPExportObjectCollectionList(collection, selectedWeb);
			}
		}
		foreach (SPExportObject item in collection)
		{
			DeployTreeView.RemoveFromSPExportObjectCollectionList(((DeployTreeView)ownerTreeView).SelectedWebs, ((SPDeploymentObject)item).Id);
		}
		((DeployTreeView)ownerTreeView).raiseMultiSelectedStateChanged(new EventArgs());
		((DeployTreeNode)base.Parent)?.CheckIfChildrenSelected();
	}

	private void unselectTreeInternal()
	{
		SelectState = DeployTreeNodeSelectState.Unselected;
		foreach (TreeNode childNode in base.ChildNodes)
		{
			((DeployTreeNode)childNode).unselectTreeInternal();
		}
	}

	internal void CheckIfChildrenSelected()
	{
		bool flag = false;
		foreach (TreeNode childNode in base.ChildNodes)
		{
			DeployTreeNode deployTreeNode = (DeployTreeNode)childNode;
			if (deployTreeNode.SelectState == DeployTreeNodeSelectState.SelectedWithEntireSubtree || deployTreeNode.SelectState == DeployTreeNodeSelectState.SelectedWithNoChildrenSelected || deployTreeNode.SelectState == DeployTreeNodeSelectState.SelectedWithOneOrMoreChildrenSelected || deployTreeNode.SelectState == DeployTreeNodeSelectState.UnselectedWithOneOrMoreChildrenSelected)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			if (SelectState == DeployTreeNodeSelectState.SelectedWithOneOrMoreChildrenSelected)
			{
				SelectState = DeployTreeNodeSelectState.SelectedWithNoChildrenSelected;
			}
			else
			{
				SelectState = DeployTreeNodeSelectState.Unselected;
			}
		}
		if (base.Parent != null && SelectState == DeployTreeNodeSelectState.Unselected)
		{
			((DeployTreeNode)base.Parent).CheckIfChildrenSelected();
		}
	}

	internal void UpdateParentsWithSelectedChild()
	{
		DeployTreeNode deployTreeNode = this;
		bool flag = false;
		while (!flag && deployTreeNode.Parent != null)
		{
			DeployTreeNode deployTreeNode2 = (DeployTreeNode)deployTreeNode.Parent;
			switch (deployTreeNode2.SelectState)
			{
			case DeployTreeNodeSelectState.SelectedWithNoChildrenSelected:
				deployTreeNode2.SelectState = DeployTreeNodeSelectState.SelectedWithOneOrMoreChildrenSelected;
				break;
			case DeployTreeNodeSelectState.Unselected:
				deployTreeNode2.SelectState = DeployTreeNodeSelectState.UnselectedWithOneOrMoreChildrenSelected;
				break;
			default:
				flag = true;
				break;
			}
			deployTreeNode = deployTreeNode2;
		}
	}

	private DeployTreeNodeSelectState getSelectStateFromViewState()
	{
		DeployTreeNodeSelectState result = DeployTreeNodeSelectState.Unknown;
		ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(ownerTreeView.SPSite, base.Value);
		string userData = objectSerializer.UserData;
		if (userData != null)
		{
			result = (DeployTreeNodeSelectState)Convert.ToInt32(userData, CultureInfo.InvariantCulture);
		}
		return result;
	}
}
