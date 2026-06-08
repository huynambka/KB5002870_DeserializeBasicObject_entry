using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Navigation;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPHierarchyDataView : HierarchicalDataSourceView
{
	internal const uint ShowWebChildren = 2u;

	internal const uint ShowListChildren = 4u;

	internal const uint ShowFolderChildren = 8u;

	internal const uint ShowDocLibChildren = 16u;

	private string m_name;

	private string m_nodeType;

	private string m_dsCtlName;

	private Guid m_webId;

	private Guid m_listId;

	private Guid m_folderId;

	private SPHierarchyDataSource m_ds;

	private SPHierarchyNodeCollection m_cachedResults;

	private uint m_filter;

	public string Name => m_name;

	internal string DataSourceControlName
	{
		get
		{
			return m_dsCtlName;
		}
		set
		{
			m_dsCtlName = value;
		}
	}

	internal SPHierarchyDataView(string name, SPHierarchyDataSource ds, SPHierarchyNodeCollection cache)
	{
		m_name = name;
		m_ds = ds;
		m_cachedResults = cache;
	}

	internal SPHierarchyDataView(string name, SPHierarchyDataSource ds)
		: this(name, ds, null)
	{
	}

	internal static void ExtractFieldsFromPath(string viewName, out string nodeType, out uint filter, out Guid webId, out Guid listId, out Guid folderId)
	{
		nodeType = null;
		filter = 0u;
		webId = Guid.Empty;
		listId = Guid.Empty;
		folderId = Guid.Empty;
		string text = ":";
		string[] array = viewName.Split(text.ToCharArray());
		if (array.Length == 0)
		{
			throw new SPException(SPResource.GetString("HierarchyUnableToParseDataPath", viewName));
		}
		int num = 0;
		int num2 = 1;
		int num3 = 2;
		int num4 = 3;
		int num5 = 4;
		filter = Convert.ToUInt32(array[num], CultureInfo.InvariantCulture);
		switch (array[num2])
		{
		case "WebTopNode":
			nodeType = array[num2];
			webId = new Guid(array[num3]);
			break;
		case "WebNode":
			nodeType = array[num2];
			webId = new Guid(array[num3]);
			break;
		case "ListNode":
			nodeType = array[num2];
			webId = new Guid(array[num3]);
			listId = new Guid(array[num4]);
			folderId = new Guid(array[num5]);
			break;
		case "ListTopNode":
			nodeType = array[num2];
			webId = new Guid(array[num3]);
			listId = new Guid(array[num4]);
			break;
		case "FolderNode":
			nodeType = array[num2];
			folderId = new Guid(array[2]);
			break;
		default:
			throw new SPException(SPResource.GetString("HierarchyUnableToParseDataPath", viewName));
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override IHierarchicalEnumerable Select()
	{
		if (m_cachedResults != null)
		{
			return m_cachedResults;
		}
		ExtractFieldsFromPath(m_name, out m_nodeType, out m_filter, out m_webId, out m_listId, out m_folderId);
		SPHierarchyNodeCollection sPHierarchyNodeCollection = null;
		try
		{
			if (m_nodeType == "WebTopNode")
			{
				sPHierarchyNodeCollection = GetNamespaceNodesForWebChildren(m_webId, m_filter, m_ds.ExpandFolderUrl);
			}
			else if (m_nodeType == "WebNode")
			{
				sPHierarchyNodeCollection = GetNamespaceNodesForWebChildren(m_webId, m_filter, null);
			}
			else if (m_nodeType == "ListNode")
			{
				sPHierarchyNodeCollection = GetNamespaceNodesForFolderChildren(m_folderId, m_filter);
			}
			else if (m_nodeType == "ListTopNode")
			{
				sPHierarchyNodeCollection = GetNamespaceNodesForListAndChildren(m_webId, m_listId, m_filter);
			}
			else if (m_nodeType == "FolderNode")
			{
				sPHierarchyNodeCollection = GetNamespaceNodesForFolderChildren(m_folderId, m_filter);
			}
			if (sPHierarchyNodeCollection == null)
			{
				throw new ArgumentException();
			}
			foreach (SPHierarchyNode item in sPHierarchyNodeCollection)
			{
				item.SetDataSourceCtlForNodeAndChildren(DataSourceControlName);
			}
			m_cachedResults = sPHierarchyNodeCollection;
			return sPHierarchyNodeCollection;
		}
		catch (SPQueryThrottledException ex)
		{
			ULS.SendTraceTag(17872269u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Query is throttled: {0}", ex);
			return new SPHierarchyNodeCollection();
		}
	}

	internal SPHierarchyNodeCollection GetNamespaceNodesForWebChildren(Guid webId, uint filter, string expandFolder)
	{
		return GetNamespaceNodesForWebAndChildren(webId, filter, expandFolder, bGetWeb: false);
	}

	internal SPHierarchyNodeCollection GetNamespaceNodesForWebAndChildren(Guid webId, uint filter, string expandFolder)
	{
		return GetNamespaceNodesForWebAndChildren(webId, filter, expandFolder, bGetWeb: true);
	}

	private SPHierarchyNodeCollection GetNamespaceNodesForWebAndChildren(Guid webId, uint filter, string expandFolder, bool bGetWeb)
	{
		uint num = (bGetWeb ? 1u : 0u);
		uint num2 = filter & 2;
		uint num3 = filter & 4;
		uint num4 = filter & 0x10;
		string text = null;
		text = m_ds.Web.ServerRelativeUrl.TrimStart('/');
		m_ds.Web.Request.GetWebAndChildrenNSInfo(m_ds.Web.Url, m_ds.Web.Site.ID, webId, num | num2 | num4 | num3, expandFolder != null, expandFolder, (uint)text.Length, out var pvarThisWeb, out var pvarSubwebs, out var pvarLists, out var pvarExpandedNodes, out var pdwThisWebCount, out var pdwSubwebCount, out var pdwListCount, out var pdwExpandedNodeCount);
		object[,] arrWebs = (object[,])pvarThisWeb;
		object[,] arrWebs2 = (object[,])pvarSubwebs;
		object[,] arrLists = (object[,])pvarLists;
		object[,] arrExpandedNodes = (object[,])pvarExpandedNodes;
		SPHierarchyNode sPHierarchyNode = null;
		SPHierarchyNodeCollection sPHierarchyNodeCollection = new SPHierarchyNodeCollection();
		if (bGetWeb)
		{
			if (pdwThisWebCount == 0)
			{
				return sPHierarchyNodeCollection;
			}
			sPHierarchyNode = GetWebNodeFromRow(m_ds, arrWebs, 0u, null, filter, childrenLoaded: true);
			sPHierarchyNodeCollection.Add(sPHierarchyNode);
		}
		for (uint num5 = 0u; num5 < pdwSubwebCount; num5++)
		{
			SPHierarchyNode webNodeFromRow = GetWebNodeFromRow(m_ds, arrWebs2, num5, sPHierarchyNode, filter, childrenLoaded: false);
			if (bGetWeb)
			{
				sPHierarchyNode.Children.Add(webNodeFromRow);
			}
			else
			{
				sPHierarchyNodeCollection.Add(webNodeFromRow);
			}
		}
		SPHierarchyNode sPHierarchyNode2 = null;
		for (uint num6 = 0u; num6 < pdwListCount; num6++)
		{
			SPHierarchyNode listNodeFromRow = GetListNodeFromRow(m_ds, arrLists, num6, sPHierarchyNode, filter, webId, childrenLoaded: false);
			if (sPHierarchyNode2 == null && listNodeFromRow.IsContextListNode)
			{
				sPHierarchyNode2 = listNodeFromRow;
			}
			if (bGetWeb)
			{
				sPHierarchyNode.Children.Add(listNodeFromRow);
			}
			else
			{
				sPHierarchyNodeCollection.Add(listNodeFromRow);
			}
		}
		if (sPHierarchyNode2 != null)
		{
			MakeHierarchyFromExpandedFolderRowset(m_ds, arrExpandedNodes, pdwExpandedNodeCount, sPHierarchyNode2.Children, filter);
			if (sPHierarchyNode2.Children.Count != 0)
			{
				CreateCachedViewsForNodes(m_ds, sPHierarchyNode2.Children, sPHierarchyNode2.Path);
			}
		}
		return sPHierarchyNodeCollection;
	}

	internal SPHierarchyNodeCollection GetNamespaceNodesForListAndChildren(Guid webId, Guid listId, uint filter)
	{
		return GetNamespaceNodesForListOrFolder(webId, listId, Guid.Empty, filter, bGetList: true);
	}

	internal SPHierarchyNodeCollection GetNamespaceNodesForFolderChildren(Guid folderId, uint filter)
	{
		return GetNamespaceNodesForListOrFolder(Guid.Empty, Guid.Empty, folderId, filter, bGetList: false);
	}

	private SPHierarchyNodeCollection GetNamespaceNodesForListOrFolder(Guid webId, Guid listId, Guid folderId, uint filter, bool bGetList)
	{
		uint num = (bGetList ? 1u : 0u);
		uint num2 = ((0 < (filter & 8)) ? 2u : 0u);
		m_ds.Web.Request.GetListAndChildrenNSInfo(m_ds.Web.Url, m_ds.Web.Site.ID, webId, listId, folderId, num | num2, out var pvarList, out var pvarSubfolders, out var pdwListCount, out var pdwSubfolderCount);
		object[,] arrLists = (object[,])pvarList;
		object[,] arrFolders = (object[,])pvarSubfolders;
		SPHierarchyNode sPHierarchyNode = null;
		SPHierarchyNodeCollection sPHierarchyNodeCollection = new SPHierarchyNodeCollection();
		if (bGetList)
		{
			if (pdwListCount == 0)
			{
				return new SPHierarchyNodeCollection();
			}
			sPHierarchyNode = GetListNodeFromRow(m_ds, arrLists, 0u, null, filter, webId, childrenLoaded: true);
			sPHierarchyNodeCollection.Add(sPHierarchyNode);
		}
		for (uint num3 = 0u; num3 < pdwSubfolderCount; num3++)
		{
			SPHierarchyNode folderNodeFromRow = GetFolderNodeFromRow(m_ds, arrFolders, num3, sPHierarchyNode, filter);
			if (bGetList)
			{
				sPHierarchyNode.Children.Add(folderNodeFromRow);
			}
			else
			{
				sPHierarchyNodeCollection.Add(folderNodeFromRow);
			}
		}
		return sPHierarchyNodeCollection;
	}

	internal static void CacheViewsForPath(SPHierarchyDataSource ds, string expandFolder, string topQueryDataPath, uint filter)
	{
		SPWeb web = ds.Web;
		string text = web.ServerRelativeUrl.TrimStart('/');
		object pvarFolders;
		uint pdwFolderCount;
		try
		{
			web.Request.GetExpandedFolderNSPath(web.Url, web.Site.ID, web.ID, expandFolder, (uint)text.Length, out pvarFolders, out pdwFolderCount);
		}
		catch (SPQueryThrottledException ex)
		{
			ULS.SendTraceTag(17872270u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Query is throttled: {0}", ex);
			return;
		}
		object[,] arrExpandedNodes = (object[,])pvarFolders;
		SPHierarchyNodeCollection sPHierarchyNodeCollection = new SPHierarchyNodeCollection();
		MakeHierarchyFromExpandedFolderRowset(ds, arrExpandedNodes, pdwFolderCount, sPHierarchyNodeCollection, filter);
		CreateCachedViewsForNodes(ds, sPHierarchyNodeCollection, topQueryDataPath);
	}

	private static void MakeHierarchyFromExpandedFolderRowset(SPHierarchyDataSource ds, object[,] arrExpandedNodes, uint cExpandedNodes, SPHierarchyNodeCollection topNodes, uint filter)
	{
		Hashtable hashtable = new Hashtable();
		ArrayList arrayList = new ArrayList();
		for (uint num = 0u; num < cExpandedNodes; num++)
		{
			SPHierarchyNode folderNodeFromRow = GetFolderNodeFromRow(ds, arrExpandedNodes, num, null, filter);
			hashtable[folderNodeFromRow.ServerRelativeUrl] = folderNodeFromRow;
			arrayList.Add(folderNodeFromRow.ServerRelativeUrl);
		}
		foreach (string item in arrayList)
		{
			SPHierarchyNode sPHierarchyNode = (SPHierarchyNode)hashtable[item];
			string key2 = "";
			int num2 = sPHierarchyNode.ServerRelativeUrl.LastIndexOf('/');
			if (num2 != -1)
			{
				key2 = sPHierarchyNode.ServerRelativeUrl.Substring(0, num2);
			}
			SPHierarchyNode sPHierarchyNode2 = (SPHierarchyNode)hashtable[key2];
			if (sPHierarchyNode2 != null)
			{
				sPHierarchyNode2.Children.Add(sPHierarchyNode);
				sPHierarchyNode.SetParent(sPHierarchyNode2);
			}
			else
			{
				topNodes.Add(sPHierarchyNode);
			}
		}
	}

	private static SPHierarchyNode GetWebNodeFromRow(SPHierarchyDataSource ds, object[,] arrWebs, uint idxRow, SPHierarchyNode parent, uint filter, bool childrenLoaded)
	{
		string name = (string)arrWebs[0u, idxRow];
		Guid guid = new Guid((byte[])arrWebs[1u, idxRow]);
		string url = (string)arrWebs[2u, idxRow];
		int webTemplate = (int)arrWebs[3u, idxRow];
		short webProvisionConfig = (short)arrWebs[4u, idxRow];
		short webMeetingCount = (short)arrWebs[5u, idxRow];
		string text = (string)arrWebs[6u, idxRow];
		string text2 = (string)arrWebs[7u, idxRow];
		if (!string.IsNullOrEmpty(text2))
		{
			name = text2;
		}
		else if (!string.IsNullOrEmpty(text) && !text.Equals("_WebTitle", StringComparison.Ordinal))
		{
			string localizedString = SPUtility.GetLocalizedString(text, "core", (uint)CultureInfo.CurrentUICulture.LCID);
			if (!string.IsNullOrEmpty(localizedString))
			{
				name = localizedString;
			}
		}
		return new SPHierarchyNode(parent, ds, Convert.ToString(filter, CultureInfo.InvariantCulture) + ":WebNode:" + guid.ToString(), url, name, "WebNode", Guid.Empty, null, -1, -1, webTemplate, webProvisionConfig, webMeetingCount, hasChildren: true, childrenLoaded);
	}

	private static SPHierarchyNode GetListNodeFromRow(SPHierarchyDataSource ds, object[,] arrLists, uint idxRow, SPHierarchyNode parent, uint filter, Guid webId, bool childrenLoaded)
	{
		string name = (string)arrLists[0u, idxRow];
		Guid listId = new Guid((byte[])arrLists[1u, idxRow]);
		string url = (string)arrLists[2u, idxRow];
		Guid guid = new Guid((byte[])arrLists[3u, idxRow]);
		string imageUrl = (string)arrLists[4u, idxRow];
		int baseType = (int)arrLists[5u, idxRow];
		int serverTemplate = (int)arrLists[6u, idxRow];
		bool hasChildren = (int)arrLists[7u, idxRow] > 0;
		string text = (string)arrLists[8u, idxRow];
		string text2 = (string)arrLists[9u, idxRow];
		if (!string.IsNullOrEmpty(text2))
		{
			name = text2;
		}
		else if (!string.IsNullOrEmpty(text) && !text.Equals("_ListTitle", StringComparison.Ordinal))
		{
			string localizedString = SPUtility.GetLocalizedString(text, "core", (uint)CultureInfo.CurrentUICulture.LCID);
			if (!string.IsNullOrEmpty(localizedString))
			{
				name = localizedString;
			}
		}
		string path = Convert.ToString(filter, CultureInfo.InvariantCulture) + ":ListNode:" + webId.ToString() + ":" + listId.ToString() + ":" + guid.ToString();
		return new SPHierarchyNode(parent, ds, path, url, name, "ListNode", listId, imageUrl, baseType, serverTemplate, -1, -1, 0, hasChildren, childrenLoaded);
	}

	private static SPHierarchyNode GetFolderNodeFromRow(SPHierarchyDataSource ds, object[,] arrFolders, uint idxRow, SPHierarchyNode parent, uint filter)
	{
		string name = (string)arrFolders[0u, idxRow];
		Guid guid = new Guid((byte[])arrFolders[1u, idxRow]);
		string url = (string)arrFolders[2u, idxRow];
		bool hasChildren = (int)arrFolders[3u, idxRow] > 0;
		return new SPHierarchyNode(listId: new Guid((byte[])arrFolders[4u, idxRow]), parent: parent, ds: ds, path: Convert.ToString(filter, CultureInfo.InvariantCulture) + ":FolderNode:" + guid.ToString(), url: url, name: name, type: "FolderNode", imageUrl: null, baseType: -1, serverTemplate: -1, webTemplate: -1, webProvisionConfig: -1, webMeetingCount: 0, hasChildren: hasChildren, childrenLoaded: false);
	}

	private static void CreateCachedViewsForNodes(SPHierarchyDataSource ds, SPHierarchyNodeCollection nodes, string viewDataPath)
	{
		SPHierarchyDataView view = new SPHierarchyDataView(viewDataPath, ds, nodes);
		ds.AddCachedView(view);
		foreach (SPHierarchyNode node in nodes)
		{
			if (node.Children.Count > 0)
			{
				CreateCachedViewsForNodes(ds, node.Children, node.Path);
			}
		}
	}
}
