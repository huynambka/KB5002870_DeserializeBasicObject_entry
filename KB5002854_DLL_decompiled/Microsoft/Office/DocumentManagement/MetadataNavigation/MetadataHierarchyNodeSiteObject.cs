using System;
using System.Web.UI;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Navigation;

namespace Microsoft.Office.DocumentManagement.MetadataNavigation;

internal sealed class MetadataHierarchyNodeSiteObject : MetadataHierarchyNode, IHierarchyData, ISPHierarchyData
{
	private IHierarchyData internalHierarchyData;

	private ISPHierarchyData internalSPHierarchyData;

	private string parentNodePath;

	private Guid? nodeFolderUniqueId;

	public override string Type => internalHierarchyData.Type;

	public override string Name => internalSPHierarchyData.Name;

	public override string Path
	{
		get
		{
			string path = internalHierarchyData.Path;
			if (Type == "FolderNode")
			{
				return string.Concat(path, ":", mylocalwebId, ":", mylocallistId, ":", mylocalsettingsnodeId);
			}
			return path;
		}
	}

	public override object UniqueNodeId => nodeFolderUniqueId;

	public override string ImageUrl
	{
		get
		{
			if (!IsPlvBreakawayNode)
			{
				return internalSPHierarchyData.ImageUrl;
			}
			return MetadataHierarchyNode.PlvFolderIcon;
		}
	}

	public override string ServerRelativeUrl => internalSPHierarchyData.ServerRelativeUrl;

	public override bool IsContextListNode => internalSPHierarchyData.IsContextListNode;

	public override bool HasChildren
	{
		get
		{
			if ("ListNode" == Type)
			{
				SPWeb val = null;
				MetadataNavigationHints? metadataNavigationHints = null;
				if (MetadataNavigationContext.Current.WebTreeCache.ContainsKey(mylocalwebId))
				{
					val = MetadataNavigationContext.Current.WebTreeCache[mylocalwebId];
				}
				else
				{
					val = GetWebForNode();
					MetadataNavigationContext.Current.WebTreeCache[mylocalwebId] = val;
				}
				metadataNavigationHints = MetadataNavigationContext.Current.GetMetadataNavigationHintsForList(val, ListId);
				if (metadataNavigationHints.HasValue)
				{
					MetadataNavigationHints? metadataNavigationHints2 = (MetadataNavigationHints?)((uint?)metadataNavigationHints & 1u);
					if (metadataNavigationHints2.GetValueOrDefault() != MetadataNavigationHints.NoSettings || !metadataNavigationHints2.HasValue)
					{
						return true;
					}
					MetadataNavigationHints? metadataNavigationHints3 = (MetadataNavigationHints?)((uint?)metadataNavigationHints & 2u);
					if ((metadataNavigationHints3.GetValueOrDefault() != MetadataNavigationHints.NoSettings || !metadataNavigationHints3.HasValue) && !MetadataNavigationContext.Current.IsConfigPageMode)
					{
						return false;
					}
				}
			}
			return internalHierarchyData.HasChildren;
		}
	}

	internal MetadataHierarchyNodeSiteObject()
	{
	}

	internal MetadataHierarchyNodeSiteObject(string parentNodePath, IHierarchyData internalSiteObjectNode)
	{
		parentNode = null;
		internalHierarchyData = internalSiteObjectNode;
		internalSPHierarchyData = (ISPHierarchyData)((internalSiteObjectNode is ISPHierarchyData) ? internalSiteObjectNode : null);
		mylocalpath = internalSiteObjectNode.Path;
		EnsureViewPathVarsInitialized();
		mylocalfieldId = MetadataNavigationItem.SpecialFieldIdFolder;
		this.parentNodePath = parentNodePath;
		if (internalHierarchyData.Type == "FolderNode")
		{
			if (!string.IsNullOrEmpty(this.parentNodePath))
			{
				MetadataHierarchyDataView.ExtractFieldsFromPath(this.parentNodePath, out var _, out mylocalwebId, out mylocallistId, out var _, out mylocalsettingsnodeId, out var _);
			}
			if (base.IsBreakawayNode)
			{
				mylocalsettingsnodeId = nodeFolderUniqueId.Value;
			}
		}
		else if (internalHierarchyData.Type == "ListNode")
		{
			mylocalfieldId = Guid.Empty;
			nodeFolderUniqueId = null;
			myhierarchy = null;
		}
	}

	public override IHierarchicalEnumerable GetChildren()
	{
		if (mylocalchildren == null)
		{
			mylocalchildren = MetadataHierarchyNodes.WrapHierarchyNodes(Path, internalHierarchyData.GetChildren());
		}
		return mylocalchildren;
	}

	internal override void EnsureViewPathVarsInitialized()
	{
		if (!viewPathVarsInitialized)
		{
			MetadataHierarchyDataView.ExtractFieldsFromPath(mylocalpath, out mylocaltype, out mylocalwebId, out mylocallistId, out mylocalfieldId, out mylocalsettingsnodeId, out var metaDataNodeIdOut);
			string text = metaDataNodeIdOut as string;
			if (!string.IsNullOrEmpty(text))
			{
				nodeFolderUniqueId = new Guid(text);
			}
			viewPathVarsInitialized = true;
		}
	}

	public override IHierarchyData GetParent()
	{
		if (parentNode == null)
		{
			parentNode = new MetadataHierarchyNodeSiteObject(null, internalHierarchyData.GetParent());
		}
		return parentNode;
	}
}
