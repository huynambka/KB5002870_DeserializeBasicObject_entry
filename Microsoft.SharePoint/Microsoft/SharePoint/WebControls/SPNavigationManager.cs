using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023A9 RID: 9129
	[ParseChildren(ChildrenAsProperties = false)]
	[Designer(typeof(SPNavigationManagerDesigner))]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class SPNavigationManager : Panel
	{
		// Token: 0x06016649 RID: 91721 RVA: 0x00893CBA File Offset: 0x00891EBA
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			this.m_web = SPContext.Current.Web;
			this.Visible = this.CalculateVisible();
		}

		// Token: 0x0601664A RID: 91722 RVA: 0x00893CD8 File Offset: 0x00891ED8
		internal bool CalculateVisible()
		{
			if (this.ForceVisible)
			{
				return true;
			}
			if (this.m_web == null)
			{
				this.m_web = SPContext.Current.Web;
			}
			if (this.ContainedControl == "TreeView")
			{
				return this.m_web.TreeViewEnabled;
			}
			if (this.ContainedControl == "QuickLaunch")
			{
				return this.m_web.QuickLaunchEnabled;
			}
			if (!(this.ContainedControl == "QuickLinksText"))
			{
				throw new SPException(SPResource.GetString("HierarchySpecifyContainedControl", new object[0]));
			}
			if (this.m_web.UIVersion >= 4)
			{
				return this.m_web.QuickLaunchEnabled;
			}
			return this.m_web.QuickLaunchEnabled || this.m_web.TreeViewEnabled;
		}

		// Token: 0x0601664B RID: 91723 RVA: 0x00893DA0 File Offset: 0x00891FA0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			if (base.Site != null && base.Site.DesignMode && !this.CalculateVisible())
			{
				return;
			}
			if (this.m_web.HideSiteContentsLink)
			{
				this.HideSiteContentsLink();
			}
			bool flag = true;
			if (this.ContainedControl == "TreeView")
			{
				SPTreeView sptreeView = (SPTreeView)this.FindControl("WebTreeViewV4");
				if (sptreeView != null)
				{
					flag = sptreeView.Visible;
				}
			}
			if (flag)
			{
				base.Render(writer);
			}
		}

		// Token: 0x0601664C RID: 91724 RVA: 0x00893E18 File Offset: 0x00892018
		private void HideSiteContentsLink()
		{
			ContentPlaceHolder contentPlaceHolder = null;
			for (MasterPage masterPage = this.Page.Master; masterPage != null; masterPage = masterPage.Master)
			{
				ContentPlaceHolder contentPlaceHolder2 = masterPage.FindControl("PlaceHolderLeftNavBar") as ContentPlaceHolder;
				if (contentPlaceHolder2 != null)
				{
					contentPlaceHolder = contentPlaceHolder2;
				}
			}
			if (contentPlaceHolder != null)
			{
				ContentPlaceHolder contentPlaceHolder3 = (ContentPlaceHolder)contentPlaceHolder.FindControl("PlaceHolderQuickLaunchBottom");
				if (contentPlaceHolder3 != null)
				{
					SPLinkButton splinkButton = (SPLinkButton)contentPlaceHolder3.FindControl("idNavLinkViewAll");
					if (splinkButton != null)
					{
						splinkButton.Visible = false;
					}
				}
			}
		}

		// Token: 0x17006B19 RID: 27417
		// (get) Token: 0x0601664D RID: 91725 RVA: 0x00893E8A File Offset: 0x0089208A
		// (set) Token: 0x0601664E RID: 91726 RVA: 0x00893E92 File Offset: 0x00892092
		public string QuickLaunchControlId
		{
			get
			{
				return this.m_ql;
			}
			set
			{
				this.m_ql = value;
			}
		}

		// Token: 0x17006B1A RID: 27418
		// (get) Token: 0x0601664F RID: 91727 RVA: 0x00893E9B File Offset: 0x0089209B
		// (set) Token: 0x06016650 RID: 91728 RVA: 0x00893EA3 File Offset: 0x008920A3
		public string ContainedControl
		{
			get
			{
				return this.m_containedCtl;
			}
			set
			{
				this.m_containedCtl = value;
			}
		}

		// Token: 0x17006B1B RID: 27419
		// (get) Token: 0x06016651 RID: 91729 RVA: 0x00893EAC File Offset: 0x008920AC
		// (set) Token: 0x06016652 RID: 91730 RVA: 0x00893EB4 File Offset: 0x008920B4
		public bool ForceVisible
		{
			get
			{
				return this.m_forceVisible;
			}
			set
			{
				this.m_forceVisible = value;
				this.Visible = this.CalculateVisible();
			}
		}

		// Token: 0x0400E548 RID: 58696
		private const string m_strTreeView = "TreeView";

		// Token: 0x0400E549 RID: 58697
		private const string m_strQuickLaunch = "QuickLaunch";

		// Token: 0x0400E54A RID: 58698
		private const string m_strQuickLinksText = "QuickLinksText";

		// Token: 0x0400E54B RID: 58699
		private SPWeb m_web;

		// Token: 0x0400E54C RID: 58700
		private string m_ql;

		// Token: 0x0400E54D RID: 58701
		private string m_containedCtl;

		// Token: 0x0400E54E RID: 58702
		private bool m_forceVisible;
	}
}
