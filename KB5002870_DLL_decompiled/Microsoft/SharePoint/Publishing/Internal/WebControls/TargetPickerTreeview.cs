using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class TargetPickerTreeview : EcbEnabledTreeView
{
	private const string KeyRootList = "KeyRtLst";

	private SPList rootList;

	private bool isAnchored;

	private string defaultSelectionContext;

	internal bool IsAnchored
	{
		get
		{
			return isAnchored;
		}
		set
		{
			isAnchored = value;
		}
	}

	internal SPList RootList
	{
		get
		{
			if (rootList == null)
			{
				if (ViewState["KeyRtLst"] == null)
				{
					return null;
				}
				rootList = base.RootWeb.Lists[new Guid(ViewState["KeyRtLst"].ToString())];
			}
			return rootList;
		}
		set
		{
			if (value == null || value == null)
			{
				throw new ArgumentException(Resources.GetString("SmtValueIsNotWeb"));
			}
			rootList = value;
			ViewState["KeyRtLst"] = rootList.ID;
		}
	}

	internal string DefaultSelectionContext
	{
		get
		{
			return defaultSelectionContext;
		}
		set
		{
			defaultSelectionContext = value;
		}
	}

	internal override EcbEnabledTreeNode CreateNode(PublishingWeb area, EcbEnabledTreeNode parent)
	{
		return new TargetPickerTreeNode(this, area);
	}

	internal override EcbEnabledTreeNode CreateNode(SPWeb web, EcbEnabledTreeNode parent)
	{
		return new TargetPickerTreeNode(this, web);
	}

	internal override EcbEnabledTreeNode CreateNode(SPList list, EcbEnabledTreeNode parent)
	{
		return new TargetPickerTreeNode(this, list);
	}

	internal override EcbEnabledTreeNode CreateNode(SPFolder folder, EcbEnabledTreeNode parent)
	{
		return new TargetPickerTreeNode(this, folder);
	}

	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	protected override TreeNode CreateNode()
	{
		return new TargetPickerTreeNode(this);
	}

	protected override TreeNode GetNodeForInitialSelection(TreeNode rootNode, ref bool expand)
	{
		TreeNode result = null;
		string text = DefaultSelectionContext;
		expand = false;
		if (!string.IsNullOrEmpty(text))
		{
			result = TraverseToTreeNode(rootNode, text);
		}
		return result;
	}

	protected override TreeNode InitialLoadCreateRootNode()
	{
		SPWeb val = base.RootWeb;
		if (!isAnchored && !base.ScopeToWeb && val.ID != base.SPSite.RootWeb.ID)
		{
			SPWeb parentWeb = val.ParentWeb;
			while (parentWeb != null && ((SPSecurableObject)parentWeb).DoesUserHavePermissions((SPBasePermissions)67108864))
			{
				val = parentWeb;
				parentWeb = val.ParentWeb;
			}
		}
		base.RootWeb = val;
		EcbEnabledTreeNode ecbEnabledTreeNode;
		if (RootList == null)
		{
			ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(val);
			PublishingWeb area = objectSerializer.Area;
			ecbEnabledTreeNode = ((area == null) ? CreateNode(val, null) : CreateNode(area, null));
		}
		else
		{
			bool flag = SPUtility.ContextCompatibilityLevel >= 15 && base.SelectRootNodeOnInitialization && !string.IsNullOrEmpty(DefaultSelectionContext);
			SPFolder docSetRootFolder = null;
			if (flag)
			{
				docSetRootFolder = ObjectSerializer.GetObjectSerializer(DefaultSelectionContext).Folder;
				flag = docSetRootFolder != null && SPFolderHierarchy.IsInsideDocSetOrChildContentType(docSetRootFolder, RootList, out var isInsideVideoSet, out docSetRootFolder) && !isInsideVideoSet;
			}
			if (flag)
			{
				ecbEnabledTreeNode = CreateNode(docSetRootFolder, null);
				ecbEnabledTreeNode.IncludeDocSets = true;
			}
			else
			{
				ecbEnabledTreeNode = CreateNode(RootList, null);
			}
		}
		ecbEnabledTreeNode.PopulateOnDemand = true;
		base.Nodes.Add(ecbEnabledTreeNode);
		return ecbEnabledTreeNode;
	}
}
