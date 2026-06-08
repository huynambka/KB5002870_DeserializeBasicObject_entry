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

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x020025CB RID: 9675
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class WebPartMobileWebPage : SPMobilePage
	{
		// Token: 0x0601796A RID: 96618 RVA: 0x008F9E08 File Offset: 0x008F8008
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			if (this.TargetWebPartManager == null || this.TargetWebPartManager.WebPartManager == null)
			{
				return;
			}
			base.InitComplete += this.TargetWebPartManager.WebPartManager.OnPageLoadComplete;
			base.OnInit(e);
			if (this.IsDetailViewPage)
			{
				this.AddWebPartToChildControls(this.TargetWebPartManager, this.SelectedWebPartId);
				return;
			}
			foreach (WebPart webPart in this.MobileWebParts)
			{
				base.Form.Controls.Add(webPart);
			}
		}

		// Token: 0x17007138 RID: 28984
		// (get) Token: 0x0601796B RID: 96619 RVA: 0x008F9EB4 File Offset: 0x008F80B4
		private IList<WebPart> MobileWebParts
		{
			get
			{
				if (this.m_mobileWebParts == null)
				{
					this.m_mobileWebParts = WebPartMobileUtility.GetWebPartsInMobilePage(this.TargetWebPartManager.WebPartManager, this.RenderClosedWebParts);
				}
				return this.m_mobileWebParts;
			}
		}

		// Token: 0x0601796C RID: 96620 RVA: 0x008F9EE0 File Offset: 0x008F80E0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.MobileWebParts.Count == 0)
			{
				WebPart firstPCWebpart = WebPartMobileUtility.GetFirstPCWebpart(this.TargetWebPartManager.WebPartManager);
				if (firstPCWebpart != null)
				{
					string text = string.Format(CultureInfo.InvariantCulture, (string)HttpContext.GetGlobalResourceObject("wss", "mobile_SharePoint_Home_NoSupportedApp", CultureInfo.CurrentUICulture), new object[] { SPHttpUtility.HtmlEncode(firstPCWebpart.Title) });
					LiteralControl literalControl = new LiteralControl(text);
					SPMobilePanel spmobilePanel = new SPMobilePanel();
					spmobilePanel.CssClass = "mb-wp-noApp";
					spmobilePanel.Controls.Add(literalControl);
					base.Form.Controls.Add(spmobilePanel);
				}
			}
		}

		// Token: 0x0601796D RID: 96621 RVA: 0x008F9F8A File Offset: 0x008F818A
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInitComplete(EventArgs e)
		{
			this.TargetWebPartManager.WebPartManager.ActivateConnectionsOnDemand();
			base.OnInitComplete(e);
		}

		// Token: 0x17007139 RID: 28985
		// (get) Token: 0x0601796E RID: 96622 RVA: 0x008F9FA3 File Offset: 0x008F81A3
		internal bool IsDetailViewPage
		{
			get
			{
				return !this.SupportsExpandCollapse && !string.IsNullOrEmpty(this.SelectedWebPartId);
			}
		}

		// Token: 0x1700713A RID: 28986
		// (get) Token: 0x0601796F RID: 96623 RVA: 0x008F9FBD File Offset: 0x008F81BD
		internal virtual string RedirectUrl
		{
			get
			{
				return SPMobileUtility.GetPageUrl(SPMobileUtility.GetHomePageFileNameForVersion(SPUtility.ContextCompatibilityLevel), this.TargetWebPartManager.Web);
			}
		}

		// Token: 0x1700713B RID: 28987
		// (get) Token: 0x06017970 RID: 96624 RVA: 0x008F9FD9 File Offset: 0x008F81D9
		internal virtual bool RedirectIfNoWebParts
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700713C RID: 28988
		// (get) Token: 0x06017971 RID: 96625 RVA: 0x008F9FDC File Offset: 0x008F81DC
		internal virtual bool RenderClosedWebParts
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700713D RID: 28989
		// (get) Token: 0x06017972 RID: 96626 RVA: 0x008F9FDF File Offset: 0x008F81DF
		internal bool SupportsExpandCollapse
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700713E RID: 28990
		// (get) Token: 0x06017973 RID: 96627 RVA: 0x008F9FE2 File Offset: 0x008F81E2
		private bool ExpandCollapseDisabled
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700713F RID: 28991
		// (get) Token: 0x06017974 RID: 96628 RVA: 0x008F9FE5 File Offset: 0x008F81E5
		private bool SupportsEcmaScript
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17007140 RID: 28992
		// (get) Token: 0x06017975 RID: 96629 RVA: 0x008F9FE8 File Offset: 0x008F81E8
		internal string SelectedWebPartId
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_selectedWebPartId))
				{
					string webPartIdKey = WebPartMobileUtility.WebPartIdKey;
					this.m_selectedWebPartId = SPMobileUtility.GetUrlKeyValue(this.Context, webPartIdKey);
				}
				return this.m_selectedWebPartId;
			}
		}

		// Token: 0x17007141 RID: 28993
		// (get) Token: 0x06017976 RID: 96630 RVA: 0x008FA020 File Offset: 0x008F8220
		internal SPLimitedWebPartManager TargetWebPartManager
		{
			get
			{
				if (this.m_targetWebPartManager == null)
				{
					PersonalizationScope pageScope = SPMobileUtility.GetPageScope(this.Context);
					this.m_targetWebPartManager = this.CurrentWeb.GetLimitedWebPartManager(this.TargetWebPartPageUrl, pageScope);
				}
				return this.m_targetWebPartManager;
			}
		}

		// Token: 0x17007142 RID: 28994
		// (get) Token: 0x06017977 RID: 96631 RVA: 0x008FA060 File Offset: 0x008F8260
		internal virtual SPListItem TargetItem
		{
			get
			{
				if (this.m_targetItem == null && this.m_validItemFromUrl)
				{
					try
					{
						this.m_targetItem = this.CurrentWeb.GetListItemFields(this.TargetWebPartPageUrl, new string[] { "Title", "WikiField" });
					}
					catch (FileNotFoundException)
					{
					}
					if (this.m_targetItem == null)
					{
						this.m_validItemFromUrl = false;
					}
				}
				return this.m_targetItem;
			}
		}

		// Token: 0x17007143 RID: 28995
		// (get) Token: 0x06017978 RID: 96632 RVA: 0x008FA0D8 File Offset: 0x008F82D8
		// (set) Token: 0x06017979 RID: 96633 RVA: 0x008FA202 File Offset: 0x008F8402
		public string TargetWebPartPageTitle
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_targetWebPartPageTitle))
				{
					if (this.TargetItem != null && (SPContext.Current == null || (!SPContext.Current.IsWebWelcomePage && (SPContext.Current.MobileContext == null || !this.TargetItem.Url.Equals(SPMobileUtility.GetWelcomePageUrl(this.CurrentWeb), StringComparison.OrdinalIgnoreCase)))))
					{
						string ellipsisString = SPMobileUtility.GetEllipsisString(this.TargetItem.ParentList.Title, this.ListTitleLimit);
						string @string = SPResource.GetString(CultureInfo.CurrentCulture, "MobileTitleSeparator", new object[0]);
						string text = this.TargetItem.DisplayName;
						if (text.Equals(SPResource.GetString(CultureInfo.CurrentCulture, "NoTitle", new object[0]), StringComparison.Ordinal))
						{
							text = Path.GetFileNameWithoutExtension(this.TargetItem.Name);
						}
						text = SPMobileUtility.GetEllipsisString(text, this.ListItemTitleLimit);
						this.m_targetWebPartPageTitle = ellipsisString + @string + text;
					}
					if (string.IsNullOrEmpty(this.m_targetWebPartPageTitle))
					{
						this.m_targetWebPartPageTitle = SPMobileUtility.GetEllipsisString(this.CurrentWeb.Title, this.WebTitleLimit);
					}
				}
				return this.m_targetWebPartPageTitle;
			}
			set
			{
				this.m_targetWebPartPageTitle = value;
			}
		}

		// Token: 0x17007144 RID: 28996
		// (get) Token: 0x0601797A RID: 96634 RVA: 0x008FA20B File Offset: 0x008F840B
		private int WebTitleLimit
		{
			get
			{
				return SPMobileUtility.GetMobileConfigValueAsInt(this.TargetWebPartManager.Web, "mobile_webtitlelimit");
			}
		}

		// Token: 0x17007145 RID: 28997
		// (get) Token: 0x0601797B RID: 96635 RVA: 0x008FA222 File Offset: 0x008F8422
		private int ListTitleLimit
		{
			get
			{
				return SPMobileUtility.GetWebConfigValueAsInt("mobile_listtitlelimit");
			}
		}

		// Token: 0x17007146 RID: 28998
		// (get) Token: 0x0601797C RID: 96636 RVA: 0x008FA22E File Offset: 0x008F842E
		private int ListItemTitleLimit
		{
			get
			{
				return SPMobileUtility.GetMobileConfigValueAsInt(this.TargetWebPartManager.Web, "mobile_itemtitlelimit");
			}
		}

		// Token: 0x17007147 RID: 28999
		// (get) Token: 0x0601797D RID: 96637 RVA: 0x008FA245 File Offset: 0x008F8445
		internal string TargetWebPartPageUrl
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_targetWebPartPageUrl))
				{
					this.m_targetWebPartPageUrl = WebPartMobileUtility.GetTargetWebPartPageUrl();
				}
				return this.m_targetWebPartPageUrl;
			}
		}

		// Token: 0x17007148 RID: 29000
		// (get) Token: 0x0601797E RID: 96638 RVA: 0x008FA268 File Offset: 0x008F8468
		internal SPWeb CurrentWeb
		{
			get
			{
				if (this.m_currentWeb == null)
				{
					this.m_currentWeb = SPControl.GetContextWeb(this.Context);
					if (this.m_currentWeb == null)
					{
						ULS.SendTraceTag(799306U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "WebPartMobilePage.CurrentWeb: {0} is null.", new object[] { this.m_currentWeb });
						throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "NoWebException", new object[0]));
					}
				}
				return this.m_currentWeb;
			}
		}

		// Token: 0x0601797F RID: 96639 RVA: 0x008FA2E0 File Offset: 0x008F84E0
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		private void AddWebPartToChildControls(SPLimitedWebPartManager manager, string webPartId)
		{
			if (manager == null)
			{
				throw new ArgumentNullException("manager");
			}
			if (!string.IsNullOrEmpty(webPartId))
			{
				WebPart webPart = manager.WebParts[webPartId];
				if (webPart != null && manager.SupportsMobileRendering(webPart))
				{
					base.Form.Controls.Add(webPart);
				}
			}
		}

		// Token: 0x0400F263 RID: 62051
		private IList<WebPart> m_mobileWebParts;

		// Token: 0x0400F264 RID: 62052
		private string m_selectedWebPartId = string.Empty;

		// Token: 0x0400F265 RID: 62053
		private SPLimitedWebPartManager m_targetWebPartManager;

		// Token: 0x0400F266 RID: 62054
		internal SPListItem m_targetItem;

		// Token: 0x0400F267 RID: 62055
		private bool m_validItemFromUrl = true;

		// Token: 0x0400F268 RID: 62056
		private string m_targetWebPartPageTitle = string.Empty;

		// Token: 0x0400F269 RID: 62057
		private string m_targetWebPartPageUrl = string.Empty;

		// Token: 0x0400F26A RID: 62058
		private SPWeb m_currentWeb;
	}
}
