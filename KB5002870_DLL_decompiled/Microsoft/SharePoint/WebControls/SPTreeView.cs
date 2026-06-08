using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Designer(typeof(SPTreeViewDesigner))]
[ParseChildren(ChildrenAsProperties = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPTreeView : TreeView
{
	private bool m_useInternalBindings = true;

	private bool m_autoExpandSelectedNode;

	private string m_fixedRootFolderUrl;

	private string m_currentValuePath;

	public bool UseInternalDataBindings
	{
		get
		{
			return m_useInternalBindings;
		}
		set
		{
			m_useInternalBindings = value;
		}
	}

	public bool AutoExpandSelectedNode
	{
		get
		{
			return m_autoExpandSelectedNode;
		}
		set
		{
			m_autoExpandSelectedNode = value;
		}
	}

	public string ExpandImageUrlRtl
	{
		get
		{
			return ViewState["ExpandImageUrlRtl"] as string;
		}
		set
		{
			ViewState["ExpandImageUrlRtl"] = value;
		}
	}

	public string CollapseImageUrlRtl
	{
		get
		{
			return ViewState["CollapseImageUrlRtl"] as string;
		}
		set
		{
			ViewState["CollapseImageUrlRtl"] = value;
		}
	}

	private string FixedRootFolderUrl
	{
		get
		{
			if (m_fixedRootFolderUrl == null)
			{
				m_fixedRootFolderUrl = SPContext.Current.RootFolderUrl;
			}
			return m_fixedRootFolderUrl;
		}
	}

	public string SelectedNodePath
	{
		get
		{
			if (string.IsNullOrEmpty(m_currentValuePath))
			{
				m_currentValuePath = ValuePathFromRootFolderUrl(FixedRootFolderUrl);
			}
			return m_currentValuePath;
		}
		set
		{
			m_currentValuePath = value;
		}
	}

	private SPList ContextList
	{
		get
		{
			if (SPContext.Current != null)
			{
				return SPContext.Current.List;
			}
			return null;
		}
	}

	internal static bool TreeNodeWasClicked
	{
		get
		{
			HttpRequest request = SPContext.Current.HttpRequestContext.Request;
			string value = request.Params["_spTreeNodeClicked"];
			return !string.IsNullOrEmpty(value);
		}
	}

	private bool ShouldExpandPath
	{
		get
		{
			if (ContextList == null)
			{
				return !string.IsNullOrEmpty(SelectedNodePath);
			}
			return true;
		}
	}

	public SPTreeView()
	{
		base.ExpandImageToolTip = SPResource.GetString("TreeViewExpandNodeToolTip");
		base.CollapseImageToolTip = SPResource.GetString("TreeViewCollapseNodeToolTip");
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		AddInternalDataBinding();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (SPContext.Current != null && SPContext.Current.Web != null && !SPContext.Current.Web.DoesUserHavePermissions(SPBasePermissions.ViewPages))
		{
			Visible = false;
		}
	}

	internal void AddInternalDataBinding()
	{
		if (UseInternalDataBindings)
		{
			TreeNodeBinding treeNodeBinding = new TreeNodeBinding();
			treeNodeBinding.ImageUrlField = "ImageUrl";
			treeNodeBinding.ToolTipField = "Name";
			treeNodeBinding.ImageToolTipField = "Name";
			treeNodeBinding.PopulateOnDemand = true;
			treeNodeBinding.TextField = "EncodedName";
			treeNodeBinding.NavigateUrlField = "NavigateUrl";
			treeNodeBinding.ValueField = "Name";
			base.DataBindings.Add(treeNodeBinding);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		if (Page.IsPostBack)
		{
			base.PerformDataBinding();
			if (ShouldExpandPath)
			{
				ExpandToCurrentNode();
			}
			SelectAppropriateNode();
			if (!TreeNodeWasClicked)
			{
				RegisterScrollToCurrentNodeScript();
			}
		}
		SPWeb web = SPContext.Current.Web;
		int lCID = Thread.CurrentThread.CurrentUICulture.LCID;
		if (web != null && SPUtility.IsRightToLeft(web, (uint)lCID))
		{
			if (!string.IsNullOrEmpty(ExpandImageUrlRtl))
			{
				base.ExpandImageUrl = ExpandImageUrlRtl;
			}
			if (!string.IsNullOrEmpty(CollapseImageUrlRtl))
			{
				base.CollapseImageUrl = CollapseImageUrlRtl;
			}
		}
		base.OnPreRender(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void PerformDataBinding()
	{
		base.PerformDataBinding();
		if (ShouldExpandPath)
		{
			ExpandToCurrentNode();
			SelectAppropriateNode();
			RegisterScrollToCurrentNodeScript();
		}
	}

	private void ExpandToCurrentNode()
	{
		string selectedNodePath = SelectedNodePath;
		string[] array = selectedNodePath.Split(base.PathSeparator);
		string[] array2 = new string[array.Length - 1];
		if (array2.Length > 0)
		{
			array2[0] = array[0];
		}
		for (int i = 1; i < array.Length - 1; i++)
		{
			array2[i] = array2[i - 1] + base.PathSeparator + array[i];
		}
		if (Page.IsPostBack)
		{
			bool flag = false;
			for (int j = 0; j < array2.Length; j++)
			{
				string valuePath = array2[j];
				TreeNode treeNode = FindNode(valuePath);
				if (treeNode == null && !flag)
				{
					if (j < array2.Length - 1)
					{
						flag = true;
						CreatePathCacheInDataSource();
					}
					break;
				}
			}
		}
		string[] array3 = array2;
		foreach (string valuePath2 in array3)
		{
			TreeNode treeNode2 = FindNode(valuePath2);
			if (treeNode2 != null && (!treeNode2.Expanded.HasValue || treeNode2.Expanded == false))
			{
				treeNode2.Expand();
			}
		}
	}

	private void CreatePathCacheInDataSource()
	{
		SPHierarchyDataSource sPDataSource = GetSPDataSource();
		if (sPDataSource != null)
		{
			TreeNode treeNode = FindNode(ValuePathFromRootFolderUrl(ContextList.RootFolderUrl));
			if (treeNode != null)
			{
				sPDataSource.CreatePathCache(FixedRootFolderUrl.TrimStart('/'), treeNode.DataPath);
			}
		}
	}

	private SPHierarchyDataSource GetSPDataSource()
	{
		Control control = NamingContainer.FindControl(DataSourceID);
		if (control != null && control is SPHierarchyDataSourceControl)
		{
			return ((SPHierarchyDataSourceControl)control).DataSource;
		}
		return null;
	}

	private void SelectAppropriateNode()
	{
		string text = "/" + SPUtility.ContextLayoutsFolder + "/images/folder.gif";
		string text2 = "/" + SPUtility.ContextLayoutsFolder + "/images/openfold.gif";
		if (base.SelectedNode != null)
		{
			string imageUrl = base.SelectedNode.ImageUrl;
			if (!string.IsNullOrEmpty(imageUrl) && string.Compare(imageUrl, text2, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
			{
				base.SelectedNode.ImageUrl = text;
			}
			base.SelectedNode.Selected = false;
		}
		TreeNode treeNode = FindNode(SelectedNodePath);
		if (treeNode != null)
		{
			treeNode.Selected = true;
			string imageUrl = base.SelectedNode.ImageUrl;
			if (!string.IsNullOrEmpty(imageUrl) && string.Compare(imageUrl, text, StringComparison.OrdinalIgnoreCase) == 0)
			{
				base.SelectedNode.ImageUrl = text2;
			}
		}
		if (AutoExpandSelectedNode && base.SelectedNode != null && (!base.SelectedNode.Expanded.HasValue || base.SelectedNode.Expanded == false))
		{
			base.SelectedNode.Expand();
		}
	}

	private void RegisterScrollToCurrentNodeScript()
	{
		if (base.SelectedNode != null)
		{
			string text = "_spScroll" + ClientID + "ToCurrentNode";
			string dataPath = base.SelectedNode.DataPath;
			string str = ClientID + "_SelectedNode";
			if (!SPPageContentManager.IsClientScriptBlockRegistered(Page, text))
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("//<![CDATA[\n");
				stringBuilder.Append("function ");
				stringBuilder.Append(text);
				stringBuilder.Append("(){ ");
				stringBuilder.Append("ScrollToAnchorInInnerScrollPane('");
				stringBuilder.Append(SPEncode.ScriptEncode(Page.Form.ClientID));
				stringBuilder.Append("','");
				stringBuilder.Append(SPEncode.ScriptEncode(str));
				stringBuilder.Append("','");
				stringBuilder.Append(SPEncode.ScriptEncode(dataPath));
				stringBuilder.Append("');}");
				stringBuilder.Append("_spBodyOnLoadFunctionNames.push('");
				stringBuilder.Append(text);
				stringBuilder.Append("');\n");
				stringBuilder.Append("//]]>\n");
				SPPageContentManager.RegisterClientScriptBlock(Page, typeof(SPTreeView), text, stringBuilder.ToString());
			}
		}
	}

	private string ValuePathFromRootFolderUrl(string url)
	{
		if (ContextList != null && url != null && url.StartsWith(ContextList.RootFolderUrl))
		{
			ContextList.RootFolderUrl.Split('/');
			url = url.Substring(ContextList.RootFolderUrl.Length);
			url = ContextList.Title + url;
			return url;
		}
		return "";
	}
}
