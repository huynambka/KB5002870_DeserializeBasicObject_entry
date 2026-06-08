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

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class WebPartMobileAdapter : ControlAdapter, IDisposable
{
	protected enum WebPartIconLink
	{
		NoLink,
		LinkToDetailView,
		LinkToSummaryView
	}

	private enum ControlContainerType
	{
		SummaryView,
		SummaryViewForFullBrowser,
		DetailView,
		DetailViewForFullBrowser
	}

	private ControlCollection m_currentControlContainer;

	private ControlContainerType m_currentContainerType;

	private Microsoft.SharePoint.Mobile.WebControls.SPMobileControlContainer m_summaryViewContainer;

	private Microsoft.SharePoint.Mobile.WebControls.SPMobileControlContainer m_detailViewContainer;

	private System.Web.UI.WebControls.Panel m_summaryViewContainerForFullBrowser;

	private System.Web.UI.WebControls.Panel m_detailViewContainerForFullBrowser;

	private System.Web.UI.MobileControls.Panel m_webPartContentPanel;

	private bool hasBeenDisposed;

	private System.Web.UI.WebControls.Panel m_webPartPagePanel;

	protected new System.Web.UI.WebControls.WebParts.WebPart Control
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return base.Control as System.Web.UI.WebControls.WebParts.WebPart;
		}
	}

	protected ControlCollection Controls => m_currentControlContainer;

	protected virtual string WebPartIconUrl => "/" + SPUtility.ContextLayoutsFolder + "/images/itgen.gif";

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

	protected virtual string ItemBulletIconUrl => "/" + SPUtility.ContextLayoutsFolder + "/images/mblwpitembullet.gif";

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

	protected string WebPartTitle
	{
		get
		{
			if (MobilePage != null)
			{
				if (MobilePage.TargetWebPartManager == null)
				{
					return Control.DisplayTitle;
				}
				return MobilePage.TargetWebPartManager.GetDisplayTitleInMobilePage(Control, includeClosedWebParts: false);
			}
			if (MobileWebPage != null)
			{
				if (MobileWebPage.TargetWebPartManager == null)
				{
					return Control.DisplayTitle;
				}
				return MobileWebPage.TargetWebPartManager.GetDisplayTitleInMobilePage(Control, includeClosedWebParts: false);
			}
			return Control.DisplayTitle;
		}
	}

	protected virtual string SummaryViewPageUrl
	{
		get
		{
			string targetWebPartPageUrl = WebPartMobileUtility.GetTargetWebPartPageUrl();
			string webRelativeUrlFromUrl = Web.GetWebRelativeUrlFromUrl(targetWebPartPageUrl, includeQueryString: false, canonicalizeUrl: false);
			string urlToEncode = Web.Url + '/' + webRelativeUrlFromUrl;
			string url = SPHttpUtility.UrlPathEncodeEx(urlToEncode, allowHashParameter: true, encodeUnicodeCharacters: true);
			return SPMobileUtility.AppendMobileQueryString(url, redirectToMobilePage: true);
		}
	}

	protected virtual string DetailViewPageUrl => WebPartMobileUtility.GetDetailViewPageUrl(Web, Control.ID);

	protected string ExpandCollapseFunctionUrl => WebPartMobileUtility.GetExpandCollapseFunctionUrl(Control.ID);

	protected WebPartMobilePage MobilePage => base.Page as WebPartMobilePage;

	private bool IsSafeControlAdapter
	{
		get
		{
			if (MobilePage != null)
			{
				if (MobilePage.TargetWebPartManager != null && MobilePage.TargetWebPartManager.Web != null && MobilePage.TargetWebPartManager.Web.SafeControls != null)
				{
					string unsafeErrorMessage = string.Empty;
					SPWeb web = MobilePage.TargetWebPartManager.Web;
					SafeControls safeControls = web.SafeControls;
					return safeControls.IsSafeControl(web.IsAppWeb, GetType(), out unsafeErrorMessage);
				}
				return false;
			}
			if (MobileWebPage != null)
			{
				if (MobileWebPage.TargetWebPartManager != null && MobileWebPage.TargetWebPartManager.Web != null && MobileWebPage.TargetWebPartManager.Web.SafeControls != null)
				{
					string unsafeErrorMessage2 = string.Empty;
					SPWeb web2 = MobileWebPage.TargetWebPartManager.Web;
					SafeControls safeControls2 = web2.SafeControls;
					return safeControls2.IsSafeControl(web2.IsAppWeb, GetType(), out unsafeErrorMessage2);
				}
				return false;
			}
			return false;
		}
	}

	private string ContentPanelId => WebPartMobileUtility.WebPartMobileContentPanelId;

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	internal System.Web.UI.MobileControls.Panel WebPartContentPanel
	{
		get
		{
			if (m_webPartContentPanel == null)
			{
				m_webPartContentPanel = ((MobilePage is Microsoft.SharePoint.MobileControls.SPMobileWikiPage) ? RetrieveWikiWebPartPanel() : RetrieveWebPartPanel());
			}
			return m_webPartContentPanel;
		}
	}

	protected WebPartMobileWebPage MobileWebPage => base.Page as WebPartMobileWebPage;

	internal System.Web.UI.WebControls.Panel WebPartPagePanel
	{
		get
		{
			if (m_webPartPagePanel == null)
			{
				m_webPartPagePanel = ((MobileWebPage is Microsoft.SharePoint.Mobile.WebControls.SPMobileWikiPage) ? RetrieveWikiWebPartPanelAdv() : RetrieveWebPartPanelAdv());
			}
			return m_webPartPagePanel;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected sealed override void OnInit(EventArgs e)
	{
		if (MobilePage == null && MobileWebPage == null)
		{
			base.OnInit(e);
		}
		else
		{
			OnInitForMobile(e);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected sealed override void OnLoad(EventArgs e)
	{
		if (MobilePage == null && MobileWebPage == null)
		{
			base.OnLoad(e);
			return;
		}
		OnLoadForMobile(e);
		if (Control == null)
		{
			string text = GetType().ToString();
			string message = WebPartPageResource.GetString("MobileInvalidWebPartMapping", text);
			throw new NotSupportedException(message);
		}
		if (MobilePage != null)
		{
			if (MobilePage.SupportsExpandCollapse)
			{
				CreateChildControlsForFullBrowser();
			}
			else
			{
				CreateChildControlsForMobile();
			}
		}
		else if (MobileWebPage != null)
		{
			if (MobileWebPage.SupportsExpandCollapse)
			{
				CreateChildControlsForFullBrowserAdv();
			}
			else
			{
				CreateChildControlsForMobileAdv();
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected sealed override void OnPreRender(EventArgs e)
	{
		if (MobilePage == null && MobileWebPage == null)
		{
			base.OnPreRender(e);
		}
		else
		{
			OnPreRenderForMobile(e);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected sealed override void OnUnload(EventArgs e)
	{
		if (MobilePage == null && MobileWebPage == null)
		{
			base.OnUnload(e);
		}
		else
		{
			OnUnloadForMobile(e);
		}
	}

	protected virtual void OnInitForMobile(EventArgs e)
	{
		base.OnInit(e);
	}

	protected virtual void OnLoadForMobile(EventArgs e)
	{
		base.OnLoad(e);
	}

	protected virtual void OnPreRenderForMobile(EventArgs e)
	{
		base.OnPreRender(e);
	}

	protected virtual void OnUnloadForMobile(EventArgs e)
	{
		base.OnUnload(e);
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	protected virtual void CreateControlsForDetailView()
	{
		System.Web.UI.MobileControls.Image image = CreateWebPartIcon(WebPartIconLink.LinkToSummaryView);
		image.BreakAfter = false;
		System.Web.UI.MobileControls.Label child = CreateWebPartLabel();
		System.Web.UI.MobileControls.Label label = new System.Web.UI.MobileControls.Label();
		label.Text = WebPartPageResource.GetString("MobileDetailViewNotImplemented");
		Controls.Add(image);
		Controls.Add(child);
		Controls.Add(label);
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	protected virtual void CreateControlsForSummaryView()
	{
		System.Web.UI.MobileControls.Image image = CreateWebPartIcon(WebPartIconLink.LinkToDetailView);
		image.BreakAfter = false;
		System.Web.UI.MobileControls.Label child = CreateWebPartLabel();
		Controls.Add(image);
		Controls.Add(child);
	}

	private void SetCurrentControlContainer(ControlContainerType type)
	{
		m_currentContainerType = type;
		switch (type)
		{
		case ControlContainerType.SummaryView:
			if (m_summaryViewContainer == null)
			{
				m_summaryViewContainer = new Microsoft.SharePoint.Mobile.WebControls.SPMobileControlContainer();
			}
			m_currentControlContainer = m_summaryViewContainer.Controls;
			break;
		case ControlContainerType.SummaryViewForFullBrowser:
			if (m_summaryViewContainerForFullBrowser == null)
			{
				m_summaryViewContainerForFullBrowser = new System.Web.UI.WebControls.Panel();
				m_summaryViewContainerForFullBrowser.ID = Control.ID + WebPartMobileUtility.SummaryViewIdPostFix;
			}
			m_currentControlContainer = m_summaryViewContainerForFullBrowser.Controls;
			break;
		case ControlContainerType.DetailView:
			if (m_detailViewContainer == null)
			{
				m_detailViewContainer = new Microsoft.SharePoint.Mobile.WebControls.SPMobileControlContainer();
			}
			m_currentControlContainer = m_detailViewContainer.Controls;
			break;
		case ControlContainerType.DetailViewForFullBrowser:
			if (m_detailViewContainerForFullBrowser == null)
			{
				m_detailViewContainerForFullBrowser = new System.Web.UI.WebControls.Panel();
				m_detailViewContainerForFullBrowser.ID = Control.ID + WebPartMobileUtility.DetailViewIdPostFix;
				m_detailViewContainerForFullBrowser.Style["display"] = "none";
			}
			m_currentControlContainer = m_detailViewContainerForFullBrowser.Controls;
			break;
		}
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	protected System.Web.UI.MobileControls.Label CreateWebPartLabel()
	{
		System.Web.UI.MobileControls.Label label = new System.Web.UI.MobileControls.Label();
		label.Text = WebPartTitle;
		label.StyleReference = "MobileWebPartTitleLabelStyle";
		return label;
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	protected System.Web.UI.MobileControls.Image CreateWebPartIcon(WebPartIconLink linkType)
	{
		if (MobilePage.SupportsExpandCollapse)
		{
			return CreateWebPartIconForFullBrowser(linkType);
		}
		return CreateWebPartIconForMobile(linkType);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected sealed override void Render(HtmlTextWriter writer)
	{
		if (MobilePage == null && MobileWebPage == null)
		{
			base.Render(writer);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected sealed override void CreateChildControls()
	{
		if (MobilePage == null && MobileWebPage == null)
		{
			base.CreateChildControls();
		}
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	private System.Web.UI.MobileControls.Image CreateWebPartIconForFullBrowser(WebPartIconLink linkType)
	{
		System.Web.UI.MobileControls.Image image = new System.Web.UI.MobileControls.Image();
		switch (linkType)
		{
		case WebPartIconLink.LinkToSummaryView:
			if (m_currentContainerType == ControlContainerType.DetailViewForFullBrowser)
			{
				image.ImageUrl = SPHttpUtility.HtmlUrlAttributeEncode(DetailViewTitleIconUrl);
				image.NavigateUrl = ExpandCollapseFunctionUrl;
			}
			break;
		case WebPartIconLink.LinkToDetailView:
			if (m_currentContainerType == ControlContainerType.SummaryViewForFullBrowser)
			{
				image.ImageUrl = SPHttpUtility.HtmlUrlAttributeEncode(SummaryViewTitleIconUrl);
				image.NavigateUrl = ExpandCollapseFunctionUrl;
			}
			break;
		case WebPartIconLink.NoLink:
			image.ImageUrl = SPHttpUtility.HtmlUrlAttributeEncode(TitleIconUrl);
			break;
		}
		return image;
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	private System.Web.UI.MobileControls.Image CreateWebPartIconForMobile(WebPartIconLink linkType)
	{
		System.Web.UI.MobileControls.Image image = new System.Web.UI.MobileControls.Image();
		switch (linkType)
		{
		case WebPartIconLink.LinkToSummaryView:
			image.ImageUrl = SPHttpUtility.HtmlUrlAttributeEncode(DetailViewTitleIconUrl);
			image.NavigateUrl = SummaryViewPageUrl;
			break;
		case WebPartIconLink.LinkToDetailView:
			image.ImageUrl = SPHttpUtility.HtmlUrlAttributeEncode(SummaryViewTitleIconUrl);
			image.NavigateUrl = DetailViewPageUrl;
			break;
		case WebPartIconLink.NoLink:
			image.ImageUrl = SPHttpUtility.HtmlUrlAttributeEncode(TitleIconUrl);
			break;
		}
		return image;
	}

	private void CreateChildControlsForMobile()
	{
		if (WebPartContentPanel == null)
		{
			return;
		}
		bool flag = !string.IsNullOrEmpty(MobilePage.SelectedWebPartId);
		if (IsSafeControlAdapter && flag)
		{
			SetCurrentControlContainer(ControlContainerType.DetailView);
			try
			{
				CreateControlsForDetailView();
			}
			catch (Exception ex)
			{
				CreateControlsForError(ex);
			}
			if (m_detailViewContainer != null)
			{
				WebPartContentPanel.Controls.Add(m_detailViewContainer);
			}
			return;
		}
		SetCurrentControlContainer(ControlContainerType.SummaryView);
		if (!IsSafeControlAdapter)
		{
			CreateSafeControlErrorLabel();
		}
		else if (!flag)
		{
			try
			{
				CreateControlsForSummaryView();
			}
			catch (Exception ex2)
			{
				CreateControlsForError(ex2);
			}
		}
		if (m_summaryViewContainer != null)
		{
			WebPartContentPanel.Controls.Add(m_summaryViewContainer);
			WebPartContentPanel.Controls.Add(new Microsoft.SharePoint.MobileControls.SPMobileLabel
			{
				Text = string.Empty
			});
		}
	}

	private void CreateChildControlsForFullBrowser()
	{
		if (WebPartContentPanel == null)
		{
			return;
		}
		if (WebPartContentPanel.Controls.Count > 0)
		{
			WebPartContentPanel.Controls.Add(new Literal
			{
				Text = "<br />"
			});
		}
		SetCurrentControlContainer(ControlContainerType.SummaryViewForFullBrowser);
		if (!IsSafeControlAdapter)
		{
			CreateSafeControlErrorLabel();
			WebPartContentPanel.Controls.Add(m_summaryViewContainerForFullBrowser);
			return;
		}
		try
		{
			CreateControlsForSummaryView();
		}
		catch (Exception ex)
		{
			CreateControlsForError(ex);
		}
		if (m_summaryViewContainerForFullBrowser != null)
		{
			WebPartContentPanel.Controls.Add(m_summaryViewContainerForFullBrowser);
		}
		SetCurrentControlContainer(ControlContainerType.DetailViewForFullBrowser);
		try
		{
			CreateControlsForDetailView();
		}
		catch (Exception ex2)
		{
			CreateControlsForError(ex2);
		}
		if (m_detailViewContainerForFullBrowser != null)
		{
			WebPartContentPanel.Controls.Add(m_detailViewContainerForFullBrowser);
		}
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	private void CreateControlsForError(Exception ex)
	{
		if (ex == null)
		{
			throw new ArgumentNullException("ex");
		}
		Controls.Clear();
		System.Web.UI.MobileControls.Image image = CreateWebPartIcon(WebPartIconLink.NoLink);
		image.BreakAfter = false;
		Controls.Add(image);
		Controls.Add(CreateWebPartLabel());
		System.Web.UI.MobileControls.Label label = new System.Web.UI.MobileControls.Label();
		label.Text = ex.Message;
		label.ForeColor = Color.Red;
		System.Web.UI.MobileControls.Label child = label;
		Controls.Add(child);
	}

	private void CreateSafeControlErrorLabel()
	{
		if (null != GetType())
		{
			string text = GetType().ToString();
			string text2 = WebPartPageResource.GetString("UnsafeMobileRenderingAdapter", text);
			System.Web.UI.MobileControls.Label label = new System.Web.UI.MobileControls.Label();
			label.Text = text2;
			label.ForeColor = Color.Red;
			Controls.Add(label);
		}
	}

	private WebPartMobileContentPanel RetrieveWebPartPanel()
	{
		if (MobilePage.ActiveForm == null)
		{
			return null;
		}
		Control control = SPMobileUtility.FindControl(ContentPanelId, MobilePage.ActiveForm);
		return control as WebPartMobileContentPanel;
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	private System.Web.UI.MobileControls.Panel RetrieveWikiWebPartPanel()
	{
		string id = Control.ID.Replace("g_", "div_");
		Control parent = RetrieveWebPartPanel();
		Control control = SPMobileUtility.FindControl(id, parent);
		return control as System.Web.UI.MobileControls.Panel;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Dispose()
	{
		Dispose(isDisposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool isDisposing)
	{
		if (!hasBeenDisposed && isDisposing)
		{
			if (m_summaryViewContainer != null)
			{
				m_summaryViewContainer.Dispose();
			}
			if (m_detailViewContainer != null)
			{
				m_detailViewContainer.Dispose();
			}
			if (m_summaryViewContainerForFullBrowser != null)
			{
				m_summaryViewContainerForFullBrowser.Dispose();
			}
			if (m_detailViewContainerForFullBrowser != null)
			{
				m_detailViewContainerForFullBrowser.Dispose();
			}
		}
		hasBeenDisposed = true;
	}

	protected virtual void CreateControlsForDetailViewAdv()
	{
		System.Web.UI.WebControls.Label child = CreateWebPartLabelAdv();
		System.Web.UI.WebControls.Label label = new System.Web.UI.WebControls.Label();
		label.Text = WebPartPageResource.GetString("MobileDetailViewNotImplemented");
		Controls.Add(child);
		Controls.Add(new Literal
		{
			Text = "<br />"
		});
		Controls.Add(label);
	}

	protected virtual void CreateControlsForSummaryViewAdv()
	{
		System.Web.UI.WebControls.Label child = CreateWebPartLabelAdv();
		Controls.Add(child);
		Controls.Add(new Literal
		{
			Text = "<br />"
		});
	}

	protected System.Web.UI.WebControls.Label CreateWebPartLabelAdv()
	{
		System.Web.UI.WebControls.Label label = new System.Web.UI.WebControls.Label();
		label.Text = WebPartTitle;
		label.CssClass = "mb-wp-title-text";
		return label;
	}

	protected System.Web.UI.WebControls.Image CreateWebPartIconAdv(WebPartIconLink linkType)
	{
		if (MobileWebPage.SupportsExpandCollapse)
		{
			return CreateWebPartIconForFullBrowserAdv(linkType);
		}
		return CreateWebPartIconForMobileAdv(linkType);
	}

	private System.Web.UI.WebControls.Image CreateWebPartIconForFullBrowserAdv(WebPartIconLink linkType)
	{
		System.Web.UI.WebControls.Image image = new System.Web.UI.WebControls.Image();
		switch (linkType)
		{
		case WebPartIconLink.LinkToSummaryView:
			if (m_currentContainerType == ControlContainerType.DetailViewForFullBrowser)
			{
				image.ImageUrl = SPHttpUtility.HtmlUrlAttributeEncode(DetailViewTitleIconUrl);
			}
			break;
		case WebPartIconLink.LinkToDetailView:
			if (m_currentContainerType == ControlContainerType.SummaryViewForFullBrowser)
			{
				image.ImageUrl = SPHttpUtility.HtmlUrlAttributeEncode(SummaryViewTitleIconUrl);
			}
			break;
		case WebPartIconLink.NoLink:
			image.ImageUrl = SPHttpUtility.HtmlUrlAttributeEncode(TitleIconUrl);
			break;
		}
		return image;
	}

	private System.Web.UI.WebControls.Image CreateWebPartIconForMobileAdv(WebPartIconLink linkType)
	{
		System.Web.UI.WebControls.Image image = new System.Web.UI.WebControls.Image();
		switch (linkType)
		{
		case WebPartIconLink.LinkToSummaryView:
			image.ImageUrl = SPHttpUtility.HtmlUrlAttributeEncode(DetailViewTitleIconUrl);
			break;
		case WebPartIconLink.LinkToDetailView:
			image.ImageUrl = SPHttpUtility.HtmlUrlAttributeEncode(SummaryViewTitleIconUrl);
			break;
		case WebPartIconLink.NoLink:
			image.ImageUrl = SPHttpUtility.HtmlUrlAttributeEncode(TitleIconUrl);
			break;
		}
		return image;
	}

	private void CreateChildControlsForMobileAdv()
	{
		if (WebPartPagePanel == null)
		{
			return;
		}
		bool flag = !string.IsNullOrEmpty(MobileWebPage.SelectedWebPartId);
		if (IsSafeControlAdapter && flag)
		{
			SetCurrentControlContainer(ControlContainerType.DetailView);
			try
			{
				CreateControlsForDetailView();
			}
			catch (Exception ex)
			{
				CreateControlsForErrorAdv(ex);
			}
			if (m_detailViewContainer != null)
			{
				WebPartPagePanel.Controls.Add(m_detailViewContainer);
			}
			return;
		}
		SetCurrentControlContainer(ControlContainerType.SummaryView);
		if (!IsSafeControlAdapter)
		{
			CreateSafeControlErrorLabelAdv();
		}
		else if (!flag)
		{
			try
			{
				CreateControlsForSummaryViewAdv();
			}
			catch (Exception ex2)
			{
				CreateControlsForErrorAdv(ex2);
			}
		}
		if (m_summaryViewContainer != null)
		{
			WebPartPagePanel.Controls.Add(m_summaryViewContainer);
			WebPartPagePanel.Controls.Add(new Microsoft.SharePoint.Mobile.WebControls.SPMobileLabel
			{
				Text = string.Empty
			});
		}
	}

	private void CreateChildControlsForFullBrowserAdv()
	{
		if (WebPartPagePanel == null)
		{
			return;
		}
		SetCurrentControlContainer(ControlContainerType.SummaryViewForFullBrowser);
		if (!IsSafeControlAdapter)
		{
			CreateSafeControlErrorLabelAdv();
			WebPartPagePanel.Controls.Add(m_summaryViewContainerForFullBrowser);
			return;
		}
		try
		{
			CreateControlsForSummaryViewAdv();
		}
		catch (Exception ex)
		{
			CreateControlsForErrorAdv(ex);
		}
		if (m_summaryViewContainerForFullBrowser != null && string.Compare(m_summaryViewContainerForFullBrowser.Style["display"], "none", StringComparison.Ordinal) != 0)
		{
			WebPartPagePanel.Controls.Add(m_summaryViewContainerForFullBrowser);
			WebPartPagePanel.Controls.Add(new Literal
			{
				Text = "<br />"
			});
		}
		SetCurrentControlContainer(ControlContainerType.DetailViewForFullBrowser);
		try
		{
			CreateControlsForDetailViewAdv();
		}
		catch (Exception ex2)
		{
			CreateControlsForErrorAdv(ex2);
		}
		if (m_detailViewContainerForFullBrowser != null && string.Compare(m_detailViewContainerForFullBrowser.Style["display"], "none", StringComparison.Ordinal) != 0)
		{
			WebPartPagePanel.Controls.Add(m_detailViewContainerForFullBrowser);
			WebPartPagePanel.Controls.Add(new Literal
			{
				Text = "<br />"
			});
		}
	}

	private WebPartMobileWebPagePanel RetrieveWebPartPanelAdv()
	{
		if (MobileWebPage.Form == null)
		{
			return null;
		}
		Control control = SPMobileUtility.FindControl(ContentPanelId, MobileWebPage.Form);
		return control as WebPartMobileWebPagePanel;
	}

	private System.Web.UI.WebControls.Panel RetrieveWikiWebPartPanelAdv()
	{
		string id = Control.ID.Replace("g_", "div_");
		Control parent = RetrieveWebPartPanelAdv();
		Control control = SPMobileUtility.FindControl(id, parent);
		return control as System.Web.UI.WebControls.Panel;
	}

	private void CreateControlsForErrorAdv(Exception ex)
	{
		if (ex == null)
		{
			throw new ArgumentNullException("ex");
		}
		Controls.Clear();
		Controls.Add(CreateWebPartLabelAdv());
		Controls.Add(new Literal
		{
			Text = "<br />"
		});
		System.Web.UI.WebControls.Label label = new System.Web.UI.WebControls.Label();
		label.Text = ex.Message;
		label.ForeColor = Color.Red;
		System.Web.UI.WebControls.Label child = label;
		Controls.Add(child);
	}

	private void CreateSafeControlErrorLabelAdv()
	{
		if (null != GetType())
		{
			string text = GetType().ToString();
			string text2 = WebPartPageResource.GetString("UnsafeMobileRenderingAdapter", text);
			System.Web.UI.WebControls.Label label = new System.Web.UI.WebControls.Label();
			label.Text = text2;
			label.ForeColor = Color.Red;
			Controls.Add(label);
		}
	}
}
