using System;
using System.Drawing;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.Adapters;
using System.Web.UI.MobileControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Mobile.WebControls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002E35 RID: 11829
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class WebPartMobileAdapter : ControlAdapter, IDisposable
	{
		// Token: 0x1700948B RID: 38027
		// (get) Token: 0x0601C9A0 RID: 117152 RVA: 0x009C32D7 File Offset: 0x009C14D7
		protected new WebPart Control
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return base.Control as WebPart;
			}
		}

		// Token: 0x0601C9A1 RID: 117153 RVA: 0x009C32E4 File Offset: 0x009C14E4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected sealed override void OnInit(EventArgs e)
		{
			if (this.MobilePage == null && this.MobileWebPage == null)
			{
				base.OnInit(e);
				return;
			}
			this.OnInitForMobile(e);
		}

		// Token: 0x0601C9A2 RID: 117154 RVA: 0x009C3308 File Offset: 0x009C1508
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected sealed override void OnLoad(EventArgs e)
		{
			if (this.MobilePage == null && this.MobileWebPage == null)
			{
				base.OnLoad(e);
				return;
			}
			this.OnLoadForMobile(e);
			if (this.Control == null)
			{
				string text = base.GetType().ToString();
				string @string = WebPartPageResource.GetString("MobileInvalidWebPartMapping", new object[] { text });
				throw new NotSupportedException(@string);
			}
			if (this.MobilePage == null)
			{
				if (this.MobileWebPage != null)
				{
					if (this.MobileWebPage.SupportsExpandCollapse)
					{
						this.CreateChildControlsForFullBrowserAdv();
						return;
					}
					this.CreateChildControlsForMobileAdv();
				}
				return;
			}
			if (this.MobilePage.SupportsExpandCollapse)
			{
				this.CreateChildControlsForFullBrowser();
				return;
			}
			this.CreateChildControlsForMobile();
		}

		// Token: 0x0601C9A3 RID: 117155 RVA: 0x009C33AB File Offset: 0x009C15AB
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected sealed override void OnPreRender(EventArgs e)
		{
			if (this.MobilePage == null && this.MobileWebPage == null)
			{
				base.OnPreRender(e);
				return;
			}
			this.OnPreRenderForMobile(e);
		}

		// Token: 0x0601C9A4 RID: 117156 RVA: 0x009C33CC File Offset: 0x009C15CC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected sealed override void OnUnload(EventArgs e)
		{
			if (this.MobilePage == null && this.MobileWebPage == null)
			{
				base.OnUnload(e);
				return;
			}
			this.OnUnloadForMobile(e);
		}

		// Token: 0x0601C9A5 RID: 117157 RVA: 0x009C33ED File Offset: 0x009C15ED
		protected virtual void OnInitForMobile(EventArgs e)
		{
			base.OnInit(e);
		}

		// Token: 0x0601C9A6 RID: 117158 RVA: 0x009C33F6 File Offset: 0x009C15F6
		protected virtual void OnLoadForMobile(EventArgs e)
		{
			base.OnLoad(e);
		}

		// Token: 0x0601C9A7 RID: 117159 RVA: 0x009C33FF File Offset: 0x009C15FF
		protected virtual void OnPreRenderForMobile(EventArgs e)
		{
			base.OnPreRender(e);
		}

		// Token: 0x0601C9A8 RID: 117160 RVA: 0x009C3408 File Offset: 0x009C1608
		protected virtual void OnUnloadForMobile(EventArgs e)
		{
			base.OnUnload(e);
		}

		// Token: 0x0601C9A9 RID: 117161 RVA: 0x009C3414 File Offset: 0x009C1614
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		protected virtual void CreateControlsForDetailView()
		{
			global::System.Web.UI.MobileControls.Image image = this.CreateWebPartIcon(WebPartMobileAdapter.WebPartIconLink.LinkToSummaryView);
			image.BreakAfter = false;
			global::System.Web.UI.MobileControls.Label label = this.CreateWebPartLabel();
			global::System.Web.UI.MobileControls.Label label2 = new global::System.Web.UI.MobileControls.Label();
			label2.Text = WebPartPageResource.GetString("MobileDetailViewNotImplemented");
			this.Controls.Add(image);
			this.Controls.Add(label);
			this.Controls.Add(label2);
		}

		// Token: 0x0601C9AA RID: 117162 RVA: 0x009C3474 File Offset: 0x009C1674
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		protected virtual void CreateControlsForSummaryView()
		{
			global::System.Web.UI.MobileControls.Image image = this.CreateWebPartIcon(WebPartMobileAdapter.WebPartIconLink.LinkToDetailView);
			image.BreakAfter = false;
			global::System.Web.UI.MobileControls.Label label = this.CreateWebPartLabel();
			this.Controls.Add(image);
			this.Controls.Add(label);
		}

		// Token: 0x1700948C RID: 38028
		// (get) Token: 0x0601C9AB RID: 117163 RVA: 0x009C34AF File Offset: 0x009C16AF
		protected ControlCollection Controls
		{
			get
			{
				return this.m_currentControlContainer;
			}
		}

		// Token: 0x0601C9AC RID: 117164 RVA: 0x009C34B8 File Offset: 0x009C16B8
		private void SetCurrentControlContainer(WebPartMobileAdapter.ControlContainerType type)
		{
			this.m_currentContainerType = type;
			switch (type)
			{
			case WebPartMobileAdapter.ControlContainerType.SummaryView:
				if (this.m_summaryViewContainer == null)
				{
					this.m_summaryViewContainer = new Microsoft.SharePoint.Mobile.WebControls.SPMobileControlContainer();
				}
				this.m_currentControlContainer = this.m_summaryViewContainer.Controls;
				return;
			case WebPartMobileAdapter.ControlContainerType.SummaryViewForFullBrowser:
				if (this.m_summaryViewContainerForFullBrowser == null)
				{
					this.m_summaryViewContainerForFullBrowser = new global::System.Web.UI.WebControls.Panel();
					this.m_summaryViewContainerForFullBrowser.ID = this.Control.ID + WebPartMobileUtility.SummaryViewIdPostFix;
				}
				this.m_currentControlContainer = this.m_summaryViewContainerForFullBrowser.Controls;
				return;
			case WebPartMobileAdapter.ControlContainerType.DetailView:
				if (this.m_detailViewContainer == null)
				{
					this.m_detailViewContainer = new Microsoft.SharePoint.Mobile.WebControls.SPMobileControlContainer();
				}
				this.m_currentControlContainer = this.m_detailViewContainer.Controls;
				return;
			case WebPartMobileAdapter.ControlContainerType.DetailViewForFullBrowser:
				if (this.m_detailViewContainerForFullBrowser == null)
				{
					this.m_detailViewContainerForFullBrowser = new global::System.Web.UI.WebControls.Panel();
					this.m_detailViewContainerForFullBrowser.ID = this.Control.ID + WebPartMobileUtility.DetailViewIdPostFix;
					this.m_detailViewContainerForFullBrowser.Style["display"] = "none";
				}
				this.m_currentControlContainer = this.m_detailViewContainerForFullBrowser.Controls;
				return;
			default:
				return;
			}
		}

		// Token: 0x1700948D RID: 38029
		// (get) Token: 0x0601C9AD RID: 117165 RVA: 0x009C35D2 File Offset: 0x009C17D2
		protected virtual string WebPartIconUrl
		{
			get
			{
				return "/" + SPUtility.ContextLayoutsFolder + "/images/itgen.gif";
			}
		}

		// Token: 0x1700948E RID: 38030
		// (get) Token: 0x0601C9AE RID: 117166 RVA: 0x009C35E8 File Offset: 0x009C17E8
		protected virtual string TitleIconUrl
		{
			get
			{
				if (CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft)
				{
					return "/" + SPUtility.ContextLayoutsFolder + "/images/mblwpsummarytitlertl.gif";
				}
				return "/" + SPUtility.ContextLayoutsFolder + "/images/mblwpsummarytitle.gif";
			}
		}

		// Token: 0x1700948F RID: 38031
		// (get) Token: 0x0601C9AF RID: 117167 RVA: 0x009C3624 File Offset: 0x009C1824
		protected virtual string DetailViewTitleIconUrl
		{
			get
			{
				if (CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft)
				{
					return "/" + SPUtility.ContextLayoutsFolder + "/images/mblwpdetailtitlertl.gif";
				}
				return "/" + SPUtility.ContextLayoutsFolder + "/images/mblwpdetailtitle.gif";
			}
		}

		// Token: 0x17009490 RID: 38032
		// (get) Token: 0x0601C9B0 RID: 117168 RVA: 0x009C3660 File Offset: 0x009C1860
		protected virtual string SummaryViewTitleIconUrl
		{
			get
			{
				if (CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft)
				{
					return "/" + SPUtility.ContextLayoutsFolder + "/images/mblwpsummarytitlertl.gif";
				}
				return "/" + SPUtility.ContextLayoutsFolder + "/images/mblwpsummarytitle.gif";
			}
		}

		// Token: 0x17009491 RID: 38033
		// (get) Token: 0x0601C9B1 RID: 117169 RVA: 0x009C369C File Offset: 0x009C189C
		protected virtual string ItemBulletIconUrl
		{
			get
			{
				return "/" + SPUtility.ContextLayoutsFolder + "/images/mblwpitembullet.gif";
			}
		}

		// Token: 0x17009492 RID: 38034
		// (get) Token: 0x0601C9B2 RID: 117170 RVA: 0x009C36B2 File Offset: 0x009C18B2
		protected SPWeb Web
		{
			get
			{
				if (HttpContext.Current != null)
				{
					return SPControl.GetContextWeb(HttpContext.Current);
				}
				return null;
			}
		}

		// Token: 0x17009493 RID: 38035
		// (get) Token: 0x0601C9B3 RID: 117171 RVA: 0x009C36C8 File Offset: 0x009C18C8
		protected string WebPartTitle
		{
			get
			{
				if (this.MobilePage != null)
				{
					if (this.MobilePage.TargetWebPartManager == null)
					{
						return this.Control.DisplayTitle;
					}
					return this.MobilePage.TargetWebPartManager.GetDisplayTitleInMobilePage(this.Control, false);
				}
				else
				{
					if (this.MobileWebPage == null)
					{
						return this.Control.DisplayTitle;
					}
					if (this.MobileWebPage.TargetWebPartManager == null)
					{
						return this.Control.DisplayTitle;
					}
					return this.MobileWebPage.TargetWebPartManager.GetDisplayTitleInMobilePage(this.Control, false);
				}
			}
		}

		// Token: 0x0601C9B4 RID: 117172 RVA: 0x009C3754 File Offset: 0x009C1954
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		protected global::System.Web.UI.MobileControls.Label CreateWebPartLabel()
		{
			return new global::System.Web.UI.MobileControls.Label
			{
				Text = this.WebPartTitle,
				StyleReference = "MobileWebPartTitleLabelStyle"
			};
		}

		// Token: 0x0601C9B5 RID: 117173 RVA: 0x009C377F File Offset: 0x009C197F
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		protected global::System.Web.UI.MobileControls.Image CreateWebPartIcon(WebPartMobileAdapter.WebPartIconLink linkType)
		{
			if (this.MobilePage.SupportsExpandCollapse)
			{
				return this.CreateWebPartIconForFullBrowser(linkType);
			}
			return this.CreateWebPartIconForMobile(linkType);
		}

		// Token: 0x17009494 RID: 38036
		// (get) Token: 0x0601C9B6 RID: 117174 RVA: 0x009C37A0 File Offset: 0x009C19A0
		protected virtual string SummaryViewPageUrl
		{
			get
			{
				string targetWebPartPageUrl = WebPartMobileUtility.GetTargetWebPartPageUrl();
				string webRelativeUrlFromUrl = this.Web.GetWebRelativeUrlFromUrl(targetWebPartPageUrl, false, false);
				string text = this.Web.Url + '/' + webRelativeUrlFromUrl;
				string text2 = SPHttpUtility.UrlPathEncodeEx(text, true, true);
				return SPMobileUtility.AppendMobileQueryString(text2, true);
			}
		}

		// Token: 0x17009495 RID: 38037
		// (get) Token: 0x0601C9B7 RID: 117175 RVA: 0x009C37EB File Offset: 0x009C19EB
		protected virtual string DetailViewPageUrl
		{
			get
			{
				return WebPartMobileUtility.GetDetailViewPageUrl(this.Web, this.Control.ID);
			}
		}

		// Token: 0x17009496 RID: 38038
		// (get) Token: 0x0601C9B8 RID: 117176 RVA: 0x009C3803 File Offset: 0x009C1A03
		protected string ExpandCollapseFunctionUrl
		{
			get
			{
				return WebPartMobileUtility.GetExpandCollapseFunctionUrl(this.Control.ID);
			}
		}

		// Token: 0x17009497 RID: 38039
		// (get) Token: 0x0601C9B9 RID: 117177 RVA: 0x009C3815 File Offset: 0x009C1A15
		protected WebPartMobilePage MobilePage
		{
			get
			{
				return base.Page as WebPartMobilePage;
			}
		}

		// Token: 0x0601C9BA RID: 117178 RVA: 0x009C3822 File Offset: 0x009C1A22
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected sealed override void Render(HtmlTextWriter writer)
		{
			if (this.MobilePage == null && this.MobileWebPage == null)
			{
				base.Render(writer);
			}
		}

		// Token: 0x0601C9BB RID: 117179 RVA: 0x009C383B File Offset: 0x009C1A3B
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected sealed override void CreateChildControls()
		{
			if (this.MobilePage == null && this.MobileWebPage == null)
			{
				base.CreateChildControls();
			}
		}

		// Token: 0x0601C9BC RID: 117180 RVA: 0x009C3854 File Offset: 0x009C1A54
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		private global::System.Web.UI.MobileControls.Image CreateWebPartIconForFullBrowser(WebPartMobileAdapter.WebPartIconLink linkType)
		{
			global::System.Web.UI.MobileControls.Image image = new global::System.Web.UI.MobileControls.Image();
			switch (linkType)
			{
			case WebPartMobileAdapter.WebPartIconLink.NoLink:
				image.ImageUrl = SPHttpUtility.HtmlUrlAttributeEncode(this.TitleIconUrl);
				break;
			case WebPartMobileAdapter.WebPartIconLink.LinkToDetailView:
				if (this.m_currentContainerType == WebPartMobileAdapter.ControlContainerType.SummaryViewForFullBrowser)
				{
					image.ImageUrl = SPHttpUtility.HtmlUrlAttributeEncode(this.SummaryViewTitleIconUrl);
					image.NavigateUrl = this.ExpandCollapseFunctionUrl;
				}
				break;
			case WebPartMobileAdapter.WebPartIconLink.LinkToSummaryView:
				if (this.m_currentContainerType == WebPartMobileAdapter.ControlContainerType.DetailViewForFullBrowser)
				{
					image.ImageUrl = SPHttpUtility.HtmlUrlAttributeEncode(this.DetailViewTitleIconUrl);
					image.NavigateUrl = this.ExpandCollapseFunctionUrl;
				}
				break;
			}
			return image;
		}

		// Token: 0x0601C9BD RID: 117181 RVA: 0x009C38E0 File Offset: 0x009C1AE0
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		private global::System.Web.UI.MobileControls.Image CreateWebPartIconForMobile(WebPartMobileAdapter.WebPartIconLink linkType)
		{
			global::System.Web.UI.MobileControls.Image image = new global::System.Web.UI.MobileControls.Image();
			switch (linkType)
			{
			case WebPartMobileAdapter.WebPartIconLink.NoLink:
				image.ImageUrl = SPHttpUtility.HtmlUrlAttributeEncode(this.TitleIconUrl);
				break;
			case WebPartMobileAdapter.WebPartIconLink.LinkToDetailView:
				image.ImageUrl = SPHttpUtility.HtmlUrlAttributeEncode(this.SummaryViewTitleIconUrl);
				image.NavigateUrl = this.DetailViewPageUrl;
				break;
			case WebPartMobileAdapter.WebPartIconLink.LinkToSummaryView:
				image.ImageUrl = SPHttpUtility.HtmlUrlAttributeEncode(this.DetailViewTitleIconUrl);
				image.NavigateUrl = this.SummaryViewPageUrl;
				break;
			}
			return image;
		}

		// Token: 0x0601C9BE RID: 117182 RVA: 0x009C395C File Offset: 0x009C1B5C
		private void CreateChildControlsForMobile()
		{
			if (this.WebPartContentPanel == null)
			{
				return;
			}
			bool flag = !string.IsNullOrEmpty(this.MobilePage.SelectedWebPartId);
			if (this.IsSafeControlAdapter && flag)
			{
				this.SetCurrentControlContainer(WebPartMobileAdapter.ControlContainerType.DetailView);
				try
				{
					this.CreateControlsForDetailView();
				}
				catch (Exception ex)
				{
					this.CreateControlsForError(ex);
				}
				if (this.m_detailViewContainer != null)
				{
					this.WebPartContentPanel.Controls.Add(this.m_detailViewContainer);
				}
				return;
			}
			this.SetCurrentControlContainer(WebPartMobileAdapter.ControlContainerType.SummaryView);
			if (!this.IsSafeControlAdapter)
			{
				this.CreateSafeControlErrorLabel();
			}
			else if (!flag)
			{
				try
				{
					this.CreateControlsForSummaryView();
				}
				catch (Exception ex2)
				{
					this.CreateControlsForError(ex2);
				}
			}
			if (this.m_summaryViewContainer != null)
			{
				this.WebPartContentPanel.Controls.Add(this.m_summaryViewContainer);
				this.WebPartContentPanel.Controls.Add(new Microsoft.SharePoint.MobileControls.SPMobileLabel
				{
					Text = string.Empty
				});
			}
		}

		// Token: 0x0601C9BF RID: 117183 RVA: 0x009C3A54 File Offset: 0x009C1C54
		private void CreateChildControlsForFullBrowser()
		{
			if (this.WebPartContentPanel == null)
			{
				return;
			}
			if (this.WebPartContentPanel.Controls.Count > 0)
			{
				this.WebPartContentPanel.Controls.Add(new Literal
				{
					Text = "<br />"
				});
			}
			this.SetCurrentControlContainer(WebPartMobileAdapter.ControlContainerType.SummaryViewForFullBrowser);
			if (!this.IsSafeControlAdapter)
			{
				this.CreateSafeControlErrorLabel();
				this.WebPartContentPanel.Controls.Add(this.m_summaryViewContainerForFullBrowser);
				return;
			}
			try
			{
				this.CreateControlsForSummaryView();
			}
			catch (Exception ex)
			{
				this.CreateControlsForError(ex);
			}
			if (this.m_summaryViewContainerForFullBrowser != null)
			{
				this.WebPartContentPanel.Controls.Add(this.m_summaryViewContainerForFullBrowser);
			}
			this.SetCurrentControlContainer(WebPartMobileAdapter.ControlContainerType.DetailViewForFullBrowser);
			try
			{
				this.CreateControlsForDetailView();
			}
			catch (Exception ex2)
			{
				this.CreateControlsForError(ex2);
			}
			if (this.m_detailViewContainerForFullBrowser != null)
			{
				this.WebPartContentPanel.Controls.Add(this.m_detailViewContainerForFullBrowser);
			}
		}

		// Token: 0x0601C9C0 RID: 117184 RVA: 0x009C3B50 File Offset: 0x009C1D50
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		private void CreateControlsForError(Exception ex)
		{
			if (ex == null)
			{
				throw new ArgumentNullException("ex");
			}
			this.Controls.Clear();
			global::System.Web.UI.MobileControls.Image image = this.CreateWebPartIcon(WebPartMobileAdapter.WebPartIconLink.NoLink);
			image.BreakAfter = false;
			this.Controls.Add(image);
			this.Controls.Add(this.CreateWebPartLabel());
			global::System.Web.UI.MobileControls.Label label = new global::System.Web.UI.MobileControls.Label
			{
				Text = ex.Message,
				ForeColor = Color.Red
			};
			this.Controls.Add(label);
		}

		// Token: 0x0601C9C1 RID: 117185 RVA: 0x009C3BD0 File Offset: 0x009C1DD0
		private void CreateSafeControlErrorLabel()
		{
			if (null != base.GetType())
			{
				string text = base.GetType().ToString();
				string @string = WebPartPageResource.GetString("UnsafeMobileRenderingAdapter", new object[] { text });
				global::System.Web.UI.MobileControls.Label label = new global::System.Web.UI.MobileControls.Label();
				label.Text = @string;
				label.ForeColor = Color.Red;
				this.Controls.Add(label);
			}
		}

		// Token: 0x17009498 RID: 38040
		// (get) Token: 0x0601C9C2 RID: 117186 RVA: 0x009C3C34 File Offset: 0x009C1E34
		private bool IsSafeControlAdapter
		{
			get
			{
				if (this.MobilePage != null)
				{
					if (this.MobilePage.TargetWebPartManager != null && this.MobilePage.TargetWebPartManager.Web != null && this.MobilePage.TargetWebPartManager.Web.SafeControls != null)
					{
						string empty = string.Empty;
						SPWeb web = this.MobilePage.TargetWebPartManager.Web;
						SafeControls safeControls = web.SafeControls;
						return safeControls.IsSafeControl(web.IsAppWeb, base.GetType(), out empty);
					}
					return false;
				}
				else
				{
					if (this.MobileWebPage == null)
					{
						return false;
					}
					if (this.MobileWebPage.TargetWebPartManager != null && this.MobileWebPage.TargetWebPartManager.Web != null && this.MobileWebPage.TargetWebPartManager.Web.SafeControls != null)
					{
						string empty2 = string.Empty;
						SPWeb web2 = this.MobileWebPage.TargetWebPartManager.Web;
						SafeControls safeControls2 = web2.SafeControls;
						return safeControls2.IsSafeControl(web2.IsAppWeb, base.GetType(), out empty2);
					}
					return false;
				}
			}
		}

		// Token: 0x17009499 RID: 38041
		// (get) Token: 0x0601C9C3 RID: 117187 RVA: 0x009C3D2D File Offset: 0x009C1F2D
		private string ContentPanelId
		{
			get
			{
				return WebPartMobileUtility.WebPartMobileContentPanelId;
			}
		}

		// Token: 0x0601C9C4 RID: 117188 RVA: 0x009C3D34 File Offset: 0x009C1F34
		private WebPartMobileContentPanel RetrieveWebPartPanel()
		{
			if (this.MobilePage.ActiveForm == null)
			{
				return null;
			}
			Control control = SPMobileUtility.FindControl(this.ContentPanelId, this.MobilePage.ActiveForm);
			return control as WebPartMobileContentPanel;
		}

		// Token: 0x0601C9C5 RID: 117189 RVA: 0x009C3D70 File Offset: 0x009C1F70
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		private global::System.Web.UI.MobileControls.Panel RetrieveWikiWebPartPanel()
		{
			string text = this.Control.ID.Replace("g_", "div_");
			Control control = this.RetrieveWebPartPanel();
			Control control2 = SPMobileUtility.FindControl(text, control);
			return control2 as global::System.Web.UI.MobileControls.Panel;
		}

		// Token: 0x1700949A RID: 38042
		// (get) Token: 0x0601C9C6 RID: 117190 RVA: 0x009C3DAD File Offset: 0x009C1FAD
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		internal global::System.Web.UI.MobileControls.Panel WebPartContentPanel
		{
			get
			{
				if (this.m_webPartContentPanel == null)
				{
					this.m_webPartContentPanel = ((this.MobilePage is Microsoft.SharePoint.MobileControls.SPMobileWikiPage) ? this.RetrieveWikiWebPartPanel() : this.RetrieveWebPartPanel());
				}
				return this.m_webPartContentPanel;
			}
		}

		// Token: 0x0601C9C7 RID: 117191 RVA: 0x009C3DDE File Offset: 0x009C1FDE
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0601C9C8 RID: 117192 RVA: 0x009C3DF0 File Offset: 0x009C1FF0
		private void Dispose(bool isDisposing)
		{
			if (!this.hasBeenDisposed && isDisposing)
			{
				if (this.m_summaryViewContainer != null)
				{
					this.m_summaryViewContainer.Dispose();
				}
				if (this.m_detailViewContainer != null)
				{
					this.m_detailViewContainer.Dispose();
				}
				if (this.m_summaryViewContainerForFullBrowser != null)
				{
					this.m_summaryViewContainerForFullBrowser.Dispose();
				}
				if (this.m_detailViewContainerForFullBrowser != null)
				{
					this.m_detailViewContainerForFullBrowser.Dispose();
				}
			}
			this.hasBeenDisposed = true;
		}

		// Token: 0x1700949B RID: 38043
		// (get) Token: 0x0601C9C9 RID: 117193 RVA: 0x009C3E5B File Offset: 0x009C205B
		protected WebPartMobileWebPage MobileWebPage
		{
			get
			{
				return base.Page as WebPartMobileWebPage;
			}
		}

		// Token: 0x0601C9CA RID: 117194 RVA: 0x009C3E68 File Offset: 0x009C2068
		protected virtual void CreateControlsForDetailViewAdv()
		{
			global::System.Web.UI.WebControls.Label label = this.CreateWebPartLabelAdv();
			global::System.Web.UI.WebControls.Label label2 = new global::System.Web.UI.WebControls.Label();
			label2.Text = WebPartPageResource.GetString("MobileDetailViewNotImplemented");
			this.Controls.Add(label);
			this.Controls.Add(new Literal
			{
				Text = "<br />"
			});
			this.Controls.Add(label2);
		}

		// Token: 0x0601C9CB RID: 117195 RVA: 0x009C3EC8 File Offset: 0x009C20C8
		protected virtual void CreateControlsForSummaryViewAdv()
		{
			global::System.Web.UI.WebControls.Label label = this.CreateWebPartLabelAdv();
			this.Controls.Add(label);
			this.Controls.Add(new Literal
			{
				Text = "<br />"
			});
		}

		// Token: 0x0601C9CC RID: 117196 RVA: 0x009C3F08 File Offset: 0x009C2108
		protected global::System.Web.UI.WebControls.Label CreateWebPartLabelAdv()
		{
			return new global::System.Web.UI.WebControls.Label
			{
				Text = this.WebPartTitle,
				CssClass = "mb-wp-title-text"
			};
		}

		// Token: 0x0601C9CD RID: 117197 RVA: 0x009C3F33 File Offset: 0x009C2133
		protected global::System.Web.UI.WebControls.Image CreateWebPartIconAdv(WebPartMobileAdapter.WebPartIconLink linkType)
		{
			if (this.MobileWebPage.SupportsExpandCollapse)
			{
				return this.CreateWebPartIconForFullBrowserAdv(linkType);
			}
			return this.CreateWebPartIconForMobileAdv(linkType);
		}

		// Token: 0x0601C9CE RID: 117198 RVA: 0x009C3F54 File Offset: 0x009C2154
		private global::System.Web.UI.WebControls.Image CreateWebPartIconForFullBrowserAdv(WebPartMobileAdapter.WebPartIconLink linkType)
		{
			global::System.Web.UI.WebControls.Image image = new global::System.Web.UI.WebControls.Image();
			switch (linkType)
			{
			case WebPartMobileAdapter.WebPartIconLink.NoLink:
				image.ImageUrl = SPHttpUtility.HtmlUrlAttributeEncode(this.TitleIconUrl);
				break;
			case WebPartMobileAdapter.WebPartIconLink.LinkToDetailView:
				if (this.m_currentContainerType == WebPartMobileAdapter.ControlContainerType.SummaryViewForFullBrowser)
				{
					image.ImageUrl = SPHttpUtility.HtmlUrlAttributeEncode(this.SummaryViewTitleIconUrl);
				}
				break;
			case WebPartMobileAdapter.WebPartIconLink.LinkToSummaryView:
				if (this.m_currentContainerType == WebPartMobileAdapter.ControlContainerType.DetailViewForFullBrowser)
				{
					image.ImageUrl = SPHttpUtility.HtmlUrlAttributeEncode(this.DetailViewTitleIconUrl);
				}
				break;
			}
			return image;
		}

		// Token: 0x0601C9CF RID: 117199 RVA: 0x009C3FC8 File Offset: 0x009C21C8
		private global::System.Web.UI.WebControls.Image CreateWebPartIconForMobileAdv(WebPartMobileAdapter.WebPartIconLink linkType)
		{
			global::System.Web.UI.WebControls.Image image = new global::System.Web.UI.WebControls.Image();
			switch (linkType)
			{
			case WebPartMobileAdapter.WebPartIconLink.NoLink:
				image.ImageUrl = SPHttpUtility.HtmlUrlAttributeEncode(this.TitleIconUrl);
				break;
			case WebPartMobileAdapter.WebPartIconLink.LinkToDetailView:
				image.ImageUrl = SPHttpUtility.HtmlUrlAttributeEncode(this.SummaryViewTitleIconUrl);
				break;
			case WebPartMobileAdapter.WebPartIconLink.LinkToSummaryView:
				image.ImageUrl = SPHttpUtility.HtmlUrlAttributeEncode(this.DetailViewTitleIconUrl);
				break;
			}
			return image;
		}

		// Token: 0x0601C9D0 RID: 117200 RVA: 0x009C402C File Offset: 0x009C222C
		private void CreateChildControlsForMobileAdv()
		{
			if (this.WebPartPagePanel == null)
			{
				return;
			}
			bool flag = !string.IsNullOrEmpty(this.MobileWebPage.SelectedWebPartId);
			if (this.IsSafeControlAdapter && flag)
			{
				this.SetCurrentControlContainer(WebPartMobileAdapter.ControlContainerType.DetailView);
				try
				{
					this.CreateControlsForDetailView();
				}
				catch (Exception ex)
				{
					this.CreateControlsForErrorAdv(ex);
				}
				if (this.m_detailViewContainer != null)
				{
					this.WebPartPagePanel.Controls.Add(this.m_detailViewContainer);
				}
				return;
			}
			this.SetCurrentControlContainer(WebPartMobileAdapter.ControlContainerType.SummaryView);
			if (!this.IsSafeControlAdapter)
			{
				this.CreateSafeControlErrorLabelAdv();
			}
			else if (!flag)
			{
				try
				{
					this.CreateControlsForSummaryViewAdv();
				}
				catch (Exception ex2)
				{
					this.CreateControlsForErrorAdv(ex2);
				}
			}
			if (this.m_summaryViewContainer != null)
			{
				this.WebPartPagePanel.Controls.Add(this.m_summaryViewContainer);
				this.WebPartPagePanel.Controls.Add(new Microsoft.SharePoint.Mobile.WebControls.SPMobileLabel
				{
					Text = string.Empty
				});
			}
		}

		// Token: 0x0601C9D1 RID: 117201 RVA: 0x009C4124 File Offset: 0x009C2324
		private void CreateChildControlsForFullBrowserAdv()
		{
			if (this.WebPartPagePanel == null)
			{
				return;
			}
			this.SetCurrentControlContainer(WebPartMobileAdapter.ControlContainerType.SummaryViewForFullBrowser);
			if (!this.IsSafeControlAdapter)
			{
				this.CreateSafeControlErrorLabelAdv();
				this.WebPartPagePanel.Controls.Add(this.m_summaryViewContainerForFullBrowser);
				return;
			}
			try
			{
				this.CreateControlsForSummaryViewAdv();
			}
			catch (Exception ex)
			{
				this.CreateControlsForErrorAdv(ex);
			}
			if (this.m_summaryViewContainerForFullBrowser != null && string.Compare(this.m_summaryViewContainerForFullBrowser.Style["display"], "none", StringComparison.Ordinal) != 0)
			{
				this.WebPartPagePanel.Controls.Add(this.m_summaryViewContainerForFullBrowser);
				this.WebPartPagePanel.Controls.Add(new Literal
				{
					Text = "<br />"
				});
			}
			this.SetCurrentControlContainer(WebPartMobileAdapter.ControlContainerType.DetailViewForFullBrowser);
			try
			{
				this.CreateControlsForDetailViewAdv();
			}
			catch (Exception ex2)
			{
				this.CreateControlsForErrorAdv(ex2);
			}
			if (this.m_detailViewContainerForFullBrowser != null && string.Compare(this.m_detailViewContainerForFullBrowser.Style["display"], "none", StringComparison.Ordinal) != 0)
			{
				this.WebPartPagePanel.Controls.Add(this.m_detailViewContainerForFullBrowser);
				this.WebPartPagePanel.Controls.Add(new Literal
				{
					Text = "<br />"
				});
			}
		}

		// Token: 0x0601C9D2 RID: 117202 RVA: 0x009C4274 File Offset: 0x009C2474
		private WebPartMobileWebPagePanel RetrieveWebPartPanelAdv()
		{
			if (this.MobileWebPage.Form == null)
			{
				return null;
			}
			Control control = SPMobileUtility.FindControl(this.ContentPanelId, this.MobileWebPage.Form);
			return control as WebPartMobileWebPagePanel;
		}

		// Token: 0x0601C9D3 RID: 117203 RVA: 0x009C42B0 File Offset: 0x009C24B0
		private global::System.Web.UI.WebControls.Panel RetrieveWikiWebPartPanelAdv()
		{
			string text = this.Control.ID.Replace("g_", "div_");
			Control control = this.RetrieveWebPartPanelAdv();
			Control control2 = SPMobileUtility.FindControl(text, control);
			return control2 as global::System.Web.UI.WebControls.Panel;
		}

		// Token: 0x1700949C RID: 38044
		// (get) Token: 0x0601C9D4 RID: 117204 RVA: 0x009C42ED File Offset: 0x009C24ED
		internal global::System.Web.UI.WebControls.Panel WebPartPagePanel
		{
			get
			{
				if (this.m_webPartPagePanel == null)
				{
					this.m_webPartPagePanel = ((this.MobileWebPage is Microsoft.SharePoint.Mobile.WebControls.SPMobileWikiPage) ? this.RetrieveWikiWebPartPanelAdv() : this.RetrieveWebPartPanelAdv());
				}
				return this.m_webPartPagePanel;
			}
		}

		// Token: 0x0601C9D5 RID: 117205 RVA: 0x009C4320 File Offset: 0x009C2520
		private void CreateControlsForErrorAdv(Exception ex)
		{
			if (ex == null)
			{
				throw new ArgumentNullException("ex");
			}
			this.Controls.Clear();
			this.Controls.Add(this.CreateWebPartLabelAdv());
			this.Controls.Add(new Literal
			{
				Text = "<br />"
			});
			global::System.Web.UI.WebControls.Label label = new global::System.Web.UI.WebControls.Label
			{
				Text = ex.Message,
				ForeColor = Color.Red
			};
			this.Controls.Add(label);
		}

		// Token: 0x0601C9D6 RID: 117206 RVA: 0x009C43A0 File Offset: 0x009C25A0
		private void CreateSafeControlErrorLabelAdv()
		{
			if (null != base.GetType())
			{
				string text = base.GetType().ToString();
				string @string = WebPartPageResource.GetString("UnsafeMobileRenderingAdapter", new object[] { text });
				global::System.Web.UI.WebControls.Label label = new global::System.Web.UI.WebControls.Label();
				label.Text = @string;
				label.ForeColor = Color.Red;
				this.Controls.Add(label);
			}
		}

		// Token: 0x04017E6F RID: 97903
		private ControlCollection m_currentControlContainer;

		// Token: 0x04017E70 RID: 97904
		private WebPartMobileAdapter.ControlContainerType m_currentContainerType;

		// Token: 0x04017E71 RID: 97905
		private Microsoft.SharePoint.Mobile.WebControls.SPMobileControlContainer m_summaryViewContainer;

		// Token: 0x04017E72 RID: 97906
		private Microsoft.SharePoint.Mobile.WebControls.SPMobileControlContainer m_detailViewContainer;

		// Token: 0x04017E73 RID: 97907
		private global::System.Web.UI.WebControls.Panel m_summaryViewContainerForFullBrowser;

		// Token: 0x04017E74 RID: 97908
		private global::System.Web.UI.WebControls.Panel m_detailViewContainerForFullBrowser;

		// Token: 0x04017E75 RID: 97909
		private global::System.Web.UI.MobileControls.Panel m_webPartContentPanel;

		// Token: 0x04017E76 RID: 97910
		private bool hasBeenDisposed;

		// Token: 0x04017E77 RID: 97911
		private global::System.Web.UI.WebControls.Panel m_webPartPagePanel;

		// Token: 0x02002E36 RID: 11830
		protected enum WebPartIconLink
		{
			// Token: 0x04017E79 RID: 97913
			NoLink,
			// Token: 0x04017E7A RID: 97914
			LinkToDetailView,
			// Token: 0x04017E7B RID: 97915
			LinkToSummaryView
		}

		// Token: 0x02002E37 RID: 11831
		private enum ControlContainerType
		{
			// Token: 0x04017E7D RID: 97917
			SummaryView,
			// Token: 0x04017E7E RID: 97918
			SummaryViewForFullBrowser,
			// Token: 0x04017E7F RID: 97919
			DetailView,
			// Token: 0x04017E80 RID: 97920
			DetailViewForFullBrowser
		}
	}
}
