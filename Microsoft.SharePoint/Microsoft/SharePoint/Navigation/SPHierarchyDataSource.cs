using System;
using System.Collections;
using System.Globalization;
using System.Web.UI;

namespace Microsoft.SharePoint.Navigation
{
	// Token: 0x02001D2B RID: 7467
	internal class SPHierarchyDataSource : IHierarchicalDataSource
	{
		// Token: 0x06012785 RID: 75653 RVA: 0x00716F0C File Offset: 0x0071510C
		public SPHierarchyDataSource(SPWeb web, Guid rootWebId, Guid rootListId, string rootContextObject, uint filter)
		{
			this.m_web = web;
			this.m_filter = filter;
			this.m_cachedViews = new Hashtable();
			if (rootContextObject != null && rootContextObject.Length > 0)
			{
				this.m_rootContextObject = rootContextObject;
				if (rootListId != Guid.Empty || rootWebId != Guid.Empty)
				{
					throw new ArgumentException();
				}
				if (rootContextObject == "Web")
				{
					this.m_rootWeb = SPContext.Current.Web;
					this.m_rootWebId = this.m_rootWeb.ID;
					if (this.m_rootWeb == null)
					{
						throw new ArgumentException();
					}
				}
				else
				{
					if (!(rootContextObject == "List"))
					{
						throw new ArgumentException();
					}
					this.m_rootList = SPContext.Current.List;
					this.m_rootWebId = SPContext.Current.Web.ID;
					this.m_rootListId = this.m_rootList.ID;
					if (this.m_rootList == null)
					{
						throw new ArgumentException();
					}
				}
			}
			else
			{
				if (rootWebId == Guid.Empty)
				{
					throw new ArgumentException();
				}
				this.m_rootWebId = rootWebId;
				this.m_rootListId = rootListId;
			}
			if (this.m_rootListId != Guid.Empty)
			{
				this.m_topNodeType = "ListTopNode";
				return;
			}
			this.m_topNodeType = "WebTopNode";
		}

		// Token: 0x06012786 RID: 75654 RVA: 0x007170A0 File Offset: 0x007152A0
		public HierarchicalDataSourceView GetHierarchicalView(string viewName)
		{
			SPHierarchyDataView sphierarchyDataView = (SPHierarchyDataView)this.m_cachedViews[viewName];
			if (sphierarchyDataView != null)
			{
				return sphierarchyDataView;
			}
			if (viewName.Length == 0)
			{
				if (this.m_topNodeType == "WebTopNode")
				{
					viewName = string.Concat(new string[]
					{
						Convert.ToString(this.m_filter, CultureInfo.InvariantCulture),
						":",
						this.m_topNodeType,
						":",
						this.m_rootWebId.ToString()
					});
				}
				else
				{
					if (!(this.m_topNodeType == "ListTopNode"))
					{
						throw new ArgumentException();
					}
					viewName = string.Concat(new string[]
					{
						Convert.ToString(this.m_filter, CultureInfo.InvariantCulture),
						":",
						this.m_topNodeType,
						":",
						this.m_rootWebId.ToString(),
						":",
						this.m_rootListId.ToString()
					});
				}
			}
			sphierarchyDataView = new SPHierarchyDataView(viewName, this);
			this.m_cachedViews[viewName] = sphierarchyDataView;
			return sphierarchyDataView;
		}

		// Token: 0x170059A8 RID: 22952
		// (get) Token: 0x06012787 RID: 75655 RVA: 0x007171D0 File Offset: 0x007153D0
		public SPWeb Web
		{
			get
			{
				return this.m_web;
			}
		}

		// Token: 0x170059A9 RID: 22953
		// (get) Token: 0x06012788 RID: 75656 RVA: 0x007171D8 File Offset: 0x007153D8
		// (set) Token: 0x06012789 RID: 75657 RVA: 0x007171E0 File Offset: 0x007153E0
		public string ExpandFolderUrl
		{
			get
			{
				return this.m_expandedFolderUrl;
			}
			set
			{
				this.m_expandedFolderUrl = value;
			}
		}

		// Token: 0x0601278A RID: 75658 RVA: 0x007171E9 File Offset: 0x007153E9
		public void AddCachedView(SPHierarchyDataView view)
		{
			this.m_cachedViews[view.Name] = view;
		}

