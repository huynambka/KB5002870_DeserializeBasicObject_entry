using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.DocumentManagement.MetadataNavigation;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.WebControls;

[MdsCompliant(IsCompliant = true)]
public class MetaDataNavTree : UserControl
{
	private class NavContentStyle : Style
	{
		protected override void FillStyleAttributes(CssStyleCollection attributes, IUrlResolutionService urlResolver)
		{
			base.FillStyleAttributes(attributes, urlResolver);
			if (attributes != null)
			{
				attributes[HtmlTextWriterStyle.MarginLeft] = DefaultNavWidth.ToString(CultureInfo.InvariantCulture);
			}
		}
	}

	private static Guid s_guidUseSPResourcePath = new Guid("{4512FB85-1237-4624-9C2D-41E9681AEA91}");

	protected KeyFiltersControl ListViewKeyFilters;

	protected SPHierarchyDataSourceControl TreeViewDataSource;

	protected SPTreeView WebTreeView;

	protected MetadataHierarchyDataSourceControl MetadataTreeViewDataSource;

	protected SPRememberScroll TreeViewRememberScroll;

	protected Panel TreeLabelPanel;

	private bool m_fCalledOnTreeViewLoad;

	private Unit m_defaultTreeViewHeight = 400;

	private Unit m_defaultTreeViewHeightForKeyFilters = 250;

	private static readonly Unit DefaultNavWidth = new Unit(230.0, UnitType.Pixel);

	public SPHierarchyDataSourceControl BaseTreeViewDataSource
	{
		get
		{
			return TreeViewDataSource;
		}
		set
		{
			TreeViewDataSource = value;
		}
	}

	public SPTreeView BaseWebTreeView
	{
		get
		{
			return WebTreeView;
		}
		set
		{
			WebTreeView = value;
		}
	}

	public Unit InitialTreeViewWidth
	{
		get
		{
			return ((WebControl)(object)TreeViewRememberScroll).Width;
		}
		set
		{
			((WebControl)(object)TreeViewRememberScroll).Width = value;
		}
	}

	public Unit InitialTreeViewHeight
	{
		get
		{
			return ((WebControl)(object)TreeViewRememberScroll).Height;
		}
		set
		{
			((WebControl)(object)TreeViewRememberScroll).Height = value;
		}
	}

	private string LastSelectedNodePath
	{
		get
		{
			return ((string)ViewState["MDNT_SNP"]) ?? string.Empty;
		}
		set
		{
			ViewState["MDNT_SNP"] = value;
		}
	}

	internal bool SelectedNodeChanged { get; private set; }

	internal SPFolder SelectedFolderNode
	{
		get
		{
			if (!MetadataNavigationContext.Current.IsConfigPageFoldersOnly)
			{
				return null;
			}
			if (string.IsNullOrEmpty(MetadataNavigationContext.Current.UniqueNodePath))
			{
				return SPContext.Current.List.RootFolder;
			}
			Guid guid = new Guid(MetadataNavigationContext.Current.UniqueNodePath);
			return SPContext.Current.List.GetItemByUniqueId(guid).Folder;
		}
	}

	internal string UniqueNodeId => MetadataNavigationContext.Current.UniqueNodePath;

	internal Guid FieldId
	{
		get
		{
			if (MetadataNavigationContext.Current.SelectedHierarchy != null)
			{
				return MetadataNavigationContext.Current.SelectedHierarchy.FieldId;
			}
			return Guid.Empty;
		}
	}

