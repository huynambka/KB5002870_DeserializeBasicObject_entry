using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200237B RID: 9083
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class ListTitleViewSelectorMenu : ViewSelectorMenu
	{
		// Token: 0x170069F5 RID: 27125
		// (get) Token: 0x0601633E RID: 90942 RVA: 0x00882528 File Offset: 0x00880728
		private bool SingleWebPartPresentOnPage
		{
			get
			{
				if (this.m_wpManager == null)
				{
					this.m_wpManager = WebPartManager.GetCurrentWebPartManager(this.Page) as SPWebPartManager;
				}
				if (!this.m_wpSingleInit && this.m_wpManager != null && this.m_wpManager.WebParts != null)
				{
					this.m_wpSingleInit = true;
					this.m_wpSingle = this.m_wpManager.WebParts.Count == 1;
				}
				return this.m_wpSingle;
			}
		}

		// Token: 0x170069F6 RID: 27126
		// (get) Token: 0x0601633F RID: 90943 RVA: 0x00882598 File Offset: 0x00880798
		private bool PageInDesignMode
		{
			get
			{
				if (this.m_wpManager == null)
				{
					this.m_wpManager = WebPartManager.GetCurrentWebPartManager(this.Page) as SPWebPartManager;
				}
				if (!this.m_wpDesignInit && this.m_wpManager != null)
				{
					this.m_wpDesignInit = true;
					this.m_wpDesign = this.m_wpManager.InDesignMode;
				}
				return this.m_wpDesign;
			}
		}

		// Token: 0x170069F7 RID: 27127
		// (get) Token: 0x06016340 RID: 90944 RVA: 0x008825F1 File Offset: 0x008807F1
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.SingleWebPartPresentOnPage && base.Visible;
			}
		}

		// Token: 0x170069F8 RID: 27128
		// (get) Token: 0x06016341 RID: 90945 RVA: 0x00882604 File Offset: 0x00880804
		public override string Text
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				string text = base.Text;
				if (string.IsNullOrEmpty(text))
				{
					return SPResource.GetString("ViewSelectorDefaultText", new object[0]);
				}
				return text;
			}
		}

		// Token: 0x06016342 RID: 90946 RVA: 0x00882632 File Offset: 0x00880832
		protected override void SetMenuItemProperties()
		{
			base.SetMenuItemProperties();
			base.MenuControl.ID = "ListTitleViewSelectorMenu";
		}

		// Token: 0x06016343 RID: 90947 RVA: 0x0088264C File Offset: 0x0088084C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			this.m_separatorArrow = new ClusteredDirectionalSeparatorArrow();
			this.m_separatorArrow.ClassName = "ms-ltviewselectormenuseparator";
			this.Controls.Add(this.m_separatorArrow);
			base.CreateChildControls();
			base.MenuControl.UseDivForMenu = false;
			base.MenuControl.ToolTip = SPResource.GetString("ViewSelectorDefaultTooltip", new object[0]);
			base.MenuControl.MenuFormat = MenuFormat.ArrowAlwaysVisibleWithAlternateHover;
			if (SPUtility.ContextCompatibilityLevel >= 15)
			{
				base.MenuControl.ArrowImageUrl = "/_layouts/15/images/fgimg.png?rev=43";
				base.MenuControl.ArrowImageWidth = 7;
				base.MenuControl.ArrowImageHeight = 4;
				base.MenuControl.ArrowImageOffsetX = 0;
				base.MenuControl.ArrowImageOffsetY = 262;
				base.MenuControl.HoverArrowImageUrl = "/_layouts/15/images/fgimg.png?rev=43";
				base.MenuControl.HoverArrowImageWidth = 7;
				base.MenuControl.HoverArrowImageHeight = 4;
				base.MenuControl.HoverArrowImageOffsetX = 0;
				base.MenuControl.HoverArrowImageOffsetY = 266;
				return;
			}
			base.MenuControl.ArrowImageUrl = "/_layouts/images/fgimg.png";
			base.MenuControl.ArrowImageWidth = 7;
			base.MenuControl.ArrowImageHeight = 4;
			base.MenuControl.ArrowImageOffsetX = 0;
			base.MenuControl.ArrowImageOffsetY = 326;
			base.MenuControl.HoverArrowImageUrl = "/_layouts/images/fgimg.png";
			base.MenuControl.HoverArrowImageWidth = 7;
			base.MenuControl.HoverArrowImageHeight = 4;
			base.MenuControl.HoverArrowImageOffsetX = 0;
			base.MenuControl.HoverArrowImageOffsetY = 330;
		}

		// Token: 0x06016344 RID: 90948 RVA: 0x008827E8 File Offset: 0x008809E8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			if (this.PageInDesignMode)
			{
				if (this.m_separatorArrow != null)
				{
					this.m_separatorArrow.RenderControl(output);
				}
				HtmlGenericControl htmlGenericControl = new HtmlGenericControl("span");
				htmlGenericControl.Attributes.Add("class", "ms-ltviewselectormenutitle");
				htmlGenericControl.InnerText = this.Text;
				htmlGenericControl.RenderControl(output);
				return;
			}
			base.MenuTemplateControl.Visible = false;
			base.Render(output);
		}

		// Token: 0x0400E37E RID: 58238
		private SPWebPartManager m_wpManager;

		// Token: 0x0400E37F RID: 58239
		private ClusteredDirectionalSeparatorArrow m_separatorArrow;

		// Token: 0x0400E380 RID: 58240
		private bool m_wpSingle;

		// Token: 0x0400E381 RID: 58241
		private bool m_wpSingleInit;

		// Token: 0x0400E382 RID: 58242
		private bool m_wpDesign;

		// Token: 0x0400E383 RID: 58243
		private bool m_wpDesignInit;
	}
}
