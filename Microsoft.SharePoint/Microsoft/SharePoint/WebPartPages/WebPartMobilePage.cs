using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x020026AC RID: 9900
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public class WebPartMobilePage : SPMobilePage
	{
		// Token: 0x06017E5E RID: 97886 RVA: 0x0090B2E8 File Offset: 0x009094E8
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
				base.ActiveForm.Controls.Add(webPart);
			}
		}

		// Token: 0x1700737E RID: 29566
		// (get) Token: 0x06017E5F RID: 97887 RVA: 0x0090B394 File Offset: 0x00909594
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

		// Token: 0x06017E60 RID: 97888 RVA: 0x0090B3C0 File Offset: 0x009095C0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.MobileWebParts.Count == 0 && this.RedirectIfNoWebParts)
			{
				SPMobileUtility.Redirect(this.RedirectUrl, SPRedirectFlags.DoNotEncodeUrl, this.Context);
			}
		}

		// Token: 0x06017E61 RID: 97889 RVA: 0x0090B3F2 File Offset: 0x009095F2
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInitComplete(EventArgs e)
		{
			this.TargetWebPartManager.WebPartManager.ActivateConnectionsOnDemand();
			base.OnInitComplete(e);
		}

		// Token: 0x1700737F RID: 29567
		// (get) Token: 0x06017E62 RID: 97890 RVA: 0x0090B40B File Offset: 0x0090960B
		internal bool IsDetailViewPage
		{
			get
			{
				return !this.SupportsExpandCollapse && !string.IsNullOrEmpty(this.SelectedWebPartId);
			}
		}

		// Token: 0x17007380 RID: 29568
		// (get) Token: 0x06017E63 RID: 97891 RVA: 0x0090B425 File Offset: 0x00909625
		internal virtual string RedirectUrl
		{
			get
			{
				return SPMobileUtility.GetPageUrl("mbllists.aspx", this.TargetWebPartManager.Web);
			}
		}

		// Token: 0x17007381 RID: 29569
		// (get) Token: 0x06017E64 RID: 97892 RVA: 0x0090B43C File Offset: 0x0090963C
		internal virtual bool RedirectIfNoWebParts
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17007382 RID: 29570
		// (get) Token: 0x06017E65 RID: 97893 RVA: 0x0090B43F File Offset: 0x0090963F
		internal virtual bool RenderClosedWebParts
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17007383 RID: 29571
		// (get) Token: 0x06017E66 RID: 97894 RVA: 0x0090B444 File Offset: 0x00909644
		internal bool SupportsExpandCollapse
		{
			get
			{
				if (this.m_supportsExpandCollapse == null && base.Capability != null)
				{
					this.m_supportsExpandCollapse = new bool?(!this.ExpandCollapseDisabled && base.Capability.SupportsCss && this.SupportsEcmaScript);
				}
				return this.m_supportsExpandCollapse.Value;
			}
		}

		// Token: 0x17007384 RID: 29572
		// (get) Token: 0x06017E67 RID: 97895 RVA: 0x0090B49C File Offset: 0x0090969C
		private bool ExpandCollapseDisabled
		{
			get
			{
				string webPartMobileExpandCollapseDisabled = WebPartMobileUtility.WebPartMobileExpandCollapseDisabled;
				string text = base.Capability[webPartMobileExpandCollapseDisabled];
				return SPUtility.StsCompareStrings(text, bool.TrueString);
			}
		}

		// Token: 0x17007385 RID: 29573
		// (get) Token: 0x06017E68 RID: 97896 RVA: 0x0090B4C8 File Offset: 0x009096C8
		private bool SupportsEcmaScript
		{
			get
			{
				Version ecmaScriptVersion = base.Capability.EcmaScriptVersion;
				return null != ecmaScriptVersion && ecmaScriptVersion.Major >= 1;
			}
		}

		// Token: 0x17007386 RID: 29574
		// (get) Token: 0x06017E69 RID: 97897 RVA: 0x0090B4F8 File Offset: 0x009096F8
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

		// Token: 0x17007387 RID: 29575
		// (get) Token: 0x06017E6A RID: 97898 RVA: 0x0090B530 File Offset: 0x00909730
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

		// Token: 0x17007388 RID: 29576
		// (get) Token: 0x06017E6B RID: 97899 RVA: 0x0090B570 File Offset: 0x00909770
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

		// Token: 0x17007389 RID: 29577
		// (get) Token: 0x06017E6C RID: 97900 RVA: 0x0090B5E8 File Offset: 0x009097E8
		// (set) Token: 0x06017E6D RID: 97901 RVA: 0x0090B6B2 File Offset: 0x009098B2
		public string TargetWebPartPageTitle
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_targetWebPartPageTitle))
				{
					if (this.TargetItem != null)
					{
						string ellipsisString = SPMobileUtility.GetEllipsisString(this.TargetItem.ParentList.Title, this.ListTitleLimit);
						string @string = SPResource.GetString("MobileTitleSeparator", new object[0]);
						string text = this.TargetItem.DisplayName;
						if (text.Equals(SPResource.GetString("NoTitle", new object[0]), StringComparison.Ordinal))
						{
							text = Path.GetFileNameWithoutExtension(this.TargetItem.Name);
						}
						text = SPMobileUtility.GetEllipsisString(text, this.ListItemTitleLimit);
						this.m_targetWebPartPageTitle = ellipsisString + @string + text;
					}
					else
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

		// Token: 0x1700738A RID: 29578
		// (get) Token: 0x06017E6E RID: 97902 RVA: 0x0090B6BB File Offset: 0x009098BB
		private int WebTitleLimit
		{
			get
			{
				return SPMobileUtility.GetMobileConfigValueAsInt(this.TargetWebPartManager.Web, "mobile_webtitlelimit");
			}
		}

		// Token: 0x1700738B RID: 29579
		// (get) Token: 0x06017E6F RID: 97903 RVA: 0x0090B6D2 File Offset: 0x009098D2
		private int ListTitleLimit
		{
			get
			{
				return SPMobileUtility.GetMobileConfigValueAsInt(this.TargetWebPartManager.Web, "mobile_listtitlelimit");
			}
		}

		// Token: 0x1700738C RID: 29580
		// (get) Token: 0x06017E70 RID: 97904 RVA: 0x0090B6E9 File Offset: 0x009098E9
		private int ListItemTitleLimit
		{
			get
			{
				return SPMobileUtility.GetMobileConfigValueAsInt(this.TargetWebPartManager.Web, "mobile_itemtitlelimit");
			}
		}

		// Token: 0x1700738D RID: 29581
		// (get) Token: 0x06017E71 RID: 97905 RVA: 0x0090B700 File Offset: 0x00909900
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

		// Token: 0x1700738E RID: 29582
		// (get) Token: 0x06017E72 RID: 97906 RVA: 0x0090B720 File Offset: 0x00909920
		internal SPWeb CurrentWeb
		{
			get
			{
				if (this.m_currentWeb == null)
				{
					this.m_currentWeb = SPControl.GetContextWeb(this.Context);
					if (this.m_currentWeb == null)
					{
						ULS.SendTraceTag(1702326328U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "WebPartMobilePage.CurrentWeb: {0} is null.", new object[] { this.m_currentWeb });
						throw new SPException(SPResource.GetString("NoWebException", new object[0]));
					}
				}
				return this.m_currentWeb;
			}
		}

		// Token: 0x06017E73 RID: 97907 RVA: 0x0090B794 File Offset: 0x00909994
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
					base.ActiveForm.Controls.Add(webPart);
				}
			}
		}

		// Token: 0x0400F34E RID: 62286
		private IList<WebPart> m_mobileWebParts;

		// Token: 0x0400F34F RID: 62287
		private bool? m_supportsExpandCollapse;

		// Token: 0x0400F350 RID: 62288
		private string m_selectedWebPartId = string.Empty;

		// Token: 0x0400F351 RID: 62289
		private SPLimitedWebPartManager m_targetWebPartManager;

		// Token: 0x0400F352 RID: 62290
		internal SPListItem m_targetItem;

		// Token: 0x0400F353 RID: 62291
		private bool m_validItemFromUrl = true;

		// Token: 0x0400F354 RID: 62292
		private string m_targetWebPartPageTitle = string.Empty;

		// Token: 0x0400F355 RID: 62293
		private string m_targetWebPartPageUrl = string.Empty;

		// Token: 0x0400F356 RID: 62294
		private SPWeb m_currentWeb;
	}
}
