using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public abstract class EcbEnabledTreeView : TreeView, IDisposable
{
	private const bool DefaultShowHiddenLists = false;

	private const string KeyShl = "KeyShl";

	private const bool DefaultShowMasterPageGallery = true;

	private const string KeyShMpg = "KeyShMpg";

	private const bool DefaultShowWebLists = true;

	private const string KeySwl = "KeySwl";

	private const bool DefaultShowWebFolders = false;

	private const string KeySwf = "KeySwf";

	private const bool DefaultShowListFolders = true;

	private const string KeySlf = "KeySlf";

	private const string KeyCheckForChildren = "SmtCheckForChildren";

	private const bool DefaultCheck = false;

	private const string KeyRootWeb = "KeyRtWb";

	private const string KeySite = "KeySit";

	private SPWeb rootWeb;

	private SPSite site;

	private string postbackEventHandlerId = string.Empty;

	private bool drawEcbMenus = true;

	private bool selectRootNodeOnInitialization;

	private int scalabilityTrimmingThreshold = 10000;

	private bool isDisposed;

	private bool siteNeedsDisposal;

	private Control ecbNamingContainer;

	private bool scopeToWeb;

	public string PostBackEventHandlerId
	{
		get
		{
			return postbackEventHandlerId;
		}
		set
		{
			postbackEventHandlerId = value;
		}
	}

	public bool ShowHiddenLists
	{
		get
		{
			if (ViewState["KeyShl"] == null)
			{
				ViewState["KeyShl"] = false;
			}
			return (bool)ViewState["KeyShl"];
		}
		set
		{
			ViewState["KeyShl"] = value;
		}
	}

	public bool ShowMasterPageGallery
	{
		get
		{
			if (ViewState["KeyShMpg"] == null)
			{
				ViewState["KeyShMpg"] = true;
			}
			return (bool)ViewState["KeyShMpg"];
		}
		set
		{
			ViewState["KeyShMpg"] = value;
		}
	}

	public bool ShowWebLists
	{
		get
		{
			if (ViewState["KeySwl"] == null)
			{
				ViewState["KeySwl"] = true;
			}
			return (bool)ViewState["KeySwl"];
		}
		set
		{
			ViewState["KeySwl"] = value;
		}
	}

	public bool ShowWebFolders
	{
		get
		{
			if (ViewState["KeySwf"] == null)
			{
				ViewState["KeySwf"] = false;
			}
			return (bool)ViewState["KeySwf"];
		}
		set
		{
			ViewState["KeySwf"] = value;
		}
	}

	public bool ShowListFolders
	{
		get
		{
			if (ViewState["KeySlf"] == null)
			{
				ViewState["KeySlf"] = true;
			}
			return (bool)ViewState["KeySlf"];
		}
		set
		{
			ViewState["KeySlf"] = value;
		}
	}

	public bool DrawEcbMenus
	{
		get
		{
			return drawEcbMenus;
		}
		set
		{
			drawEcbMenus = value;
		}
	}

	public bool CheckForChildren
	{
		get
		{
			if (ViewState["SmtCheckForChildren"] == null)
			{
				ViewState["SmtCheckForChildren"] = false;
			}
			return (bool)ViewState["SmtCheckForChildren"];
		}
		set
		{
			ViewState["SmtCheckForChildren"] = value;
		}
	}

	public SPWeb RootWeb
	{
		get
		{
			if (rootWeb == null)
			{
				if (ViewState["KeyRtWb"] == null)
				{
					if (SPSite.ID.Equals(SPContext.Current.Site.ID))
					{
						rootWeb = SPContext.Current.Web;
					}
					else
					{
						rootWeb = SPSite.RootWeb;
					}
				}
				else
				{
					rootWeb = SPSite.OpenWeb(new Guid(ViewState["KeyRtWb"].ToString()));
				}
				site = rootWeb.Site;
			}
			return rootWeb;
		}
		set
		{
			if (value == null || value == null)
			{
				throw new ArgumentException(Resources.GetString("SmtValueIsNotWeb"));
			}
			SPSite = value.Site;
			rootWeb = value;
			ViewState["KeyRtWb"] = rootWeb.ID;
		}
	}

	public bool SelectRootNodeOnInitialization
	{
		get
		{
			return selectRootNodeOnInitialization;
		}
		set
		{
			selectRootNodeOnInitialization = value;
		}
	}

	public int ScalabilityTrimmingThreshold
	{
		get
		{
			return scalabilityTrimmingThreshold;
		}
		set
		{
			scalabilityTrimmingThreshold = value;
		}
	}

	internal SPSite SPSite
	{
		get
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Expected O, but got Unknown
			if (site == null)
			{
				site = SPControl.GetContextSite(HttpContext.Current);
				if (ViewState["KeySit"] != null)
				{
					Guid guid = new Guid(ViewState["KeySit"].ToString());
					if (!site.ID.Equals(guid))
					{
						site = new SPSite(guid);
						siteNeedsDisposal = true;
					}
				}
			}
			return site;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!value.ID.Equals(SPContext.Current.Site.ID))
			{
				site = value;
				siteNeedsDisposal = true;
				ViewState["KeySit"] = site.ID;
				rootWeb = null;
				ViewState["KeyRtWb"] = null;
			}
		}
	}

	internal Control EcbNamingContainer
	{
		get
		{
			return ecbNamingContainer;
		}
		set
		{
			ecbNamingContainer = value;
		}
	}

	internal bool ScopeToWeb
	{
		get
		{
			return scopeToWeb;
		}
		set
		{
			scopeToWeb = value;
		}
	}

	protected EcbEnabledTreeView()
	{
		ULS.Initialize();
	}

	~EcbEnabledTreeView()
	{
		dispose(isDisposing: false);
	}

	public override void Dispose()
	{
		dispose(isDisposing: true);
		base.Dispose();
		GC.SuppressFinalize(this);
	}

	private void dispose(bool isDisposing)
	{
		if (!isDisposed)
		{
			if (isDisposing && site != null && siteNeedsDisposal)
			{
				site.Close();
				siteNeedsDisposal = false;
			}
			site = null;
			rootWeb = null;
			isDisposed = true;
		}
	}

	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!Page.IsPostBack)
		{
			if (SPSite == null)
			{
				SPSite = SPContext.GetContext(HttpContext.Current).Site;
			}
			TreeNode rootNode = InitialLoadCreateRootNode();
			if (SelectRootNodeOnInitialization)
			{
				initialLoadMakeDefaultSelection(rootNode);
			}
		}
	}

	protected override void OnUnload(EventArgs e)
	{
		base.OnUnload(e);
		if (rootWeb != null && !rootWeb.ID.Equals(SPContext.Current.Site.RootWeb.ID))
		{
			rootWeb.Close();
		}
		if (site != null && !site.ID.Equals(SPContext.Current.Site.ID))
		{
			site.Close();
		}
	}

	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	protected override void OnTreeNodePopulate(TreeNodeEventArgs e)
	{
		ULS.SendTraceTag(846674228u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SmTreeView.OnTreeNodePopulate - begin");
		TreeNode node = e.Node;
		ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(SPSite, node.Value);
		switch (objectSerializer.Type)
		{
		case "SPWeb":
		case "Area":
			populateWeb(node);
			break;
		case "SPList":
			populateList(node);
			break;
		case "SPFolder":
			populateFolder(node);
			break;
		}
		base.OnTreeNodePopulate(e);
		ULS.SendTraceTag(846674229u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SmTreeView.OnTreeNodePopulate - end");
	}

	protected virtual TreeNode GetNodeForInitialSelection(TreeNode rootNode, ref bool expand)
	{
		expand = false;
		return null;
	}

	protected virtual TreeNode InitialLoadCreateRootNode()
	{
		SPWeb web = RootWeb;
		ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(web);
		PublishingWeb area = objectSerializer.Area;
		EcbEnabledTreeNode ecbEnabledTreeNode = ((area == null) ? CreateNode(web, null) : CreateNode(area, null));
		ecbEnabledTreeNode.PopulateOnDemand = true;
		base.Nodes.Add(ecbEnabledTreeNode);
		return ecbEnabledTreeNode;
	}

	internal abstract EcbEnabledTreeNode CreateNode(PublishingWeb area, EcbEnabledTreeNode parent);

	internal abstract EcbEnabledTreeNode CreateNode(SPWeb web, EcbEnabledTreeNode parent);

	internal abstract EcbEnabledTreeNode CreateNode(SPList list, EcbEnabledTreeNode parent);

	internal abstract EcbEnabledTreeNode CreateNode(SPFolder folder, EcbEnabledTreeNode parent);

	internal void RefreshTreeNode(string smtObjectId)
	{
		ULS.SendTraceTag(895841644u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SMTreeView: Refresh tree node.");
		TreeNode treeNode = TraverseToTreeNode(smtObjectId);
		if (treeNode != null)
		{
			RefreshTreeNode(treeNode);
		}
	}

	internal void RefreshTreeNode(TreeNode treeNode)
	{
		bool? expanded = treeNode.Expanded;
		treeNode.ChildNodes.Clear();
		if (expanded == true)
		{
			ExpandTreeNode(treeNode);
			return;
		}
		treeNode.Expanded = false;
		treeNode.PopulateOnDemand = true;
	}

	internal void ExpandTreeNode(TreeNode treeNode)
	{
		if (treeNode != null)
		{
			if (treeNode.ChildNodes.Count <= 0)
			{
				OnTreeNodePopulate(new TreeNodeEventArgs(treeNode));
			}
			treeNode.Expand();
			treeNode.Expanded = true;
			treeNode.PopulateOnDemand = false;
		}
	}

	internal TreeNode TraverseToTreeNode(string targetSmtObjectId)
	{
		if (string.IsNullOrEmpty(targetSmtObjectId))
		{
			return null;
		}
		return TraverseToTreeNode(base.Nodes[0], targetSmtObjectId);
	}

	internal TreeNode TraverseToTreeNode(TreeNode currentTreeNode, string targetSmtObjectId)
	{
		if (currentTreeNode.Value == targetSmtObjectId)
		{
			return currentTreeNode;
		}
		ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(SPSite, currentTreeNode.Value);
		ObjectSerializer objectSerializer2 = ObjectSerializer.GetObjectSerializer(SPSite, targetSmtObjectId);
		switch (objectSerializer.Type)
		{
		case "SPWeb":
		case "Area":
		{
			string text3 = ((objectSerializer.Web != null) ? objectSerializer.Web.ServerRelativeUrl : null);
			string text4 = ((objectSerializer2.Web != null) ? objectSerializer2.Web.ServerRelativeUrl : null);
			if (text3 == null || text4 == null || text4.IndexOf(text3, StringComparison.Ordinal) != 0 || text4.Length < text3.Length)
			{
				return null;
			}
			break;
		}
		case "SPList":
			if (objectSerializer2.Type == "SPList")
			{
				return null;
			}
			break;
		case "SPFolder":
		{
			string text = ((objectSerializer.Folder != null) ? objectSerializer.Folder.ServerRelativeUrl : null);
			string text2 = ((objectSerializer2.Folder != null) ? objectSerializer2.Folder.ServerRelativeUrl : null);
			if (text == null || text2 == null || text2.IndexOf(text, StringComparison.Ordinal) != 0 || text2.Length < text.Length)
			{
				return null;
			}
			break;
		}
		case "SmtObjectTypeUnknown":
			return null;
		}
		ExpandTreeNode(currentTreeNode);
		TreeNode treeNode = null;
		for (int i = 0; i < currentTreeNode.ChildNodes.Count; i = checked(i + 1))
		{
			treeNode = TraverseToTreeNode(currentTreeNode.ChildNodes[i], targetSmtObjectId);
			if (treeNode != null)
			{
				return treeNode;
			}
		}
		currentTreeNode.Collapse();
		return null;
	}

	internal TreeNode TraverseToTreeNodeEx(TreeNode currentTreeNode, string targetSmtObjectId)
	{
		if (currentTreeNode.Value == targetSmtObjectId)
		{
			return currentTreeNode;
		}
		ExpandTreeNode(currentTreeNode);
		TreeNode treeNode = null;
		for (int i = 0; i < currentTreeNode.ChildNodes.Count; i = checked(i + 1))
		{
			treeNode = TraverseToTreeNodeEx(currentTreeNode.ChildNodes[i], targetSmtObjectId);
			if (treeNode != null)
			{
				return treeNode;
			}
		}
		currentTreeNode.Collapse();
		return null;
	}

	private void initialLoadMakeDefaultSelection(TreeNode rootNode)
	{
		bool expand = false;
		TreeNode nodeForInitialSelection = GetNodeForInitialSelection(rootNode, ref expand);
		if (nodeForInitialSelection != null)
		{
			nodeForInitialSelection.Select();
			if (expand)
			{
				ExpandTreeNode(nodeForInitialSelection);
			}
		}
		else
		{
			rootNode.Select();
		}
		OnSelectedNodeChanged(new EventArgs());
	}

	private bool hasChildrenForDisplay(SPList list)
	{
		if (list == null)
		{
			return false;
		}
		if (ShowListFolders)
		{
			return SPFolderHierarchy.ListHasFolders(list);
		}
		return false;
	}

	private bool hasChildrenForDisplay(SPFolder folder, SPFolderHierarchy listFolders)
	{
		if (folder == null || !ShowListFolders)
		{
			return false;
		}
		if (listFolders == null)
		{
			return true;
		}
		SPFolderHierarchy subFolders = listFolders.GetSubFolders(folder.ServerRelativeUrl, recursive: false);
		return subFolders.Count > 0;
	}

	private bool showHiddenListAsMasterPageGallery(SPList list)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		if (ShowMasterPageGallery && (int)list.BaseTemplate == 116)
		{
			return list.ParentWeb.IsRootWeb;
		}
		return false;
	}

	private void populateWeb(TreeNode parentNode)
	{
		//IL_016f: Expected O, but got Unknown
		EcbEnabledTreeNode parent = (EcbEnabledTreeNode)parentNode;
		string value = parentNode.Value;
		ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(SPSite, value);
		SPWeb web = objectSerializer.Web;
		checked
		{
			if (!ScopeToWeb)
			{
				SPWebCollection subwebsForCurrentUser = web.GetSubwebsForCurrentUser();
				if (subwebsForCurrentUser == null)
				{
					parentNode.Expanded = true;
					return;
				}
				for (int i = 0; i < ((SPBaseCollection)subwebsForCurrentUser).Count; i++)
				{
					if (!subwebsForCurrentUser[i].IsAppWeb)
					{
						PublishingWeb area = ObjectSerializer.GetObjectSerializer(subwebsForCurrentUser[i]).Area;
						EcbEnabledTreeNode ecbEnabledTreeNode = ((area == null) ? CreateNode(subwebsForCurrentUser[i], parent) : CreateNode(area, parent));
						ecbEnabledTreeNode.PopulateOnDemand = true;
						ecbEnabledTreeNode.Expanded = false;
						parentNode.ChildNodes.Add(ecbEnabledTreeNode);
					}
				}
			}
			if (ShowWebLists)
			{
				SPListCollection lists = web.Lists;
				bool listsForCurrentUser = lists.ListsForCurrentUser;
				lists.ListsForCurrentUser = true;
				for (int j = 0; j < ((SPBaseCollection)lists).Count; j++)
				{
					try
					{
						if (!lists[j].Hidden || ShowHiddenLists || showHiddenListAsMasterPageGallery(lists[j]))
						{
							EcbEnabledTreeNode ecbEnabledTreeNode = CreateNode(lists[j], parent);
							ecbEnabledTreeNode.PopulateOnDemand = true;
							ecbEnabledTreeNode.Expanded = CheckForChildren && !hasChildrenForDisplay(lists[j]);
							parentNode.ChildNodes.Add(ecbEnabledTreeNode);
						}
					}
					catch (SPException ex)
					{
						SPException ex2 = ex;
						ULS.SendTraceTag(947467107u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "ECBEnabledTreeView.populateWeb -  '{0}' encountered exception on list #{1}:\n'{2}'", web.ServerRelativeUrl, Convert.ToString(j, CultureInfo.InvariantCulture), ((Exception)(object)ex2).Message);
					}
				}
				lists.ListsForCurrentUser = listsForCurrentUser;
			}
			if (ShowWebFolders)
			{
				SPFolderCollection folders = web.Folders;
				for (int k = 0; k < ((SPBaseCollection)folders).Count; k++)
				{
					EcbEnabledTreeNode ecbEnabledTreeNode = CreateNode(folders[k], parent);
					ecbEnabledTreeNode.PopulateOnDemand = true;
					ecbEnabledTreeNode.Expanded = CheckForChildren && hasChildrenForDisplay(folders[k], null);
					parentNode.ChildNodes.Add(ecbEnabledTreeNode);
				}
			}
		}
	}

	private void populateList(TreeNode parentNode)
	{
		//IL_00d8: Expected O, but got Unknown
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Invalid comparison between Unknown and I4
		string value = parentNode.Value;
		ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(SPSite, value);
		SPList list = objectSerializer.List;
		if (!ShowListFolders || (!list.EnableFolderCreation && (int)list.BaseType != 1))
		{
			return;
		}
		try
		{
			SPFolderHierarchy sPFolderHierarchy = new SPFolderHierarchy(list);
			SPFolderHierarchy subFolders = sPFolderHierarchy.GetSubFolders(list.RootFolder.ServerRelativeUrl);
			foreach (SPFolder item in (IEnumerable<SPFolder>)subFolders)
			{
				if (ObjectSerializer.IsUserFolder(item) && !isOrphanedSubFolder(item, objectSerializer))
				{
					EcbEnabledTreeNode ecbEnabledTreeNode = CreateNode(item, parentNode as EcbEnabledTreeNode);
					ecbEnabledTreeNode.PopulateOnDemand = true;
					ecbEnabledTreeNode.Expanded = CheckForChildren && !hasChildrenForDisplay(item, sPFolderHierarchy);
					parentNode.ChildNodes.Add(ecbEnabledTreeNode);
				}
			}
		}
		catch (SPQueryThrottledException ex)
		{
			SPQueryThrottledException ex2 = ex;
			ULS.SendTraceTag(1664251761u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.High, "Could not expand folders in list {0} since the query was throttled. {1}", list.Title, ((Exception)(object)ex2).Message);
			throw new SPQueryThrottledException(Resources.GetFormattedString("SiteMgrLargeListScopeDetected", SPHttpUtility.UrlPathEncode(SmtUrlGenerator.GetNavLink(objectSerializer), false)));
		}
	}

	private static bool isOrphanedSubFolder(SPFolder subfolder, ObjectSerializer listObject)
	{
		bool result = false;
		int num = subfolder.Url.LastIndexOf("/", StringComparison.OrdinalIgnoreCase);
		if (num != -1 && !string.IsNullOrEmpty(listObject.Url))
		{
			result = !listObject.Url.EndsWith(subfolder.Url.Substring(0, num), StringComparison.OrdinalIgnoreCase);
		}
		return result;
	}

	private void populateFolder(TreeNode parentNode)
	{
		//IL_0114: Expected O, but got Unknown
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		string value = parentNode.Value;
		ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(SPSite, value);
		SPFolder folder = objectSerializer.Folder;
		SPFolderHierarchy sPFolderHierarchy = null;
		ObjectSerializer objectSerializer2 = null;
		EcbEnabledTreeNode ecbEnabledTreeNode = parentNode as EcbEnabledTreeNode;
		try
		{
			if (folder.ParentListId != Guid.Empty)
			{
				SPList list = folder.ParentWeb.GetList(folder.ServerRelativeUrl);
				bool fIncludeDocsets = SPUtility.IsCompatibilityLevel15Up && ecbEnabledTreeNode != null && ecbEnabledTreeNode.IncludeDocSets;
				sPFolderHierarchy = new SPFolderHierarchy(list, fIncludeDocsets);
				objectSerializer2 = ObjectSerializer.GetObjectSerializer(list);
			}
			if (sPFolderHierarchy == null)
			{
				return;
			}
			SPFolderHierarchy subFolders = sPFolderHierarchy.GetSubFolders(folder.ServerRelativeUrl, recursive: false);
			foreach (SPFolder item in (IEnumerable<SPFolder>)subFolders)
			{
				if (ObjectSerializer.IsUserFolder(item) && !isOrphanedSubFolder(item, objectSerializer))
				{
					EcbEnabledTreeNode ecbEnabledTreeNode2 = CreateNode(item, ecbEnabledTreeNode);
					ecbEnabledTreeNode2.PopulateOnDemand = true;
					ecbEnabledTreeNode2.Expanded = CheckForChildren && !hasChildrenForDisplay(item, sPFolderHierarchy);
					parentNode.ChildNodes.Add(ecbEnabledTreeNode2);
				}
			}
		}
		catch (SPQueryThrottledException ex)
		{
			SPQueryThrottledException ex2 = ex;
			ULS.SendTraceTag(1664251762u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.High, "Could not expand folders in list {0} since the query was throttled. {1}", objectSerializer2.Title, ((Exception)(object)ex2).Message);
			throw new SPQueryThrottledException(Resources.GetFormattedString("SiteMgrLargeListScopeDetected", SPHttpUtility.UrlPathEncode(SmtUrlGenerator.GetNavLink(objectSerializer2), false)));
		}
	}
}
