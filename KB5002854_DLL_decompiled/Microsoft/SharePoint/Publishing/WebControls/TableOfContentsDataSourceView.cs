using System.Collections;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class TableOfContentsDataSourceView : BaseTableOfContentsDataSourceView
{
	private bool includeHiddenPages;

	private bool includeHiddenWebs;

	private bool showPages;

	private TableOfContentsWebPart.NavigationSortOption sortWebsBy;

	private TableOfContentsWebPart.SortDirection sortWebsByDirection;

	private TableOfContentsWebPart.NavigationSortOption sortPagesBy;

	private TableOfContentsWebPart.SortDirection sortPagesByDirection;

	public bool IncludeHiddenPages
	{
		get
		{
			return includeHiddenPages;
		}
		set
		{
			includeHiddenPages = value;
		}
	}

	public bool IncludeHiddenWebs
	{
		get
		{
			return includeHiddenWebs;
		}
		set
		{
			includeHiddenWebs = value;
		}
	}

	public bool ShowPages
	{
		get
		{
			return showPages;
		}
		set
		{
			showPages = value;
		}
	}

	public TableOfContentsWebPart.NavigationSortOption SortWebsBy
	{
		get
		{
			return sortWebsBy;
		}
		set
		{
			sortWebsBy = value;
		}
	}

	public TableOfContentsWebPart.SortDirection SortWebsByDirection
	{
		get
		{
			return sortWebsByDirection;
		}
		set
		{
			sortWebsByDirection = value;
		}
	}

	public TableOfContentsWebPart.NavigationSortOption SortPagesBy
	{
		get
		{
			return sortPagesBy;
		}
		set
		{
			sortPagesBy = value;
		}
	}

	public TableOfContentsWebPart.SortDirection SortPagesByDirection
	{
		get
		{
			return sortPagesByDirection;
		}
		set
		{
			sortPagesByDirection = value;
		}
	}

	private NodeTypes IncludedHiddenTypes
	{
		get
		{
			NodeTypes nodeTypes = NodeTypes.None;
			nodeTypes = (NodeTypes)((int)nodeTypes | (includeHiddenPages ? 2 : 0));
			return (NodeTypes)((int)nodeTypes | (includeHiddenWebs ? 1 : 0));
		}
	}

	public TableOfContentsDataSourceView(PortalSiteMapProvider provider)
		: base(provider)
	{
	}

	public TableOfContentsDataSourceView()
		: base(PortalSiteMapProvider.CurrentNavSiteMapProvider)
	{
	}

	private void AddChildPages(LevelElementHierarchyData levelElementData, LevelHierarchyEnumerableCollection levelCollection)
	{
		SiteMapNodeCollection childNodes = GetChildNodes(levelElementData.SiteMapNode);
		foreach (SiteMapNode item in childNodes)
		{
			LeafTypeAElementData leafTypeAElementData = new LeafTypeAElementData(item, this, checked(levelElementData.Level + 1));
			levelCollection.Add(leafTypeAElementData);
			ULS.SendTraceTag(792091u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "TOC webpart: Adding child page {0}. Level = {1}", leafTypeAElementData.Title, leafTypeAElementData.Level);
		}
	}

	public override IHierarchicalEnumerable GetChildren(LevelElementHierarchyData levelElementData)
	{
		if (levelElementData == null)
		{
			ULSEvent.eventCmsToCLevelElementDataNull.Send();
		}
		CommonUtilities.ConfirmNotNull(levelElementData, "levelElementData");
		ULS.SendTraceTag(792092u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "TOC webpart: GetChildren called for area {0}. Level = {1}", levelElementData.Title, levelElementData.Level);
		LevelHierarchyEnumerableCollection levelHierarchyEnumerableCollection = new LevelHierarchyEnumerableCollection();
		if (levelElementData.Level < base.NumLevels)
		{
			AddChildWebs(levelElementData, levelHierarchyEnumerableCollection);
		}
		if (ShowPages)
		{
			AddChildPages(levelElementData, levelHierarchyEnumerableCollection);
		}
		checked
		{
			if (SPUtility.ContextCompatibilityLevel == 14 && base.IncludeContentFromStartingLocation && levelElementData.Level == 1)
			{
				int num = 1 + levelHierarchyEnumerableCollection.Count;
				Hashtable hashtable = BaseTableOfContentsDataSourceView.colStartIndexes(base.NumColumns, num);
				for (int i = 0; i < levelHierarchyEnumerableCollection.Count; i++)
				{
					if (levelHierarchyEnumerableCollection[i] is LevelElementData levelElementData2)
					{
						levelElementData2.ShouldStartNewColumn = hashtable.ContainsKey(i + 1);
					}
					else if (levelHierarchyEnumerableCollection[i] is LeafTypeAElementData leafTypeAElementData)
					{
						leafTypeAElementData.ShouldStartNewColumn = hashtable.ContainsKey(i + 1);
					}
				}
			}
			return levelHierarchyEnumerableCollection;
		}
	}

	protected override SiteMapNodeCollection GetChildNodes(SiteMapNode siteMapNode)
	{
		PortalSiteMapProvider portalSiteMapProvider = (PortalSiteMapProvider)base.Provider;
		PortalSiteMapNode node = (PortalSiteMapNode)siteMapNode;
		if (SortPagesBy == TableOfContentsWebPart.NavigationSortOption.NavigationOrder)
		{
			return portalSiteMapProvider.GetChildNodes(node, NodeTypes.AuthoredLink | NodeTypes.Page, IncludedHiddenTypes);
		}
		return portalSiteMapProvider.GetChildNodes(node, NodeTypes.AuthoredLink | NodeTypes.Page, IncludedHiddenTypes, TocOrder2ProviderOrder(SortPagesBy), TocDirection2ProviderAscending(SortPagesByDirection));
	}

	private void AddChildWebs(LevelElementHierarchyData levelElementHierarchyData, LevelHierarchyEnumerableCollection levelCollection)
	{
		PortalSiteMapProvider portalSiteMapProvider = (PortalSiteMapProvider)base.Provider;
		PortalSiteMapNode node = (PortalSiteMapNode)levelElementHierarchyData.SiteMapNode;
		SiteMapNodeCollection siteMapNodeCollection = ((SortPagesBy != TableOfContentsWebPart.NavigationSortOption.NavigationOrder) ? portalSiteMapProvider.GetChildNodes(node, NodeTypes.Area | NodeTypes.Heading, IncludedHiddenTypes, TocOrder2ProviderOrder(SortWebsBy), TocDirection2ProviderAscending(SortWebsByDirection)) : portalSiteMapProvider.GetChildNodes(node, NodeTypes.Area | NodeTypes.Heading, IncludedHiddenTypes));
		foreach (SiteMapNode item in siteMapNodeCollection)
		{
			LevelElementData levelElementData = new LevelElementData(item, this, checked(levelElementHierarchyData.Level + 1));
			levelCollection.Add(levelElementData);
			ULS.SendTraceTag(913275252u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "TOC webpart: Adding child area {0}. Level = {1}", levelElementData.Title, levelElementData.Level);
		}
	}

	public override IHierarchicalEnumerable GetRootLevelElements(RootElementData rootElementData)
	{
		if (rootElementData == null)
		{
			ULSEvent.eventCmsToCRootLevelElementDataNull.Send();
		}
		CommonUtilities.ConfirmNotNull(rootElementData, "rootElementData");
		LevelHierarchyEnumerableCollection levelHierarchyEnumerableCollection = new LevelHierarchyEnumerableCollection();
		PortalSiteMapNode portalSiteMapNode = rootElementData.SiteMapNode as PortalSiteMapNode;
		if (base.IncludeContentFromStartingLocation)
		{
			PortalSiteMapNode siteMapNode = portalSiteMapNode;
			LevelElementData levelElementData = new LevelElementData(siteMapNode, this, 1);
			levelElementData.ShouldStartNewColumn = true;
			levelHierarchyEnumerableCollection.Add(levelElementData);
		}
		else
		{
			PortalSiteMapProvider portalSiteMapProvider = (PortalSiteMapProvider)base.Provider;
			SiteMapNodeCollection siteMapNodeCollection = ((SortPagesBy != TableOfContentsWebPart.NavigationSortOption.NavigationOrder) ? portalSiteMapProvider.GetChildNodes(portalSiteMapNode, NodeTypes.Area | NodeTypes.Heading, IncludedHiddenTypes, TocOrder2ProviderOrder(SortWebsBy), TocDirection2ProviderAscending(SortWebsByDirection)) : portalSiteMapProvider.GetChildNodes(portalSiteMapNode, NodeTypes.Area | NodeTypes.Heading, IncludedHiddenTypes));
			int count = siteMapNodeCollection.Count;
			Hashtable hashtable = BaseTableOfContentsDataSourceView.colStartIndexes(base.NumColumns, count);
			PortalSiteMapNode portalSiteMapNode2 = null;
			LevelElementData levelElementData2 = null;
			for (int i = 0; i < count; i = checked(i + 1))
			{
				portalSiteMapNode2 = (PortalSiteMapNode)siteMapNodeCollection[i];
				levelElementData2 = new LevelElementData(portalSiteMapNode2, this, 1);
				levelElementData2.ShouldStartNewColumn = hashtable.ContainsKey(i);
				levelHierarchyEnumerableCollection.Add(levelElementData2);
				ULS.SendTraceTag(913275255u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "TOC webpart: Adding root level area {0}. Should start new column = {1}", levelElementData2.Title, levelElementData2.ShouldStartNewColumn);
			}
		}
		return levelHierarchyEnumerableCollection;
	}

	private static NodeOrder TocOrder2ProviderOrder(TableOfContentsWebPart.NavigationSortOption tocOrder)
	{
		NodeOrder result = NodeOrder.Title;
		switch (tocOrder)
		{
		case TableOfContentsWebPart.NavigationSortOption.Title:
			result = NodeOrder.Title;
			break;
		case TableOfContentsWebPart.NavigationSortOption.CreatedDate:
			result = NodeOrder.CreatedDate;
			break;
		case TableOfContentsWebPart.NavigationSortOption.LastModifiedDate:
			result = NodeOrder.LastModifiedDate;
			break;
		case TableOfContentsWebPart.NavigationSortOption.NavigationOrder:
			result = NodeOrder.Manual;
			break;
		}
		return result;
	}

	private static bool TocDirection2ProviderAscending(TableOfContentsWebPart.SortDirection tocDirection)
	{
		return tocDirection == TableOfContentsWebPart.SortDirection.Asc;
	}
}
