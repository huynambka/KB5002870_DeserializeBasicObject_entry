using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025B4 RID: 9652
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileSwitchPageViewNavigation : SPMobileListViewNavigation
	{
		// Token: 0x17007115 RID: 28949
		// (get) Token: 0x06017912 RID: 96530 RVA: 0x008F8AE4 File Offset: 0x008F6CE4
		// (set) Token: 0x06017913 RID: 96531 RVA: 0x008F8AEC File Offset: 0x008F6CEC
		public SPMobilePageViewMode ViewMode
		{
			get
			{
				return this.m_viewMode;
			}
			set
			{
				this.m_viewMode = value;
			}
		}

		// Token: 0x17007116 RID: 28950
		// (get) Token: 0x06017914 RID: 96532 RVA: 0x008F8AF8 File Offset: 0x008F6CF8
		public override string Text
		{
			get
			{
				if (this.ViewMode == SPMobilePageViewMode.Detail)
				{
					return SPResource.GetString(CultureInfo.CurrentUICulture, "MobileDetailViewNavigationText", new object[0]);
				}
				if (this.ViewMode == SPMobilePageViewMode.Thumbnail)
				{
					return SPResource.GetString(CultureInfo.CurrentUICulture, "MobileThumbnailViewNavigationText", new object[0]);
				}
				return SPResource.GetString(CultureInfo.CurrentUICulture, "MobileSimpleViewNavigationText", new object[0]);
			}
		}

		// Token: 0x17007117 RID: 28951
		// (get) Token: 0x06017915 RID: 96533 RVA: 0x008F8B58 File Offset: 0x008F6D58
		protected override bool DisplayNavigation
		{
			get
			{
				return this.ViewMode != (SPMobilePageViewMode)SPMobileUtility.GetViewMode();
			}
		}

		// Token: 0x06017916 RID: 96534 RVA: 0x008F8B6C File Offset: 0x008F6D6C
		protected override string GenerateUrl()
		{
			string text = base.GenerateUrl();
			if (string.IsNullOrEmpty(text))
			{
				return string.Empty;
			}
			if (this.ViewMode != SPMobilePageViewMode.Simple)
			{
				text = SPMobileUtility.AppendViewModeQueryString(text, this.ViewMode);
			}
			int urlKeyValueAsInt = SPMobileUtility.GetUrlKeyValueAsInt(this.Context, "PageFirstRow");
			if (urlKeyValueAsInt > 0)
			{
				text = SPMobileUtility.AppendQueryString(text, "PageFirstRow", urlKeyValueAsInt.ToString(CultureInfo.CurrentCulture));
			}
			return text;
		}

		// Token: 0x0400F25C RID: 62044
		private SPMobilePageViewMode m_viewMode;
	}
}
