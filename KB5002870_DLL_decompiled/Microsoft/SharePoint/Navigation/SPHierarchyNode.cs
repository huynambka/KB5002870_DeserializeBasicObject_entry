using System;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Navigation;

internal class SPHierarchyNode : IHierarchyData, ISPHierarchyData
{
	internal const string WebTopType = "WebTopNode";

	internal const string WebType = "WebNode";

	internal const string ListTopType = "ListTopNode";

	internal const string ListType = "ListNode";

	internal const string FolderType = "FolderNode";

	internal const string ItemType = "ItemNode";

	private SPHierarchyNode m_parent;

	private string m_path;

	private string m_name;

	private string m_url;

	private string m_type;

	private bool m_hasChildren;

	private string m_imageUrl;

	private int m_baseType;

	private int m_serverTemplate;

	private int m_webTemplate;

	private short m_webProvisionConfig;

	private short m_webMeetingCount;

	private Guid m_listId;

	private SPHierarchyNodeCollection m_children;

	private SPHierarchyDataSource m_ds;

	private string m_dsCtlName;

	private bool m_childrenLoaded;

	public SPHierarchyNodeCollection Children => m_children;

	public string Path => m_path;

	public string Type => m_type;

	public int ListServerTemplate => m_serverTemplate;

	public object Item => this;

	public string ServerRelativeUrl
	{
		get
		{
			string text = m_url;
			if (!text.StartsWith("/"))
			{
				text = "/" + text;
			}
			return text;
		}
	}

	public string Name => m_name;

	public string EncodedName => SPEncode.HtmlEncode(m_name);

	public string ImageUrl
	{
		get
		{
			if (m_imageUrl == null)
			{
				string text = "/" + SPUtility.ContextLayoutsFolder;
				switch (m_type)
				{
				case "FolderNode":
					m_imageUrl = text + "/images/folder.gif";
					break;
				case "WebNode":
				{
					string text2 = (string)SPUtility.MapWebToIcon(m_webTemplate, m_webProvisionConfig, m_webMeetingCount).First;
					m_imageUrl = text + "/images/" + text2;
					break;
				}
				case "ItemNode":
					m_imageUrl = text + "/images/icdoc.png";
					break;
				default:
					m_imageUrl = text + "/images/folder.gif";
					break;
				}
			}
			return m_imageUrl;
		}
	}

	internal string DataSourceControlName => m_dsCtlName;

	public bool IsContextListNode
	{
		get
		{
			SPContext current = SPContext.Current;
			SPList sPList = null;
			if (current == null)
			{
				return false;
			}
			sPList = current.List;
			if (sPList == null || m_listId == Guid.Empty)
			{
				return false;
			}
			return sPList.ID == m_listId;
		}
	}

	public string NavigateUrl
	{
		get
		{
			string text = "javascript:_spNavigateHierarchy(this,";
			text = text + "'" + DataSourceControlName + "','";
			text = text + Path + "','";
			text += SPHttpUtility.EcmaScriptStringLiteralEncode("/" + m_url);
			text += "',";
			text += ((m_ds.IsSingleListViewPage && IsContextListNode) ? "true" : "false");
			return text + ",'" + m_type + "')";
		}
	}

	public bool HasChildren
	{
		get
		{
			SPHierarchyDataView.ExtractFieldsFromPath(Path, out var _, out var filter, out var _, out var _, out var _);
			if (m_type == "ListNode" && ((filter & 8) == 0 || (!m_ds.IncludeDiscussionFolders && m_serverTemplate == 108)))
			{
				return false;
			}
			return m_hasChildren;
		}
		internal set
		{
			m_hasChildren = value;
		}
	}

	internal SPHierarchyNode(SPHierarchyNode parent, SPHierarchyDataSource ds, string path, string url, string name, string type, Guid listId, string imageUrl, int baseType, int serverTemplate, int webTemplate, short webProvisionConfig, short webMeetingCount, bool hasChildren, bool childrenLoaded)
	{
		m_parent = parent;
		m_ds = ds;
		m_path = path;
		m_url = url;
		m_name = name;
		m_type = type;
		m_listId = listId;
		m_imageUrl = imageUrl;
		m_baseType = baseType;
		m_serverTemplate = serverTemplate;
		m_webTemplate = webTemplate;
		m_webProvisionConfig = webProvisionConfig;
		m_webMeetingCount = webMeetingCount;
		m_hasChildren = hasChildren;
		m_childrenLoaded = childrenLoaded;
		m_children = new SPHierarchyNodeCollection();
	}

	public IHierarchicalEnumerable GetChildren()
	{
		if (!m_childrenLoaded)
		{
			PopulateChildren();
		}
		return m_children;
	}

	protected void PopulateChildren()
	{
		SPHierarchyDataView sPHierarchyDataView = (SPHierarchyDataView)m_ds.GetHierarchicalView(m_path);
		m_children = (SPHierarchyNodeCollection)sPHierarchyDataView.Select();
		m_childrenLoaded = true;
	}

	internal void SetDataSourceCtlForNodeAndChildren(string dsName)
	{
		m_dsCtlName = dsName;
		if (m_children == null)
		{
			return;
		}
		foreach (SPHierarchyNode child in m_children)
		{
			child.SetDataSourceCtlForNodeAndChildren(dsName);
		}
	}

	internal void SetParent(SPHierarchyNode parent)
	{
		m_parent = parent;
	}

	public IHierarchyData GetParent()
	{
		return m_parent;
	}
}
