using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[NonVisualControl]
[ParseChildren(ChildrenAsProperties = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPHierarchyDataSourceControl : HierarchicalDataSourceControl, IHierarchicalDataSource
{
	private SPWeb m_web;

	private bool m_webIsContextWeb;

	private Guid m_rootListId = Guid.Empty;

	private Guid m_rootWebId = Guid.Empty;

	private string m_rootContextObject;

	private uint m_filter = 30u;

	private bool m_discFold = true;

	private SPHierarchyDataSource m_ds;

	public SPWeb Web
	{
		get
		{
			return m_web;
		}
		set
		{
			if (value == null)
			{
				throw new SPException(SPResource.GetString("HierarchyControlNeedsSPWeb"));
			}
			m_web = value;
			SPWeb sPWeb = null;
			if (Context != null)
			{
				sPWeb = SPControl.GetContextWeb(Context);
			}
			if (sPWeb != null && value != null && sPWeb.ID == value.ID)
			{
				m_webIsContextWeb = true;
			}
			else
			{
				m_webIsContextWeb = false;
			}
		}
	}

	internal SPHierarchyDataSource DataSource
	{
		get
		{
			if (m_ds == null)
			{
				m_ds = new SPHierarchyDataSource(m_web, m_rootWebId, m_rootListId, m_rootContextObject, m_filter);
				m_ds.IncludeDiscussionFolders = m_discFold;
				SPWebPartManager sPWebPartManager = null;
				if (Page != null)
				{
					sPWebPartManager = (SPWebPartManager)WebPartManager.GetCurrentWebPartManager(Page);
				}
				if (sPWebPartManager != null && sPWebPartManager.WebParts != null && sPWebPartManager.WebParts.Count > 0)
				{
					int num = 0;
					foreach (object webPart in sPWebPartManager.WebParts)
					{
						if (webPart is ListViewWebPart || webPart is XsltListViewWebPart)
						{
							num++;
						}
					}
					if (num == 1)
					{
						m_ds.IsSingleListViewPage = true;
					}
				}
				if (SPContext.Current != null && SPContext.Current.List != null && (IncludeDiscussionFolders || SPContext.Current.List.BaseTemplate != SPListTemplateType.DiscussionBoard))
				{
					string rootFolderUrl = SPContext.Current.RootFolderUrl;
					if (!string.IsNullOrEmpty(rootFolderUrl))
					{
						rootFolderUrl = m_web.GetServerRelativeUrlFromUrl(rootFolderUrl);
						rootFolderUrl = rootFolderUrl.TrimStart('/');
						int num2 = rootFolderUrl.LastIndexOf('/');
						if (num2 != -1)
						{
							rootFolderUrl = rootFolderUrl.Substring(0, num2);
						}
						if (!string.IsNullOrEmpty(rootFolderUrl) && m_webIsContextWeb && m_web.ServerRelativeUrl.TrimStart('/').Length < rootFolderUrl.Length)
						{
							m_ds.ExpandFolderUrl = rootFolderUrl;
						}
					}
				}
			}
			return m_ds;
		}
	}

	public string RootWebId
	{
		get
		{
			return m_rootWebId.ToString();
		}
		set
		{
			m_rootWebId = new Guid(value);
		}
	}

	public string RootListId
	{
		get
		{
			return m_rootListId.ToString();
		}
		set
		{
			m_rootListId = new Guid(value);
		}
	}

	public string RootContextObject
	{
		get
		{
			return m_rootContextObject;
		}
		set
		{
			m_rootContextObject = value;
		}
	}

	public bool ShowWebChildren
	{
		get
		{
			return 0 < (m_filter & 2);
		}
		set
		{
			m_filter = (value ? (m_filter | 2) : (m_filter & 0xFFFFFFFDu));
		}
	}

	public bool ShowDocLibChildren
	{
		get
		{
			return 0 < (m_filter & 0x10);
		}
		set
		{
			m_filter = (value ? (m_filter | 0x10) : (m_filter & 0xFFFFFFEFu));
		}
	}

	public bool ShowListChildren
	{
		get
		{
			return 0 < (m_filter & 4);
		}
		set
		{
			m_filter = (value ? (m_filter | 4) : (m_filter & 0xFFFFFFFBu));
		}
	}

	public bool ShowFolderChildren
	{
		get
		{
			return 0 < (m_filter & 8);
		}
		set
		{
			m_filter = (value ? (m_filter | 8) : (m_filter & 0xFFFFFFF7u));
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

	private event EventHandler DataSourceChanged
	{
		add
		{
			DataSourceChanged += value;
		}
		remove
		{
			DataSourceChanged -= value;
		}
	}

	public SPHierarchyDataSourceControl()
	{
		if (Context == null)
		{
			throw new SPException(SPResource.GetString("HierarchyControlNeedsSPWeb"));
		}
		m_web = SPControl.GetContextWeb(Context);
		m_webIsContextWeb = true;
	}

	public SPHierarchyDataSourceControl(SPWeb web)
	{
		Web = web;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		string key = "_spNavigateHierarchy";
		if (!SPPageContentManager.IsClientScriptBlockRegistered(Page, typeof(SPHierarchyDataSourceControl), key))
		{
			string empty = string.Empty;
			empty = ((!m_webIsContextWeb) ? m_web.Url : m_web.GetServerRelativeUrlFromUrl(SPUtility.GetPageUrlPath(HttpContext.Current)));
			string script = "\r\nfunction _spNavigateHierarchy(nodeDiv, dataSourceId, dataPath, url, listInContext, type) {\r\n\r\n    CoreInvoke('ProcessDefaultNavigateHierarchy', nodeDiv, dataSourceId, dataPath, url, listInContext, type, document.forms." + Page.Form.ClientID + ", \"" + SPEncode.ScriptEncode(ConstructSamePageQueryString()) + "\", \"" + SPEncode.ScriptEncode(empty) + "\");\r\n\r\n}\r\n";
			SPPageContentManager.RegisterClientScriptBlock(Page, typeof(SPHierarchyDataSourceControl), key, script);
		}
		base.OnLoad(e);
	}

	private string ConstructSamePageQueryString()
	{
		HttpRequest request = HttpContext.Current.Request;
		string value = SPRequestParameterUtility.GetValue<string>(request, "View");
		string value2 = SPRequestParameterUtility.GetValue<string>(request, "Filter");
		string value3 = SPRequestParameterUtility.GetValue<string>(request, "ShowInGrid");
		string value4 = SPRequestParameterUtility.GetValue<string>(request, "FilterValue");
		string value5 = SPRequestParameterUtility.GetValue<string>(request, "FilterField");
		string value6 = SPRequestParameterUtility.GetValue<string>(request, "SortField");
		string value7 = SPRequestParameterUtility.GetValue<string>(request, "SortDir");
		string text = "";
		if (value != null)
		{
			text = text + "&View=" + SPHttpUtility.UrlKeyValueEncode(value);
		}
		if (value2 != null)
		{
			text = text + "&Filter=" + SPHttpUtility.UrlKeyValueEncode(value2);
		}
		if (value3 != null)
		{
			text = text + "&ShowInGrid=" + SPHttpUtility.UrlKeyValueEncode(value3);
		}
		if (value5 != null)
		{
			text = text + "&FilterField=" + SPHttpUtility.UrlKeyValueEncode(value5);
		}
		if (value4 != null)
		{
			text = text + "&FilterValue=" + SPHttpUtility.UrlKeyValueEncode(value4);
		}
		if (value6 != null)
		{
			text = text + "&SortField=" + SPHttpUtility.UrlKeyValueEncode(value6);
		}
		if (value7 != null)
		{
			text = text + "&SortDir=" + SPHttpUtility.UrlKeyValueEncode(value7);
		}
		return text;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override HierarchicalDataSourceView GetHierarchicalView(string viewName)
	{
		DataSource.Filter = m_filter;
		SPHierarchyDataView sPHierarchyDataView = (SPHierarchyDataView)DataSource.GetHierarchicalView(viewName);
		sPHierarchyDataView.DataSourceControlName = ID;
		return sPHierarchyDataView;
	}

	public HierarchicalDataSourceView GetHierarchicalViewPublic(string viewName)
	{
		return GetHierarchicalView(viewName);
	}
}
