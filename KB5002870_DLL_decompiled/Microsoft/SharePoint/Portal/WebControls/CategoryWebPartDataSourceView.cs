using System;
using System.Collections;
using System.Security.Permissions;
using System.Web;
using System.Web.Caching;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class CategoryWebPartDataSourceView : LevelHierarchyDataSourceView
{
	private const int MaxNumberOfObjectsPerTypePerLevel = 100;

	internal const int DefaultCacheTimeout = 2700;

	private string _WebUrl = string.Empty;

	private string _SourceListName = string.Empty;

	private string _ViewID = string.Empty;

	private int _CacheTimeout = 2700;

	private string CurrentWebId = string.Empty;

	public string WebUrl
	{
		get
		{
			return _WebUrl;
		}
		set
		{
			_WebUrl = value;
		}
	}

	public int CacheTimeout
	{
		get
		{
			return _CacheTimeout;
		}
		set
		{
			if (value > 0)
			{
				_CacheTimeout = value;
			}
		}
	}

	public string SourceListName
	{
		get
		{
			return _SourceListName;
		}
		set
		{
			_SourceListName = value;
		}
	}

	public string ViewID
	{
		get
		{
			return _ViewID;
		}
		set
		{
			_ViewID = value;
		}
	}

	private static bool ShouldGetNodeFromCache
	{
		get
		{
			HttpContext current = HttpContext.Current;
			if (current == null)
			{
				return false;
			}
			SPWeb contextWeb = SPControl.GetContextWeb(current);
			return !((SPSecurableObject)contextWeb).DoesUserHavePermissions((SPBasePermissions)2048);
		}
	}

	public override IHierarchicalEnumerable Select()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		SiteDirectoryCategoryProvider siteDirectoryCategoryProvider = new SiteDirectoryCategoryProvider();
		siteDirectoryCategoryProvider.WebUrl = WebUrl;
		siteDirectoryCategoryProvider.SourceListName = SourceListName;
		siteDirectoryCategoryProvider.ViewID = ViewID;
		SiteMapNode rootNode = siteDirectoryCategoryProvider.RootNode;
		LevelHierarchyEnumerableCollection val = new LevelHierarchyEnumerableCollection();
		val.Add((IHierarchyData)new RootElementData(rootNode, (LevelHierarchyDataSourceView)(object)this, 1, ((LevelHierarchyDataSourceView)this).HeaderText, ((LevelHierarchyDataSourceView)this).HeaderTemplate));
		return (IHierarchicalEnumerable)val;
	}

	public override IHierarchicalEnumerable GetChildren(LevelElementHierarchyData levelElementData)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Expected O, but got Unknown
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected O, but got Unknown
		LevelHierarchyEnumerableCollection val = new LevelHierarchyEnumerableCollection();
		if (levelElementData == null)
		{
			return (IHierarchicalEnumerable)val;
		}
		SiteMapNode siteMapNode = levelElementData.SiteMapNode;
		if (siteMapNode != null)
		{
			string text = GenerateCacheValueKey(siteMapNode.Key);
			SiteMapNodeCollection siteMapNodeCollection = null;
			if (ShouldGetNodeFromCache)
			{
				siteMapNodeCollection = GetCachedSiteMapNodeCollection(text);
				if (siteMapNodeCollection == null)
				{
					ULS.SendTraceTag(926508919u, ULSCat.msoulscat_SPS_SiteDirectory, ULSTraceLevel.Medium, "Cache Miss. Site directory cached data not found for key {0}", text);
					siteMapNodeCollection = siteMapNode.ChildNodes;
					AddSiteMapNodeCollectionToCache(text, siteMapNodeCollection);
				}
			}
			else
			{
				siteMapNodeCollection = siteMapNode.ChildNodes;
				AddSiteMapNodeCollectionToCache(text, siteMapNodeCollection);
			}
			if (siteMapNode.ParentNode == null)
			{
				if (siteMapNodeCollection != null)
				{
					foreach (SiteMapNode item in siteMapNodeCollection)
					{
						LevelElementData val2 = new LevelElementData(item, (LevelHierarchyDataSourceView)(object)this, checked(levelElementData.Level + 1));
						val.Add((IHierarchyData)val2);
					}
				}
			}
			else if (siteMapNodeCollection != null)
			{
				foreach (SiteMapNode item2 in siteMapNodeCollection)
				{
					LeafTypeAElementData val3 = new LeafTypeAElementData(item2, (LevelHierarchyDataSourceView)(object)this, levelElementData.Level);
					val.Add((IHierarchyData)val3);
				}
			}
		}
		return (IHierarchicalEnumerable)val;
	}

	public override IHierarchicalEnumerable GetRootLevelElements(RootElementData rootElementData)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected O, but got Unknown
		LevelHierarchyEnumerableCollection val = new LevelHierarchyEnumerableCollection();
		if (rootElementData == null)
		{
			return (IHierarchicalEnumerable)val;
		}
		SiteMapNode siteMapNode = ((LevelElementHierarchyData)rootElementData).SiteMapNode;
		if (siteMapNode != null)
		{
			SiteMapNodeCollection siteMapNodeCollection = null;
			string text = GenerateCacheValueKey(siteMapNode.Key);
			if (ShouldGetNodeFromCache)
			{
				siteMapNodeCollection = GetCachedSiteMapNodeCollection(text);
				if (siteMapNodeCollection == null)
				{
					ULS.SendTraceTag(926508920u, ULSCat.msoulscat_SPS_SiteDirectory, ULSTraceLevel.Medium, "Cache Miss. Site directory cached data not found for key {0}", text);
					siteMapNodeCollection = siteMapNode.ChildNodes;
					AddSiteMapNodeCollectionToCache(text, siteMapNodeCollection);
				}
			}
			else
			{
				siteMapNodeCollection = siteMapNode.ChildNodes;
				AddSiteMapNodeCollectionToCache(text, siteMapNodeCollection);
			}
			if (siteMapNodeCollection == null)
			{
				return (IHierarchicalEnumerable)val;
			}
			int count = siteMapNodeCollection.Count;
			Hashtable hashtable = colStartIndexes(((LevelHierarchyDataSourceView)this).NumColumns, count);
			SiteMapNode siteMapNode2 = null;
			LevelElementData val2 = null;
			for (int i = 0; i < count; i = checked(i + 1))
			{
				siteMapNode2 = siteMapNodeCollection[i];
				val2 = new LevelElementData(siteMapNode2, (LevelHierarchyDataSourceView)(object)this, 1);
				val2.ShouldStartNewColumn = hashtable.ContainsKey(i);
				val.Add((IHierarchyData)val2);
			}
		}
		return (IHierarchicalEnumerable)val;
	}

	private int numLevelsForColumn(int colNum, int levelsPerColumn, int levelsLeftOver)
	{
		if (colNum <= levelsLeftOver)
		{
			return checked(levelsPerColumn + 1);
		}
		return levelsPerColumn;
	}

	private Hashtable colStartIndexes(int numCols, int numLevels)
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
						}
					}
				}
			}
			return hashtable;
		}
	}

	private string GenerateCacheValueKey(string key)
	{
		if (string.IsNullOrEmpty(key))
		{
			return string.Empty;
		}
		if (string.IsNullOrEmpty(GetCurrentWebId()))
		{
			return string.Empty;
		}
		return "__SiteDirectory_CatProviderValues__" + GetCurrentWebId() + "__" + key;
	}

	private string GetCurrentWebId()
	{
		if (string.IsNullOrEmpty(CurrentWebId))
		{
			HttpContext current = HttpContext.Current;
			if (current == null)
			{
				return string.Empty;
			}
			SPWeb contextWeb = SPControl.GetContextWeb(current);
			CurrentWebId = contextWeb.ID.ToString();
		}
		return CurrentWebId;
	}

	private static SiteMapNodeCollection GetCachedSiteMapNodeCollection(string valueKey)
	{
		HttpContext current = HttpContext.Current;
		if (current == null)
		{
			return null;
		}
		if (string.IsNullOrEmpty(valueKey))
		{
			return null;
		}
		return current.Cache[valueKey] as SiteMapNodeCollection;
	}

	private void AddSiteMapNodeCollectionToCache(string valueKey, SiteMapNodeCollection coll)
	{
		HttpContext current = HttpContext.Current;
		if (current != null && !string.IsNullOrEmpty(valueKey))
		{
			current.Cache.Insert(valueKey, coll, null, DateTime.Now.AddSeconds(CacheTimeout), TimeSpan.Zero, CacheItemPriority.High, null);
		}
	}
}