	protected void CallOnTreeViewLoad()
	{
		if (!m_fCalledOnTreeViewLoad)
		{
			m_fCalledOnTreeViewLoad = true;
			((BaseDataBoundControl)(object)WebTreeView).DataBound += TreeViewDataBound;
			MetadataNavigationContext.Current.OnTreeViewLoad(WebTreeView);
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (MetadataNavigationContext.Current.HideTreeWhenKeyFiltersOnly)
		{
			((Control)(object)TreeViewRememberScroll).Visible = false;
		}
		else
		{
			((TreeView)(object)WebTreeView).PathSeparator = '\b';
			if (((TreeView)(object)WebTreeView).DataBindings.Count > 0)
			{
				((TreeView)(object)WebTreeView).DataBindings[0].ToolTipField = "ToolTip";
			}
		}
		ResizeGrippyForKeyFilters();
		CallOnTreeViewLoad();
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		MetadataNavigationContext.Current.EnsurePageInitEventHandling(this);
	}

	internal void PerLocationPageInit(bool fShowNonFolderNodes, MetadataNavigationContext.ConfigPageBreakawayUrlCallbackType breakawayNodeUrlCallback)
	{
		MetadataNavigationContext current = MetadataNavigationContext.Current;
		current.IsConfigPageMode = true;
		current.IsConfigPageFoldersOnly = !fShowNonFolderNodes;
		TreeLabelPanel.Visible = true;
		((Control)(object)ListViewKeyFilters).Visible = false;
		current.CanUseMetaDataNavOnCurrentListView = true;
		if (!string.IsNullOrEmpty(base.Request.QueryString["ID"]))
		{
			SPItem item = SPContext.Current.Item;
			SPFolder folder = ((SPListItem)((item is SPListItem) ? item : null)).Folder;
			current.SetNewContextLocation(SPContext.Current.Web, SPContext.Current.List, PerLocationViewManager.GetSpTreeViewUrlFromFolder(folder, SPContext.Current.List));
		}
		current.ConfigPageBreakawayUrlCallback = breakawayNodeUrlCallback;
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "1cb8dc53-eb83-4633-9407-6403ec8b74a7" })]
	protected void TreeViewDataBound(object sender, EventArgs e)
	{
		if (Page.IsPostBack)
		{
			return;
		}
		MetadataNavigationContext current = MetadataNavigationContext.Current;
		if (!current.IsConfigPageMode)
		{
			if (((TreeView)(object)WebTreeView).SelectedNode != null)
			{
				current.RegisterPlvScript();
			}
			return;
		}
		List<string> list = new List<string>();
		if (!current.IsConfigPageFoldersOnly)
		{
			MetadataNavigationSettings navigationSettings = current.NavigationSettings;
			if (navigationSettings != null)
			{
				foreach (MetadataNavigationHierarchy configuredHierarchy in navigationSettings.ConfiguredHierarchies)
				{
					foreach (NodeViewSettings configuredView in configuredHierarchy.ConfiguredViews)
					{
						if (configuredView.Count != 0)
						{
							list.Add(PerLocationViewManager.HumanReadablePath(current.List, configuredHierarchy.FieldId, configuredView.UniqueNodeId, '\b'.ToString()));
						}
					}
				}
			}
		}
		else
		{
			List<string> configPageBreakawayUrls = current.ConfigPageBreakawayUrls;
			foreach (string item in configPageBreakawayUrls)
			{
				SPFolder val = ((!SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "MetaDataNavTree.TreeViewDataBoundKillSwitchId")) ? current.Web.GetFolder(item) : current.Web.GetFolder(SPResourcePath.FromDecodedUrl(item)));
				if (val.Exists)
				{
					Guid uniqueId = val.UniqueId;
					list.Add(PerLocationViewManager.HumanReadablePath(current.List, MetadataNavigationItem.SpecialFieldIdFolder, uniqueId.ToString(), '\b'.ToString()));
				}
			}
		}
		foreach (string item2 in list)
		{
			int num = -1;
			while ((num = item2.IndexOf('\b', num + 1)) > 0)
			{
				string valuePath = item2.Substring(0, num);
				TreeNode treeNode = ((TreeView)(object)WebTreeView).FindNode(valuePath);
				if (treeNode != null && treeNode.Expanded != true)
				{
					treeNode.Expand();
				}
			}
		}
	}

	protected override void OnUnload(EventArgs e)
	{
		MetadataNavigationContext.Current.ClearWebTreeCache();
		base.OnUnload(e);
	}

	internal void PerLocationPageLoad()
	{
		CallOnTreeViewLoad();
		SelectedNodeChanged = !string.Equals(WebTreeView.SelectedNodePath, LastSelectedNodePath, StringComparison.OrdinalIgnoreCase);
		if (SelectedNodeChanged)
		{
			LastSelectedNodePath = WebTreeView.SelectedNodePath;
		}
	}

	public void SetSelectedPath(string path)
	{
		WebTreeView.SelectedNodePath = path;
		if (SPUtility.ContextCompatibilityLevel >= 15)
		{
			ResizeGrippyForKeyFilters();
		}
	}

	internal void RefreshTree()
	{
		MetadataNavigationContext.Current.ConfigPageBreakawayUrls = null;
		((Control)(object)WebTreeView).DataBind();
	}

	private void ResizeGrippyForKeyFilters()
	{
		if (MetadataNavigationContext.Current.ShowKeyFilters)
		{
			InitialTreeViewHeight = m_defaultTreeViewHeightForKeyFilters;
			Style style = new Style();
			style.Width = DefaultNavWidth;
			Style style2 = style;
			SPPageContentManager.RegisterInlineStyle(Page, style2, "BODY #s4-leftpanel, .res-nav-l");
			SPPageContentManager.RegisterInlineStyle(Page, (Style)new NavContentStyle(), "BODY #MSO_ContentTable");
		}
		else if (SPUtility.ContextCompatibilityLevel < 15)
		{
			InitialTreeViewHeight = m_defaultTreeViewHeight;
		}
	}
}
