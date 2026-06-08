using System;
using System.Collections;
using System.Globalization;
using System.Web.UI;

namespace Microsoft.SharePoint.Navigation;

internal class SPHierarchyDataSource : IHierarchicalDataSource
{
	private const string m_listString = "List";

	private const string m_webString = "Web";

	protected SPWeb m_web;

	protected string m_topNodeType = "WebTopNode";

	protected Guid m_rootListId = Guid.Empty;

	protected Guid m_rootWebId = Guid.Empty;

	protected string m_rootContextObject;

	protected SPWeb m_rootWeb;

	protected SPList m_rootList;

	protected bool m_showWebChildren = true;

	protected bool m_showDocLibChildren = true;

	protected bool m_showListChildren = true;

	protected bool m_showFolderChildren = true;

	protected bool m_discFold = true;

	protected bool m_bindData = true;

	protected uint m_filter;

	protected Hashtable m_cachedViews;

	protected string m_expandedFolderUrl;

	protected bool m_isSingleListViewPage;

	public SPWeb Web => m_web;

	public string ExpandFolderUrl
	{
		get
		{
			return m_expandedFolderUrl;
		}
		set
		{
			m_expandedFolderUrl = value;
		}
	}

	public uint Filter
	{
		get
		{
			return m_filter;
		}
		set
		{
			m_filter = value;
		}
	}

	public bool IncludeDiscussionFolders
	{
		get
		{
			return m_discFold;
		}
		set
		{
			m_discFold = value;
		}
	}

	internal bool IsSingleListViewPage
	{
		get
		{
			return m_isSingleListViewPage;
		}
		set
		{
			m_isSingleListViewPage = value;
		}
	}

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

	public SPHierarchyDataSource(SPWeb web, Guid rootWebId, Guid rootListId, string rootContextObject, uint filter)
	{
		m_web = web;
		m_filter = filter;
		m_cachedViews = new Hashtable();
		if (rootContextObject != null && rootContextObject.Length > 0)
		{
			m_rootContextObject = rootContextObject;
			if (rootListId != Guid.Empty || rootWebId != Guid.Empty)
			{
				throw new ArgumentException();
			}
			if (rootContextObject == "Web")
			{
				m_rootWeb = SPContext.Current.Web;
				m_rootWebId = m_rootWeb.ID;
				if (m_rootWeb == null)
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
				m_rootList = SPContext.Current.List;
				m_rootWebId = SPContext.Current.Web.ID;
				m_rootListId = m_rootList.ID;
				if (m_rootList == null)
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
			m_rootWebId = rootWebId;
			m_rootListId = rootListId;
		}
		if (m_rootListId != Guid.Empty)
		{
			m_topNodeType = "ListTopNode";
		}
		else
		{
			m_topNodeType = "WebTopNode";
		}
	}

	public HierarchicalDataSourceView GetHierarchicalView(string viewName)
	{
		SPHierarchyDataView sPHierarchyDataView = (SPHierarchyDataView)m_cachedViews[viewName];
		if (sPHierarchyDataView != null)
		{
			return sPHierarchyDataView;
		}
		if (viewName.Length == 0)
		{
			if (m_topNodeType == "WebTopNode")
			{
				viewName = Convert.ToString(m_filter, CultureInfo.InvariantCulture) + ":" + m_topNodeType + ":" + m_rootWebId.ToString();
			}
			else
			{
				if (!(m_topNodeType == "ListTopNode"))
				{
					throw new ArgumentException();
				}
				viewName = Convert.ToString(m_filter, CultureInfo.InvariantCulture) + ":" + m_topNodeType + ":" + m_rootWebId.ToString() + ":" + m_rootListId.ToString();
			}
		}
		sPHierarchyDataView = new SPHierarchyDataView(viewName, this);
		m_cachedViews[viewName] = sPHierarchyDataView;
		return sPHierarchyDataView;
	}

	public void AddCachedView(SPHierarchyDataView view)
	{
		m_cachedViews[view.Name] = view;
	}

	public void CreatePathCache(string expandFolder, string topQueryDataPath)
	{
		SPHierarchyDataView.CacheViewsForPath(this, expandFolder, topQueryDataPath, m_filter);
	}

	public void ResetViewCache()
	{
		m_cachedViews = new Hashtable();
	}
}
