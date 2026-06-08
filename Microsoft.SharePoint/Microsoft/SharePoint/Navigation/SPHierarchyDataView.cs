using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Navigation
{
	// Token: 0x02001D2C RID: 7468
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class SPHierarchyDataView : HierarchicalDataSourceView
	{
		// Token: 0x06012795 RID: 75669 RVA: 0x0071725F File Offset: 0x0071545F
		internal SPHierarchyDataView(string name, SPHierarchyDataSource ds, SPHierarchyNodeCollection cache)
		{
			this.m_name = name;
			this.m_ds = ds;
			this.m_cachedResults = cache;
		}

		// Token: 0x06012796 RID: 75670 RVA: 0x0071727C File Offset: 0x0071547C
		internal SPHierarchyDataView(string name, SPHierarchyDataSource ds)
			: this(name, ds, null)
		{
		}

		// Token: 0x170059AD RID: 22957
		// (get) Token: 0x06012797 RID: 75671 RVA: 0x00717287 File Offset: 0x00715487
		public string Name
		{
			get
			{
				return this.m_name;
			}
		}

		// Token: 0x06012798 RID: 75672 RVA: 0x00717290 File Offset: 0x00715490
		internal static void ExtractFieldsFromPath(string viewName, out string nodeType, out uint filter, out Guid webId, out Guid listId, out Guid folderId)
		{
			nodeType = null;
			filter = 0U;
			webId = Guid.Empty;
			listId = Guid.Empty;
			folderId = Guid.Empty;
			string text = ":";
			string[] array = viewName.Split(text.ToCharArray());
			if (array.Length == 0)
			{
				throw new SPException(SPResource.GetString("HierarchyUnableToParseDataPath", new object[] { viewName }));
			}
			int num = 0;
			int num2 = 1;
			int num3 = 2;
			int num4 = 3;
			int num5 = 4;
			filter = Convert.ToUInt32(array[num], CultureInfo.InvariantCulture);
			string text2;
			if ((text2 = array[num2]) != null)
			{
				if (text2 == "WebTopNode")
				{
					nodeType = array[num2];
					webId = new Guid(array[num3]);
					return;
				}
				if (text2 == "WebNode")
				{
					nodeType = array[num2];
					webId = new Guid(array[num3]);
					return;
				}
				if (text2 == "ListNode")
				{
					nodeType = array[num2];
					webId = new Guid(array[num3]);
					listId = new Guid(array[num4]);
					folderId = new Guid(array[num5]);
					return;
				}
				if (text2 == "ListTopNode")
				{
					nodeType = array[num2];
					webId = new Guid(array[num3]);
					listId = new Guid(array[num4]);
					return;
				}
				if (text2 == "FolderNode")
				{
					nodeType = array[num2];
					folderId = new Guid(array[2]);
					return;
				}
			}
			throw new SPException(SPResource.GetString("HierarchyUnableToParseDataPath", new object[] { viewName }));
		}

		// Token: 0x170059AE RID: 22958
		// (get) Token: 0x06012799 RID: 75673 RVA: 0x00717429 File Offset: 0x00715629
		// (set) Token: 0x0601279A RID: 75674 RVA: 0x00717431 File Offset: 0x00715631
		internal string DataSourceControlName
		{
			get
			{
				return this.m_dsCtlName;
			}
			set
			{
				this.m_dsCtlName = value;
			}
		}

		// Token: 0x0601279B RID: 75675 RVA: 0x0071743C File Offset: 0x0071563C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override IHierarchicalEnumerable Select()
		{
			if (this.m_cachedResults != null)
			{
				return this.m_cachedResults;
			}
			SPHierarchyDataView.ExtractFieldsFromPath(this.m_name, out this.m_nodeType, out this.m_filter, out this.m_webId, out this.m_listId, out this.m_folderId);
			SPHierarchyNodeCollection sphierarchyNodeCollection = null;
			try
			{
				if (this.m_nodeType == "WebTopNode")
				{
					sphierarchyNodeCollection = this.GetNamespaceNodesForWebChildren(this.m_webId, this.m_filter, this.m_ds.ExpandFolderUrl);
				}
				else if (this.m_nodeType == "WebNode")
				{
					sphierarchyNodeCollection = this.GetNamespaceNodesForWebChildren(this.m_webId, this.m_filter, null);
				}
				else if (this.m_nodeType == "ListNode")
				{
					sphierarchyNodeCollection = this.GetNamespaceNodesForFolderChildren(this.m_folderId, this.m_filter);
				}
				else if (this.m_nodeType == "ListTopNode")
				{
					sphierarchyNodeCollection = this.GetNamespaceNodesForListAndChildren(this.m_webId, this.m_listId, this.m_filter);
				}
				else if (this.m_nodeType == "FolderNode")
				{
					sphierarchyNodeCollection = this.GetNamespaceNodesForFolderChildren(this.m_folderId, this.m_filter);
				}
				if (sphierarchyNodeCollection == null)
				{
					throw new ArgumentException();
				}
				foreach (object obj in sphierarchyNodeCollection)
				{
					SPHierarchyNode sphierarchyNode = (SPHierarchyNode)obj;
					sphierarchyNode.SetDataSourceCtlForNodeAndChildren(this.DataSourceControlName);
				}
				this.m_cachedResults = sphierarchyNodeCollection;
			}
			catch (SPQueryThrottledException ex)
			{
				ULS.SendTraceTag(17872269U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Query is throttled: {0}", new object[] { ex });
				return new SPHierarchyNodeCollection();
			}
			return sphierarchyNodeCollection;
		}

		// Token: 0x0601279C RID: 75676 RVA: 0x00717614 File Offset: 0x00715814
		internal SPHierarchyNodeCollection GetNamespaceNodesForWebChildren(Guid webId, uint filter, string expandFolder)
		{
			return this.GetNamespaceNodesForWebAndChildren(webId, filter, expandFolder, false);
		}

		// Token: 0x0601279D RID: 75677 RVA: 0x00717620 File Offset: 0x00715820
		internal SPHierarchyNodeCollection GetNamespaceNodesForWebAndChildren(Guid webId, uint filter, string expandFolder)
		{
			return this.GetNamespaceNodesForWebAndChildren(webId, filter, expandFolder, true);
		}

		// Token: 0x0601279E RID: 75678 RVA: 0x0071762C File Offset: 0x0071582C
		private SPHierarchyNodeCollection GetNamespaceNodesForWebAndChildren(Guid webId, uint filter, string expandFolder, bool bGetWeb)
		{
			uint num = (bGetWeb ? 1U : 0U);
			uint num2 = filter & 2U;
			uint num3 = filter & 4U;
			uint num4 = filter & 16U;
			string text = this.m_ds.Web.ServerRelativeUrl.TrimStart(new char[] { '/' });
			object obj;
			object obj2;
			object obj3;
			object obj4;
			uint num5;
			uint num6;
			uint num7;
			uint num8;
			this.m_ds.Web.Request.GetWebAndChildrenNSInfo(this.m_ds.Web.Url, this.m_ds.Web.Site.ID, webId, num | num2 | num4 | num3, expandFolder != null, expandFolder, (uint)text.Length, out obj, out obj2, out obj3, out obj4, out num5, out num6, out num7, out num8);
			object[,] array = (object[,])obj;
			object[,] array2 = (object[,])obj2;
			object[,] array3 = (object[,])obj3;
			object[,] array4 = (object[,])obj4;
			SPHierarchyNode sphierarchyNode = null;
			SPHierarchyNodeCollection sphierarchyNodeCollection = new SPHierarchyNodeCollection();
			if (bGetWeb)
			{
				if (num5 == 0U)
				{
					return sphierarchyNodeCollection;
				}
				sphierarchyNode = SPHierarchyDataView.GetWebNodeFromRow(this.m_ds, array, 0U, null, filter, true);
				sphierarchyNodeCollection.Add(sphierarchyNode);
			}
			for (uint num9 = 0U; num9 < num6; num9 += 1U)
			{
				SPHierarchyNode webNodeFromRow = SPHierarchyDataView.GetWebNodeFromRow(this.m_ds, array2, num9, sphierarchyNode, filter, false);
				if (bGetWeb)
				{
					sphierarchyNode.Children.Add(webNodeFromRow);
				}
				else
				{
					sphierarchyNodeCollection.Add(webNodeFromRow);
				}
			}
			SPHierarchyNode sphierarchyNode2 = null;
			for (uint num10 = 0U; num10 < num7; num10 += 1U)
			{
				SPHierarchyNode listNodeFromRow = SPHierarchyDataView.GetListNodeFromRow(this.m_ds, array3, num10, sphierarchyNode, filter, webId, false);
				if (sphierarchyNode2 == null && listNodeFromRow.IsContextListNode)
				{
					sphierarchyNode2 = listNodeFromRow;
				}
				if (bGetWeb)
				{
					sphierarchyNode.Children.Add(listNodeFromRow);
				}
				else
				{
					sphierarchyNodeCollection.Add(listNodeFromRow);
				}
			}
			if (sphierarchyNode2 != null)
			{
				SPHierarchyDataView.MakeHierarchyFromExpandedFolderRowset(this.m_ds, array4, num8, sphierarchyNode2.Children, filter);
				if (sphierarchyNode2.Children.Count != 0)
				{
					SPHierarchyDataView.CreateCachedViewsForNodes(this.m_ds, sphierarchyNode2.Children, sphierarchyNode2.Path);
				}
			}
			return sphierarchyNodeCollection;
		}

		// Token: 0x0601279F RID: 75679 RVA: 0x00717813 File Offset: 0x00715A13
		internal SPHierarchyNodeCollection GetNamespaceNodesForListAndChildren(Guid webId, Guid listId, uint filter)
		{
			return this.GetNamespaceNodesForListOrFolder(webId, listId, Guid.Empty, filter, true);
		}

		// Token: 0x060127A0 RID: 75680 RVA: 0x00717824 File Offset: 0x00715A24
		internal SPHierarchyNodeCollection GetNamespaceNodesForFolderChildren(Guid folderId, uint filter)
		{
			return this.GetNamespaceNodesForListOrFolder(Guid.Empty, Guid.Empty, folderId, filter, false);
		}

		// Token: 0x060127A1 RID: 75681 RVA: 0x0071783C File Offset: 0x00715A3C
		private SPHierarchyNodeCollection GetNamespaceNodesForListOrFolder(Guid webId, Guid listId, Guid folderId, uint filter, bool bGetList)
		{
			uint num = (bGetList ? 1U : 0U);
			uint num2 = ((0U < (filter & 8U)) ? 2U : 0U);
			object obj;
			object obj2;
			uint num3;
			uint num4;
			this.m_ds.Web.Request.GetListAndChildrenNSInfo(this.m_ds.Web.Url, this.m_ds.Web.Site.ID, webId, listId, folderId, num | num2, out obj, out obj2, out num3, out num4);
			object[,] array = (object[,])obj;
			object[,] array2 = (object[,])obj2;
			SPHierarchyNode sphierarchyNode = null;
			SPHierarchyNodeCollection sphierarchyNodeCollection = new SPHierarchyNodeCollection();
			if (bGetList)
			{
				if (num3 == 0U)
				{
					return new SPHierarchyNodeCollection();
				}
				sphierarchyNode = SPHierarchyDataView.GetListNodeFromRow(this.m_ds, array, 0U, null, filter, webId, true);
				sphierarchyNodeCollection.Add(sphierarchyNode);
			}
			for (uint num5 = 0U; num5 < num4; num5 += 1U)
			{
				SPHierarchyNode folderNodeFromRow = SPHierarchyDataView.GetFolderNodeFromRow(this.m_ds, array2, num5, sphierarchyNode, filter);
				if (bGetList)
				{
					sphierarchyNode.Children.Add(folderNodeFromRow);
				}
				else
				{
					sphierarchyNodeCollection.Add(folderNodeFromRow);
				}
			}
			return sphierarchyNodeCollection;
		}

		// Token: 0x060127A2 RID: 75682 RVA: 0x00717934 File Offset: 0x00715B34
		internal static void CacheViewsForPath(SPHierarchyDataSource ds, string expandFolder, string topQueryDataPath, uint filter)
		{
			SPWeb web = ds.Web;
			string text = web.ServerRelativeUrl.TrimStart(new char[] { '/' });
			object obj;
			uint num;
			try
			{
				web.Request.GetExpandedFolderNSPath(web.Url, web.Site.ID, web.ID, expandFolder, (uint)text.Length, out obj, out num);
			}
			catch (SPQueryThrottledException ex)
			{
				ULS.SendTraceTag(17872270U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Query is throttled: {0}", new object[] { ex });
				return;
			}
			object[,] array = (object[,])obj;
			SPHierarchyNodeCollection sphierarchyNodeCollection = new SPHierarchyNodeCollection();
			SPHierarchyDataView.MakeHierarchyFromExpandedFolderRowset(ds, array, num, sphierarchyNodeCollection, filter);
			SPHierarchyDataView.CreateCachedViewsForNodes(ds, sphierarchyNodeCollection, topQueryDataPath);
		}

		// Token: 0x060127A3 RID: 75683 RVA: 0x007179F4 File Offset: 0x00715BF4
		private static void MakeHierarchyFromExpandedFolderRowset(SPHierarchyDataSource ds, object[,] arrExpandedNodes, uint cExpandedNodes, SPHierarchyNodeCollection topNodes, uint filter)
		{
			Hashtable hashtable = new Hashtable();
			ArrayList arrayList = new ArrayList();
			for (uint num = 0U; num < cExpandedNodes; num += 1U)
			{
				SPHierarchyNode folderNodeFromRow = SPHierarchyDataView.GetFolderNodeFromRow(ds, arrExpandedNodes, num, null, filter);
				hashtable[folderNodeFromRow.ServerRelativeUrl] = folderNodeFromRow;
				arrayList.Add(folderNodeFromRow.ServerRelativeUrl);
			}
			foreach (object obj in arrayList)
			{
				string text = (string)obj;
				SPHierarchyNode sphierarchyNode = (SPHierarchyNode)hashtable[text];
				string text2 = "";
				int num2 = sphierarchyNode.ServerRelativeUrl.LastIndexOf('/');
				if (num2 != -1)
				{
					text2 = sphierarchyNode.ServerRelativeUrl.Substring(0, num2);
				}
				SPHierarchyNode sphierarchyNode2 = (SPHierarchyNode)hashtable[text2];
				if (sphierarchyNode2 != null)
				{
					sphierarchyNode2.Children.Add(sphierarchyNode);
					sphierarchyNode.SetParent(sphierarchyNode2);
				}
				else
				{
					topNodes.Add(sphierarchyNode);
				}
			}
		}

		// Token: 0x060127A4 RID: 75684 RVA: 0x00717B00 File Offset: 0x00715D00
		private static SPHierarchyNode GetWebNodeFromRow(SPHierarchyDataSource ds, object[,] arrWebs, uint idxRow, SPHierarchyNode parent, uint filter, bool childrenLoaded)
		{
			string text = (string)arrWebs[(int)((UIntPtr)0), (int)((UIntPtr)idxRow)];
			Guid guid = new Guid((byte[])arrWebs[(int)((UIntPtr)1), (int)((UIntPtr)idxRow)]);
			string text2 = (string)arrWebs[(int)((UIntPtr)2), (int)((UIntPtr)idxRow)];
			int num = (int)arrWebs[(int)((UIntPtr)3), (int)((UIntPtr)idxRow)];
			short num2 = (short)arrWebs[(int)((UIntPtr)4), (int)((UIntPtr)idxRow)];
			short num3 = (short)arrWebs[(int)((UIntPtr)5), (int)((UIntPtr)idxRow)];
			string text3 = (string)arrWebs[(int)((UIntPtr)6), (int)((UIntPtr)idxRow)];
			string text4 = (string)arrWebs[(int)((UIntPtr)7), (int)((UIntPtr)idxRow)];
			if (!string.IsNullOrEmpty(text4))
			{
				text = text4;
			}
			else if (!string.IsNullOrEmpty(text3) && !text3.Equals("_WebTitle", StringComparison.Ordinal))
			{
				string localizedString = SPUtility.GetLocalizedString(text3, "core", (uint)CultureInfo.CurrentUICulture.LCID);
				if (!string.IsNullOrEmpty(localizedString))
				{
					text = localizedString;
				}
			}
			return new SPHierarchyNode(parent, ds, Convert.ToString(filter, CultureInfo.InvariantCulture) + ":WebNode:" + guid.ToString(), text2, text, "WebNode", Guid.Empty, null, -1, -1, num, num2, num3, true, childrenLoaded);
		}

		// Token: 0x060127A5 RID: 75685 RVA: 0x00717C28 File Offset: 0x00715E28
		private static SPHierarchyNode GetListNodeFromRow(SPHierarchyDataSource ds, object[,] arrLists, uint idxRow, SPHierarchyNode parent, uint filter, Guid webId, bool childrenLoaded)
		{
			string text = (string)arrLists[(int)((UIntPtr)0), (int)((UIntPtr)idxRow)];
			Guid guid = new Guid((byte[])arrLists[(int)((UIntPtr)1), (int)((UIntPtr)idxRow)]);
			string text2 = (string)arrLists[(int)((UIntPtr)2), (int)((UIntPtr)idxRow)];
			Guid guid2 = new Guid((byte[])arrLists[(int)((UIntPtr)3), (int)((UIntPtr)idxRow)]);
			string text3 = (string)arrLists[(int)((UIntPtr)4), (int)((UIntPtr)idxRow)];
			int num = (int)arrLists[(int)((UIntPtr)5), (int)((UIntPtr)idxRow)];
			int num2 = (int)arrLists[(int)((UIntPtr)6), (int)((UIntPtr)idxRow)];
			bool flag = (int)arrLists[(int)((UIntPtr)7), (int)((UIntPtr)idxRow)] > 0;
			string text4 = (string)arrLists[(int)((UIntPtr)8), (int)((UIntPtr)idxRow)];
			string text5 = (string)arrLists[(int)((UIntPtr)9), (int)((UIntPtr)idxRow)];
			if (!string.IsNullOrEmpty(text5))
			{
				text = text5;
			}
			else if (!string.IsNullOrEmpty(text4) && !text4.Equals("_ListTitle", StringComparison.Ordinal))
			{
				string localizedString = SPUtility.GetLocalizedString(text4, "core", (uint)CultureInfo.CurrentUICulture.LCID);
				if (!string.IsNullOrEmpty(localizedString))
				{
					text = localizedString;
				}
			}
			string text6 = string.Concat(new string[]
			{
				Convert.ToString(filter, CultureInfo.InvariantCulture),
				":ListNode:",
				webId.ToString(),
				":",
				guid.ToString(),
				":",
				guid2.ToString()
			});
			return new SPHierarchyNode(parent, ds, text6, text2, text, "ListNode", guid, text3, num, num2, -1, -1, 0, flag, childrenLoaded);
		}

		// Token: 0x060127A6 RID: 75686 RVA: 0x00717DC8 File Offset: 0x00715FC8
		private static SPHierarchyNode GetFolderNodeFromRow(SPHierarchyDataSource ds, object[,] arrFolders, uint idxRow, SPHierarchyNode parent, uint filter)
		{
			string text = (string)arrFolders[(int)((UIntPtr)0), (int)((UIntPtr)idxRow)];
			Guid guid = new Guid((byte[])arrFolders[(int)((UIntPtr)1), (int)((UIntPtr)idxRow)]);
			string text2 = (string)arrFolders[(int)((UIntPtr)2), (int)((UIntPtr)idxRow)];
			bool flag = (int)arrFolders[(int)((UIntPtr)3), (int)((UIntPtr)idxRow)] > 0;
			Guid guid2 = new Guid((byte[])arrFolders[(int)((UIntPtr)4), (int)((UIntPtr)idxRow)]);
			return new SPHierarchyNode(parent, ds, Convert.ToString(filter, CultureInfo.InvariantCulture) + ":FolderNode:" + guid.ToString(), text2, text, "FolderNode", guid2, null, -1, -1, -1, -1, 0, flag, false);
		}

		// Token: 0x060127A7 RID: 75687 RVA: 0x00717E74 File Offset: 0x00716074
		private static void CreateCachedViewsForNodes(SPHierarchyDataSource ds, SPHierarchyNodeCollection nodes, string viewDataPath)
		{
			SPHierarchyDataView sphierarchyDataView = new SPHierarchyDataView(viewDataPath, ds, nodes);
			ds.AddCachedView(sphierarchyDataView);
			foreach (object obj in nodes)
			{
				SPHierarchyNode sphierarchyNode = (SPHierarchyNode)obj;
				if (sphierarchyNode.Children.Count > 0)
				{
					SPHierarchyDataView.CreateCachedViewsForNodes(ds, sphierarchyNode.Children, sphierarchyNode.Path);
				}
			}
		}

		// Token: 0x0400C2F0 RID: 49904
		internal const uint ShowWebChildren = 2U;

		// Token: 0x0400C2F1 RID: 49905
		internal const uint ShowListChildren = 4U;

		// Token: 0x0400C2F2 RID: 49906
		internal const uint ShowFolderChildren = 8U;

		// Token: 0x0400C2F3 RID: 49907
		internal const uint ShowDocLibChildren = 16U;

		// Token: 0x0400C2F4 RID: 49908
		private string m_name;

		// Token: 0x0400C2F5 RID: 49909
		private string m_nodeType;

		// Token: 0x0400C2F6 RID: 49910
		private string m_dsCtlName;

		// Token: 0x0400C2F7 RID: 49911
		private Guid m_webId;

		// Token: 0x0400C2F8 RID: 49912
		private Guid m_listId;

		// Token: 0x0400C2F9 RID: 49913
		private Guid m_folderId;

		// Token: 0x0400C2FA RID: 49914
		private SPHierarchyDataSource m_ds;

		// Token: 0x0400C2FB RID: 49915
		private SPHierarchyNodeCollection m_cachedResults;

		// Token: 0x0400C2FC RID: 49916
		private uint m_filter;
	}
}