		// Token: 0x0601278B RID: 75659 RVA: 0x007171FD File Offset: 0x007153FD
		public void CreatePathCache(string expandFolder, string topQueryDataPath)
		{
			SPHierarchyDataView.CacheViewsForPath(this, expandFolder, topQueryDataPath, this.m_filter);
		}

		// Token: 0x0601278C RID: 75660 RVA: 0x0071720D File Offset: 0x0071540D
		public void ResetViewCache()
		{
			this.m_cachedViews = new Hashtable();
		}

		// Token: 0x170059AA RID: 22954
		// (get) Token: 0x0601278D RID: 75661 RVA: 0x0071721A File Offset: 0x0071541A
		// (set) Token: 0x0601278E RID: 75662 RVA: 0x00717222 File Offset: 0x00715422
		public uint Filter
		{
			get
			{
				return this.m_filter;
			}
			set
			{
				this.m_filter = value;
			}
		}

		// Token: 0x170059AB RID: 22955
		// (get) Token: 0x0601278F RID: 75663 RVA: 0x0071722B File Offset: 0x0071542B
		// (set) Token: 0x06012790 RID: 75664 RVA: 0x00717233 File Offset: 0x00715433
		public bool IncludeDiscussionFolders
		{
			get
			{
				return this.m_discFold;
			}
			set
			{
				this.m_discFold = value;
			}
		}

		// Token: 0x170059AC RID: 22956
		// (get) Token: 0x06012791 RID: 75665 RVA: 0x0071723C File Offset: 0x0071543C
		// (set) Token: 0x06012792 RID: 75666 RVA: 0x00717244 File Offset: 0x00715444
		internal bool IsSingleListViewPage
		{
			get
			{
				return this.m_isSingleListViewPage;
			}
			set
			{
				this.m_isSingleListViewPage = value;
			}
		}

		// Token: 0x1400004C RID: 76
		// (add) Token: 0x06012793 RID: 75667 RVA: 0x0071724D File Offset: 0x0071544D
		// (remove) Token: 0x06012794 RID: 75668 RVA: 0x00717256 File Offset: 0x00715456
		event EventHandler IHierarchicalDataSource.DataSourceChanged
		{
			add
			{
				((IHierarchicalDataSource)this).DataSourceChanged += value;
			}
			remove
			{
				((IHierarchicalDataSource)this).DataSourceChanged -= value;
			}
		}

		// Token: 0x0400C2DD RID: 49885
		private const string m_listString = "List";

		// Token: 0x0400C2DE RID: 49886
		private const string m_webString = "Web";

		// Token: 0x0400C2DF RID: 49887
		protected SPWeb m_web;

		// Token: 0x0400C2E0 RID: 49888
		protected string m_topNodeType = "WebTopNode";

		// Token: 0x0400C2E1 RID: 49889
		protected Guid m_rootListId = Guid.Empty;

		// Token: 0x0400C2E2 RID: 49890
		protected Guid m_rootWebId = Guid.Empty;

		// Token: 0x0400C2E3 RID: 49891
		protected string m_rootContextObject;

		// Token: 0x0400C2E4 RID: 49892
		protected SPWeb m_rootWeb;

		// Token: 0x0400C2E5 RID: 49893
		protected SPList m_rootList;

		// Token: 0x0400C2E6 RID: 49894
		protected bool m_showWebChildren = true;

		// Token: 0x0400C2E7 RID: 49895
		protected bool m_showDocLibChildren = true;

		// Token: 0x0400C2E8 RID: 49896
		protected bool m_showListChildren = true;

		// Token: 0x0400C2E9 RID: 49897
		protected bool m_showFolderChildren = true;

		// Token: 0x0400C2EA RID: 49898
		protected bool m_discFold = true;

		// Token: 0x0400C2EB RID: 49899
		protected bool m_bindData = true;

		// Token: 0x0400C2EC RID: 49900
		protected uint m_filter;

		// Token: 0x0400C2ED RID: 49901
		protected Hashtable m_cachedViews;

		// Token: 0x0400C2EE RID: 49902
		protected string m_expandedFolderUrl;

		// Token: 0x0400C2EF RID: 49903
		protected bool m_isSingleListViewPage;
	}
}
