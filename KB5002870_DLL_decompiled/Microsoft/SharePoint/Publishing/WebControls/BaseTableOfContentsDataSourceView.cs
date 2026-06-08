using System;
using System.Collections;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class BaseTableOfContentsDataSourceView : LevelHierarchyDataSourceView
{
	protected SiteMapProvider Provider { get; private set; }

	public string AnchorWeb { get; set; }

	public bool IncludeContentFromStartingLocation { get; set; }

	protected virtual string SiteMapNodeUrl => AnchorWeb;

	protected BaseTableOfContentsDataSourceView(SiteMapProvider provider)
	{
		if (provider == null)
		{
			throw new ArgumentNullException("provider");
		}
		Provider = provider;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override IHierarchicalEnumerable Select()
	{
		SiteMapNode siteMapNode = Provider.FindSiteMapNode(SiteMapNodeUrl);
		LevelHierarchyEnumerableCollection levelHierarchyEnumerableCollection = new LevelHierarchyEnumerableCollection();
		if (siteMapNode != null)
		{
			levelHierarchyEnumerableCollection.Add(new RootElementData(siteMapNode, this, 1, base.HeaderText, base.HeaderTemplate));
		}
		else
		{
			ULS.SendTraceTag(913275246u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "TOC webpart: root element not found for anchor web: {0}", AnchorWeb);
			ULSEvent.eventCmsToCRootElementNotFound_s.Send(AnchorWeb);
		}
		return levelHierarchyEnumerableCollection;
	}

	protected virtual SiteMapNodeCollection GetChildNodes(SiteMapNode siteMapNode)
	{
		return Provider.GetChildNodes(siteMapNode);
	}

	public override IHierarchicalEnumerable GetChildren(LevelElementHierarchyData levelElementData)
	{
		if (levelElementData == null)
		{
			ULSEvent.eventCmsToCLevelElementDataNull.Send();
		}
		CommonUtilities.ConfirmNotNull(levelElementData, "levelElementData");
		ULS.SendTraceTag(913275249u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "TOC webpart: GetChildren called for area {0}. Level = {1}", levelElementData.Title, levelElementData.Level);
		LevelHierarchyEnumerableCollection levelHierarchyEnumerableCollection = new LevelHierarchyEnumerableCollection();
		if (levelElementData.Level >= base.NumLevels)
		{
			return levelHierarchyEnumerableCollection;
		}
		SiteMapNodeCollection childNodes = GetChildNodes(levelElementData.SiteMapNode);
		foreach (SiteMapNode item in childNodes)
		{
			int num = checked(levelElementData.Level + 1);
			LevelElementHierarchyData levelElementHierarchyData = ((num >= base.NumLevels) ? ((LevelElementHierarchyData)new LeafTypeAElementData(item, this, num)) : ((LevelElementHierarchyData)new LevelElementData(item, this, num)));
			levelHierarchyEnumerableCollection.Add(levelElementHierarchyData);
			ULS.SendTraceTag(913275251u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "TOC webpart: Adding child page {0}. Level = {1}", levelElementHierarchyData.Title, levelElementHierarchyData.Level);
		}
		return levelHierarchyEnumerableCollection;
	}

	private static int numLevelsForColumn(int colNum, int levelsPerColumn, int levelsLeftOver)
	{
		if (colNum <= levelsLeftOver)
		{
			return checked(levelsPerColumn + 1);
		}
		return levelsPerColumn;
	}

	internal static Hashtable colStartIndexes(int numCols, int numLevels)
	{
		Hashtable hashtable = new Hashtable();
		int num = 0;
		hashtable.Add(num, null);
		checked
		{
			if (numCols > 1)
			{
				int result;
				int levelsPerColumn = Math.DivRem(numLevels, numCols, out result);
				for (int i = 2; i <= numCols; i++)
				{
					int num2 = numLevelsForColumn(i - 1, levelsPerColumn, result);
					if (num2 > 0)
					{
						num += num2;
						if (num < numLevels)
						{
							hashtable.Add(num, null);
							ULS.SendTraceTag(913275256u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "TOC webpart: Column {0} will start with the root level at index position {1}", i, num);
						}
					}
				}
			}
			return hashtable;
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
		SiteMapNode siteMapNode = rootElementData.SiteMapNode;
		if (IncludeContentFromStartingLocation)
		{
			levelHierarchyEnumerableCollection.Add(new LevelElementData(siteMapNode, this, 1)
			{
				ShouldStartNewColumn = true
			});
		}
		else
		{
			SiteMapNodeCollection childNodes = Provider.GetChildNodes(siteMapNode);
			int count = childNodes.Count;
			Hashtable hashtable = colStartIndexes(base.NumColumns, count);
			for (int i = 0; i < count; i = checked(i + 1))
			{
				levelHierarchyEnumerableCollection.Add(new LevelElementData(childNodes[i], this, 1)
				{
					ShouldStartNewColumn = hashtable.ContainsKey(i)
				});
			}
		}
		return levelHierarchyEnumerableCollection;
	}
}
