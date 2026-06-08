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

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023A6 RID: 9126
	[Designer(typeof(SPTreeViewDesigner))]
	[ParseChildren(ChildrenAsProperties = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class SPTreeView : TreeView
	{
		// Token: 0x0601661E RID: 91678 RVA: 0x0089302E File Offset: 0x0089122E
		public SPTreeView()
		{
			base.ExpandImageToolTip = SPResource.GetString("TreeViewExpandNodeToolTip", new object[0]);
			base.CollapseImageToolTip = SPResource.GetString("TreeViewCollapseNodeToolTip", new object[0]);
		}

		// Token: 0x0601661F RID: 91679 RVA: 0x00893069 File Offset: 0x00891269
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.AddInternalDataBinding();
		}

		// Token: 0x06016620 RID: 91680 RVA: 0x00893078 File Offset: 0x00891278
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (SPContext.Current != null && SPContext.Current.Web != null && !SPContext.Current.Web.DoesUserHavePermissions(SPBasePermissions.ViewPages))
			{
				this.Visible = false;
			}
		}

		// Token: 0x06016621 RID: 91681 RVA: 0x008930B4 File Offset: 0x008912B4
		internal void AddInternalDataBinding()
		{
			if (this.UseInternalDataBindings)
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

		// Token: 0x06016622 RID: 91682 RVA: 0x00893128 File Offset: 0x00891328
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			if (this.Page.IsPostBack)
			{
				base.PerformDataBinding();
				if (this.ShouldExpandPath)
				{
					this.ExpandToCurrentNode();
				}
				this.SelectAppropriateNode();
				if (!SPTreeView.TreeNodeWasClicked)
				{
					this.RegisterScrollToCurrentNodeScript();
				}
			}
			SPWeb web = SPContext.Current.Web;
			int lcid = Thread.CurrentThread.CurrentUICulture.LCID;
			if (web != null && SPUtility.IsRightToLeft(web, (uint)lcid))
			{
				if (!string.IsNullOrEmpty(this.ExpandImageUrlRtl))
				{
					base.ExpandImageUrl = this.ExpandImageUrlRtl;
				}
				if (!string.IsNullOrEmpty(this.CollapseImageUrlRtl))
				{
					base.CollapseImageUrl = this.CollapseImageUrlRtl;
				}
			}
			base.OnPreRender(e);
		}

		// Token: 0x06016623 RID: 91683 RVA: 0x008931C9 File Offset: 0x008913C9
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void PerformDataBinding()
		{
			base.PerformDataBinding();
			if (this.ShouldExpandPath)
			{
				this.ExpandToCurrentNode();
				this.SelectAppropriateNode();
				this.RegisterScrollToCurrentNodeScript();
			}
		}

		// Token: 0x17006B0B RID: 27403
		// (get) Token: 0x06016624 RID: 91684 RVA: 0x008931EB File Offset: 0x008913EB
		// (set) Token: 0x06016625 RID: 91685 RVA: 0x008931F3 File Offset: 0x008913F3
		public bool UseInternalDataBindings
		{
			get
			{
				return this.m_useInternalBindings;
			}
			set
			{
				this.m_useInternalBindings = value;
			}
		}

		// Token: 0x17006B0C RID: 27404
		// (get) Token: 0x06016626 RID: 91686 RVA: 0x008931FC File Offset: 0x008913FC
		// (set) Token: 0x06016627 RID: 91687 RVA: 0x00893204 File Offset: 0x00891404
		public bool AutoExpandSelectedNode
		{
			get
			{
				return this.m_autoExpandSelectedNode;
			}
			set
			{
				this.m_autoExpandSelectedNode = value;
			}
		}

		// Token: 0x17006B0D RID: 27405
		// (get) Token: 0x06016628 RID: 91688 RVA: 0x0089320D File Offset: 0x0089140D
		// (set) Token: 0x06016629 RID: 91689 RVA: 0x00893224 File Offset: 0x00891424
		public string ExpandImageUrlRtl
		{
			get
			{
				return this.ViewState["ExpandImageUrlRtl"] as string;
			}
			set
			{
				this.ViewState["ExpandImageUrlRtl"] = value;
			}
		}

		// Token: 0x17006B0E RID: 27406
		// (get) Token: 0x0601662A RID: 91690 RVA: 0x00893237 File Offset: 0x00891437
		// (set) Token: 0x0601662B RID: 91691 RVA: 0x0089324E File Offset: 0x0089144E
		public string CollapseImageUrlRtl
		{
			get
			{
				return this.ViewState["CollapseImageUrlRtl"] as string;
			}
			set
			{
				this.ViewState["CollapseImageUrlRtl"] = value;
			}
		}

		// Token: 0x0601662C RID: 91692 RVA: 0x00893264 File Offset: 0x00891464
		private void ExpandToCurrentNode()
		{
			string selectedNodePath = this.SelectedNodePath;
			string[] array = selectedNodePath.Split(new char[] { base.PathSeparator });
			string[] array2 = new string[array.Length - 1];
			if (array2.Length > 0)
			{
				array2[0] = array[0];
			}
			for (int i = 1; i < array.Length - 1; i++)
			{
				array2[i] = array2[i - 1] + base.PathSeparator + array[i];
			}
			if (this.Page.IsPostBack)
			{
				bool flag = false;
				int j = 0;
				while (j < array2.Length)
				{
					string text = array2[j];
					if (base.FindNode(text) == null && !flag)
					{
						if (j < array2.Length - 1)
						{
							this.CreatePathCacheInDataSource();
							break;
						}
						break;
					}
					else
					{
						j++;
					}
				}
			}
			foreach (string text2 in array2)
			{
				TreeNode treeNode = base.FindNode(text2);
				if (treeNode != null && (treeNode.Expanded == null || treeNode.Expanded == false))
				{
					treeNode.Expand();
				}
			}
		}

		// Token: 0x0601662D RID: 91693 RVA: 0x00893388 File Offset: 0x00891588
		private void CreatePathCacheInDataSource()
		{
			SPHierarchyDataSource spdataSource = this.GetSPDataSource();
			if (spdataSource != null)
			{
				TreeNode treeNode = base.FindNode(this.ValuePathFromRootFolderUrl(this.ContextList.RootFolderUrl));
				if (treeNode != null)
				{
					spdataSource.CreatePathCache(this.FixedRootFolderUrl.TrimStart(new char[] { '/' }), treeNode.DataPath);
				}
			}
		}

		// Token: 0x0601662E RID: 91694 RVA: 0x008933E0 File Offset: 0x008915E0
		private SPHierarchyDataSource GetSPDataSource()
		{
			Control control = this.NamingContainer.FindControl(this.DataSourceID);
			if (control != null && control is SPHierarchyDataSourceControl)
			{
				return ((SPHierarchyDataSourceControl)control).DataSource;
			}
			return null;
		}

		// Token: 0x0601662F RID: 91695 RVA: 0x00893418 File Offset: 0x00891618
		private void SelectAppropriateNode()
		{
			string text = "/" + SPUtility.ContextLayoutsFolder + "/images/folder.gif";
			string text2 = "/" + SPUtility.ContextLayoutsFolder + "/images/openfold.gif";
			if (base.SelectedNode != null)
			{
				string text3 = base.SelectedNode.ImageUrl;
				if (!string.IsNullOrEmpty(text3) && string.Compare(text3, text2, true, CultureInfo.InvariantCulture) == 0)
				{
					base.SelectedNode.ImageUrl = text;
				}
				base.SelectedNode.Selected = false;
			}
			TreeNode treeNode = base.FindNode(this.SelectedNodePath);
			if (treeNode != null)
			{
				treeNode.Selected = true;
				string text3 = base.SelectedNode.ImageUrl;
				if (!string.IsNullOrEmpty(text3) && string.Compare(text3, text, StringComparison.OrdinalIgnoreCase) == 0)
				{
					base.SelectedNode.ImageUrl = text2;
				}
			}
			if (this.AutoExpandSelectedNode && base.SelectedNode != null && (base.SelectedNode.Expanded == null || base.SelectedNode.Expanded == false))
			{
				base.SelectedNode.Expand();
			}
		}

		// Token: 0x17006B0F RID: 27407
		// (get) Token: 0x06016630 RID: 91696 RVA: 0x00893526 File Offset: 0x00891726
		private string FixedRootFolderUrl
		{
			get
			{
				if (this.m_fixedRootFolderUrl == null)
				{
					this.m_fixedRootFolderUrl = SPContext.Current.RootFolderUrl;
				}
				return this.m_fixedRootFolderUrl;
			}
		}

		// Token: 0x06016631 RID: 91697 RVA: 0x00893548 File Offset: 0x00891748
		private void RegisterScrollToCurrentNodeScript()
		{
			if (base.SelectedNode == null)
			{
				return;
			}
			string text = "_spScroll" + this.ClientID + "ToCurrentNode";
			string dataPath = base.SelectedNode.DataPath;
			string text2 = this.ClientID + "_SelectedNode";
			if (!SPPageContentManager.IsClientScriptBlockRegistered(this.Page, text))
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("//<![CDATA[\n");
				stringBuilder.Append("function ");
				stringBuilder.Append(text);
				stringBuilder.Append("(){ ");
				stringBuilder.Append("ScrollToAnchorInInnerScrollPane('");
				stringBuilder.Append(SPEncode.ScriptEncode(this.Page.Form.ClientID));
				stringBuilder.Append("','");
				stringBuilder.Append(SPEncode.ScriptEncode(text2));
				stringBuilder.Append("','");
				stringBuilder.Append(SPEncode.ScriptEncode(dataPath));
				stringBuilder.Append("');}");
				stringBuilder.Append("_spBodyOnLoadFunctionNames.push('");
				stringBuilder.Append(text);
				stringBuilder.Append("');\n");
				stringBuilder.Append("//]]>\n");
				SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(SPTreeView), text, stringBuilder.ToString());
			}
		}

		// Token: 0x17006B10 RID: 27408
		// (get) Token: 0x06016632 RID: 91698 RVA: 0x00893682 File Offset: 0x00891882
		// (set) Token: 0x06016633 RID: 91699 RVA: 0x008936A9 File Offset: 0x008918A9
		public string SelectedNodePath
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_currentValuePath))
				{
					this.m_currentValuePath = this.ValuePathFromRootFolderUrl(this.FixedRootFolderUrl);
				}
				return this.m_currentValuePath;
			}
			set
			{
				this.m_currentValuePath = value;
			}
		}

		// Token: 0x06016634 RID: 91700 RVA: 0x008936B4 File Offset: 0x008918B4
		private string ValuePathFromRootFolderUrl(string url)
		{
			if (this.ContextList != null && url != null && url.StartsWith(this.ContextList.RootFolderUrl))
			{
				this.ContextList.RootFolderUrl.Split(new char[] { '/' });
				url = url.Substring(this.ContextList.RootFolderUrl.Length);
				url = this.ContextList.Title + url;
				return url;
			}
			return "";
		}

		// Token: 0x17006B11 RID: 27409
		// (get) Token: 0x06016635 RID: 91701 RVA: 0x0089372F File Offset: 0x0089192F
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

		// Token: 0x17006B12 RID: 27410
		// (get) Token: 0x06016636 RID: 91702 RVA: 0x00893744 File Offset: 0x00891944
		internal static bool TreeNodeWasClicked
		{
			get
			{
				HttpRequest request = SPContext.Current.HttpRequestContext.Request;
				string text = request.Params["_spTreeNodeClicked"];
				return !string.IsNullOrEmpty(text);
			}
		}

		// Token: 0x17006B13 RID: 27411
		// (get) Token: 0x06016637 RID: 91703 RVA: 0x0089377B File Offset: 0x0089197B
		private bool ShouldExpandPath
		{
			get
			{
				return this.ContextList != null || !string.IsNullOrEmpty(this.SelectedNodePath);
			}
		}

		// Token: 0x0400E542 RID: 58690
		private bool m_useInternalBindings = true;

		// Token: 0x0400E543 RID: 58691
		private bool m_autoExpandSelectedNode;

		// Token: 0x0400E544 RID: 58692
		private string m_fixedRootFolderUrl;

		// Token: 0x0400E545 RID: 58693
		private string m_currentValuePath;
	}
}
