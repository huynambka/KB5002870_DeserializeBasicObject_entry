using System;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Deployment;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class DeployTreeView : EcbEnabledTreeView
{
	internal enum ParentChildRelationship
	{
		Unknown,
		Child,
		Self
	}

	public delegate void MultiSelectedStateChangedEventHandler(object sender, EventArgs e);

	private const string KeySelectedWebs = "KeySlWbs";

	private Collection<SPExportObject> selectedWebs;

	public Collection<SPExportObject> SelectedWebs
	{
		get
		{
			if (selectedWebs == null)
			{
				if (ViewState["KeySlWbs"] == null)
				{
					ViewState["KeySlWbs"] = new Collection<SPExportObject>();
				}
				selectedWebs = (Collection<SPExportObject>)ViewState["KeySlWbs"];
			}
			return selectedWebs;
		}
	}

	public event MultiSelectedStateChangedEventHandler MultiSelectStateChanged;

	internal static bool RemoveFromSPExportObjectCollectionList(Collection<SPExportObject> list, Guid id)
	{
		bool result = false;
		foreach (SPExportObject item in list)
		{
			if (((SPDeploymentObject)item).Id.Equals(id))
			{
				list.Remove(item);
				result = true;
				break;
			}
		}
		return result;
	}

	internal static void AddToSPExportObjectCollectionList(Collection<SPExportObject> list, SPExportObject objToAdd)
	{
		RemoveFromSPExportObjectCollectionList(list, ((SPDeploymentObject)objToAdd).Id);
		list.Add(objToAdd);
	}

	internal static ParentChildRelationship GetParentChildRelationship(string potentialParentUrl, string potentialChildUrl)
	{
		ParentChildRelationship result = ParentChildRelationship.Unknown;
		if (string.IsNullOrEmpty(potentialParentUrl))
		{
			potentialParentUrl = string.Empty;
		}
		if (string.IsNullOrEmpty(potentialChildUrl))
		{
			potentialChildUrl = string.Empty;
		}
		potentialParentUrl = CommonUtilities.EnsureUrlStartsAndEndsWithSlash(potentialParentUrl);
		potentialChildUrl = CommonUtilities.EnsureUrlStartsAndEndsWithSlash(potentialChildUrl);
		if (potentialChildUrl.Length >= potentialParentUrl.Length && potentialChildUrl.StartsWith(potentialParentUrl, StringComparison.OrdinalIgnoreCase))
		{
			result = ((potentialChildUrl.Length != potentialParentUrl.Length) ? ParentChildRelationship.Child : ParentChildRelationship.Self);
		}
		return result;
	}

	internal void InitializeSelectedWebs(Collection<SPExportObject> selectedWebs)
	{
		if (selectedWebs == null)
		{
			throw new ArgumentNullException("selectedWebs");
		}
		ViewState["KeySlWbs"] = selectedWebs;
		this.selectedWebs = (Collection<SPExportObject>)ViewState["KeySlWbs"];
		raiseMultiSelectedStateChanged(new EventArgs());
	}

	internal void raiseMultiSelectedStateChanged(EventArgs e)
	{
		if (this.MultiSelectStateChanged != null)
		{
			this.MultiSelectStateChanged(this, e);
		}
	}

	internal void SelectNode(Guid webID, SPDeploymentObjectType type, string serverRelativeUrl, bool excludeChildren)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		SPExportObject val = new SPExportObject(webID, type, Guid.Empty, excludeChildren);
		val.Url = serverRelativeUrl;
		AddToSPExportObjectCollectionList(SelectedWebs, val);
		if (!excludeChildren)
		{
			Collection<SPExportObject> collection = new Collection<SPExportObject>();
			ParentChildRelationship parentChildRelationship = ParentChildRelationship.Unknown;
			foreach (SPExportObject selectedWeb in SelectedWebs)
			{
				parentChildRelationship = GetParentChildRelationship(val.Url, selectedWeb.Url);
				if (parentChildRelationship == ParentChildRelationship.Child)
				{
					AddToSPExportObjectCollectionList(collection, selectedWeb);
				}
			}
			foreach (SPExportObject item in collection)
			{
				RemoveFromSPExportObjectCollectionList(SelectedWebs, ((SPDeploymentObject)item).Id);
			}
		}
		raiseMultiSelectedStateChanged(new EventArgs());
	}

	internal void UnselectNode(Guid webID)
	{
		if (RemoveFromSPExportObjectCollectionList(SelectedWebs, webID))
		{
			raiseMultiSelectedStateChanged(new EventArgs());
		}
	}

	internal override EcbEnabledTreeNode CreateNode(PublishingWeb area, EcbEnabledTreeNode parent)
	{
		return new DeployTreeNode(this, area, getSelectStateForNewNode(area, parent as DeployTreeNode));
	}

	internal override EcbEnabledTreeNode CreateNode(SPWeb web, EcbEnabledTreeNode parent)
	{
		return new DeployTreeNode(this, web, getSelectStateForNewNode(web, parent as DeployTreeNode));
	}

	internal override EcbEnabledTreeNode CreateNode(SPList list, EcbEnabledTreeNode parent)
	{
		throw new InvalidOperationException(Resources.GetFormattedString("DeployInvalidTreeViewObject", "SPList"));
	}

	internal override EcbEnabledTreeNode CreateNode(SPFolder folder, EcbEnabledTreeNode parent)
	{
		throw new InvalidOperationException(Resources.GetFormattedString("DeployInvalidTreeViewObject", "SPFolder"));
	}

	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	protected override TreeNode CreateNode()
	{
		return new DeployTreeNode(this, DeployTreeNodeSelectState.Unselected);
	}

	protected override TreeNode InitialLoadCreateRootNode()
	{
		SPWeb web = base.RootWeb;
		ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(web);
		PublishingWeb area = objectSerializer.Area;
		EcbEnabledTreeNode ecbEnabledTreeNode = ((area == null) ? CreateNode(web, null) : CreateNode(area, null));
		ecbEnabledTreeNode.PopulateOnDemand = true;
		base.Nodes.Add(ecbEnabledTreeNode);
		return ecbEnabledTreeNode;
	}

	private DeployTreeNodeSelectState getSelectStateForNewNode(PublishingWeb area, DeployTreeNode parent)
	{
		return getSelectStateForNewNode(area.Web, parent);
	}

	private DeployTreeNodeSelectState getSelectStateForNewNode(SPWeb web, DeployTreeNode parent)
	{
		DeployTreeNodeSelectState deployTreeNodeSelectState = DeployTreeNodeSelectState.Unselected;
		if (parent != null && (parent.SelectState == DeployTreeNodeSelectState.SelectedViaAncestor || parent.SelectState == DeployTreeNodeSelectState.SelectedWithEntireSubtree))
		{
			return DeployTreeNodeSelectState.SelectedViaAncestor;
		}
		if (parent != null && (parent.SelectState == DeployTreeNodeSelectState.Unselected || parent.SelectState == DeployTreeNodeSelectState.SelectedWithNoChildrenSelected))
		{
			return DeployTreeNodeSelectState.Unselected;
		}
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		ParentChildRelationship parentChildRelationship = ParentChildRelationship.Unknown;
		foreach (SPExportObject selectedWeb in SelectedWebs)
		{
			switch (GetParentChildRelationship(web.ServerRelativeUrl, selectedWeb.Url))
			{
			case ParentChildRelationship.Self:
				if (selectedWeb.ExcludeChildren)
				{
					flag = true;
				}
				else
				{
					flag2 = true;
				}
				break;
			case ParentChildRelationship.Child:
				flag3 = true;
				break;
			}
		}
		if (flag)
		{
			if (flag3)
			{
				return DeployTreeNodeSelectState.SelectedWithOneOrMoreChildrenSelected;
			}
			return DeployTreeNodeSelectState.SelectedWithNoChildrenSelected;
		}
		if (flag2)
		{
			return DeployTreeNodeSelectState.SelectedWithEntireSubtree;
		}
		if (flag3)
		{
			return DeployTreeNodeSelectState.UnselectedWithOneOrMoreChildrenSelected;
		}
		return DeployTreeNodeSelectState.Unselected;
	}
}
