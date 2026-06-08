using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Mobile.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class WebPartMobileWebPage : SPMobilePage
{
	private IList<System.Web.UI.WebControls.WebParts.WebPart> m_mobileWebParts;

	private string m_selectedWebPartId = string.Empty;

	private SPLimitedWebPartManager m_targetWebPartManager;

	internal SPListItem m_targetItem;

	private bool m_validItemFromUrl = true;

	private string m_targetWebPartPageTitle = string.Empty;

	private string m_targetWebPartPageUrl = string.Empty;

	private SPWeb m_currentWeb;

	private IList<System.Web.UI.WebControls.WebParts.WebPart> MobileWebParts
	{
		get
		{
			if (m_mobileWebParts == null)
			{
				m_mobileWebParts = WebPartMobileUtility.GetWebPartsInMobilePage(TargetWebPartManager.WebPartManager, RenderClosedWebParts);
			}
			return m_mobileWebParts;
		}
	}

	internal bool IsDetailViewPage
	{
		get
		{
			if (!SupportsExpandCollapse)
			{
				return !string.IsNullOrEmpty(SelectedWebPartId);
			}
			return false;
		}
	}

	internal virtual string RedirectUrl => SPMobileUtility.GetPageUrl(SPMobileUtility.GetHomePageFileNameForVersion(SPUtility.ContextCompatibilityLevel), TargetWebPartManager.Web);

	internal virtual bool RedirectIfNoWebParts => true;

	internal virtual bool RenderClosedWebParts => false;

	internal bool SupportsExpandCollapse => false;

	private bool ExpandCollapseDisabled => false;

	private bool SupportsEcmaScript => false;

	internal string SelectedWebPartId
	{
		get
		{
			if (string.IsNullOrEmpty(m_selectedWebPartId))
			{
				string webPartIdKey = WebPartMobileUtility.WebPartIdKey;
				m_selectedWebPartId = SPMobileUtility.GetUrlKeyValue(Context, webPartIdKey);
			}
			return m_selectedWebPartId;
		}
	}

	internal SPLimitedWebPartManager TargetWebPartManager
	{
		get
		{
			if (m_targetWebPartManager == null)
			{
				PersonalizationScope pageScope = SPMobileUtility.GetPageScope(Context);
				m_targetWebPartManager = CurrentWeb.GetLimitedWebPartManager(TargetWebPartPageUrl, pageScope);
			}
			return m_targetWebPartManager;
		}
	}

	internal virtual SPListItem TargetItem
	{
		get
		{
			if (m_targetItem == null && m_validItemFromUrl)
			{
				try
				{
					m_targetItem = CurrentWeb.GetListItemFields(TargetWebPartPageUrl, "Title", "WikiField");
				}
				catch (FileNotFoundException)
				{
				}
				if (m_targetItem == null)
				{
					m_validItemFromUrl = false;
				}
			}
			return m_targetItem;
		}
	}

	public string TargetWebPartPageTitle
	{
		get
		{
			if (string.IsNullOrEmpty(m_targetWebPartPageTitle))
			{
				if (TargetItem != null && (SPContext.Current == null || (!SPContext.Current.IsWebWelcomePage && (SPContext.Current.MobileContext == null || !TargetItem.Url.Equals(SPMobileUtility.GetWelcomePageUrl(CurrentWeb), StringComparison.OrdinalIgnoreCase)))))
				{
					string ellipsisString = SPMobileUtility.GetEllipsisString(TargetItem.ParentList.Title, ListTitleLimit);
					string text = SPResource.GetString(CultureInfo.CurrentCulture, "MobileTitleSeparator");
					string text2 = TargetItem.DisplayName;
					if (text2.Equals(SPResource.GetString(CultureInfo.CurrentCulture, "NoTitle"), StringComparison.Ordinal))
					{
						text2 = Path.GetFileNameWithoutExtension(TargetItem.Name);
					}
					text2 = SPMobileUtility.GetEllipsisString(text2, ListItemTitleLimit);
					m_targetWebPartPageTitle = ellipsisString + text + text2;
				}
				if (string.IsNullOrEmpty(m_targetWebPartPageTitle))
				{
					m_targetWebPartPageTitle = SPMobileUtility.GetEllipsisString(CurrentWeb.Title, WebTitleLimit);
				}
			}
			return m_targetWebPartPageTitle;
		}
		set
		{
			m_targetWebPartPageTitle = value;
		}
	}

	private int WebTitleLimit => SPMobileUtility.GetMobileConfigValueAsInt(TargetWebPartManager.Web, "mobile_webtitlelimit");

	private int ListTitleLimit => SPMobileUtility.GetWebConfigValueAsInt("mobile_listtitlelimit");

	private int ListItemTitleLimit => SPMobileUtility.GetMobileConfigValueAsInt(TargetWebPartManager.Web, "mobile_itemtitlelimit");

	internal string TargetWebPartPageUrl
	{
		get
		{
			if (string.IsNullOrEmpty(m_targetWebPartPageUrl))
			{
				m_targetWebPartPageUrl = WebPartMobileUtility.GetTargetWebPartPageUrl();
			}
			return m_targetWebPartPageUrl;
		}
	}

	internal SPWeb CurrentWeb
	{
		get
		{
			if (m_currentWeb == null)
			{
				m_currentWeb = SPControl.GetContextWeb(Context);
				if (m_currentWeb == null)
				{
					ULS.SendTraceTag(799306u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "WebPartMobilePage.CurrentWeb: {0} is null.", m_currentWeb);
					throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "NoWebException"));
				}
			}
			return m_currentWeb;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		if (TargetWebPartManager == null || TargetWebPartManager.WebPartManager == null)
		{
			return;
		}
		base.InitComplete += TargetWebPartManager.WebPartManager.OnPageLoadComplete;
		base.OnInit(e);
		if (IsDetailViewPage)
		{
			AddWebPartToChildControls(TargetWebPartManager, SelectedWebPartId);
			return;
		}
		foreach (System.Web.UI.WebControls.WebParts.WebPart mobileWebPart in MobileWebParts)
		{
			base.Form.Controls.Add(mobileWebPart);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (MobileWebParts.Count == 0)
		{
			System.Web.UI.WebControls.WebParts.WebPart firstPCWebpart = WebPartMobileUtility.GetFirstPCWebpart(TargetWebPartManager.WebPartManager);
			if (firstPCWebpart != null)
			{
				string text = string.Format(CultureInfo.InvariantCulture, (string)HttpContext.GetGlobalResourceObject("wss", "mobile_SharePoint_Home_NoSupportedApp", CultureInfo.CurrentUICulture), new object[1] { SPHttpUtility.HtmlEncode(firstPCWebpart.Title) });
				LiteralControl child = new LiteralControl(text);
				SPMobilePanel sPMobilePanel = new SPMobilePanel();
				sPMobilePanel.CssClass = "mb-wp-noApp";
				sPMobilePanel.Controls.Add(child);
				base.Form.Controls.Add(sPMobilePanel);
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInitComplete(EventArgs e)
	{
		TargetWebPartManager.WebPartManager.ActivateConnectionsOnDemand();
		base.OnInitComplete(e);
	}

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	private void AddWebPartToChildControls(SPLimitedWebPartManager manager, string webPartId)
	{
		if (manager == null)
		{
			throw new ArgumentNullException("manager");
		}
		if (!string.IsNullOrEmpty(webPartId))
		{
			System.Web.UI.WebControls.WebParts.WebPart webPart = manager.WebParts[webPartId];
			if (webPart != null && manager.SupportsMobileRendering(webPart))
			{
				base.Form.Controls.Add(webPart);
			}
		}
	}
}
