using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x0200267E RID: 9854
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileSwitchPageViewNavigation : SPMobileListViewNavigation
	{
		// Token: 0x17007314 RID: 29460
		// (get) Token: 0x06017D76 RID: 97654 RVA: 0x009085BD File Offset: 0x009067BD
		// (set) Token: 0x06017D77 RID: 97655 RVA: 0x009085C5 File Offset: 0x009067C5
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

		// Token: 0x17007315 RID: 29461
		// (get) Token: 0x06017D78 RID: 97656 RVA: 0x009085D0 File Offset: 0x009067D0
		public override string Text
		{
			get
			{
				if (this.ViewMode == SPMobilePageViewMode.Detail)
				{
					return SPResource.GetString("MobileDetailViewNavigationText", new object[0]);
				}
				if (this.ViewMode == SPMobilePageViewMode.Thumbnail)
				{
					return SPResource.GetString("MobileThumbnailViewNavigationText", new object[0]);
				}
				return SPResource.GetString("MobileSimpleViewNavigationText", new object[0]);
			}
		}

		// Token: 0x17007316 RID: 29462
		// (get) Token: 0x06017D79 RID: 97657 RVA: 0x00908621 File Offset: 0x00906821
		protected override bool DisplayNavigation
		{
			get
			{
				return this.ViewMode != SPMobileUtility.GetViewMode();
			}
		}

		// Token: 0x06017D7A RID: 97658 RVA: 0x00908634 File Offset: 0x00906834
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
			return text;
		}

		// Token: 0x0400F324 RID: 62244
		private SPMobilePageViewMode m_viewMode;
	}
}
