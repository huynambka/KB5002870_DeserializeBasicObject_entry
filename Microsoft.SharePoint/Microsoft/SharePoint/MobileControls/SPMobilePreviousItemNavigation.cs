using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020026A2 RID: 9890
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobilePreviousItemNavigation : SPMobileDispFormNavigation
	{
		// Token: 0x06017E2D RID: 97837 RVA: 0x0090A8A0 File Offset: 0x00908AA0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override string GenerateUrl()
		{
			string dispFormUrl = SPMobileUtility.GetDispFormUrl(this.View, this.PreviousItem, this.SharePointContext);
			return SPMobileUtility.TryAppendFilterQueryStringsFromCurrentUrl(dispFormUrl);
		}

		// Token: 0x1700736B RID: 29547
		// (get) Token: 0x06017E2E RID: 97838 RVA: 0x0090A8CB File Offset: 0x00908ACB
		protected override bool DisplayNavigation
		{
			get
			{
				return this.AllowView(this.PreviousItem);
			}
		}

		// Token: 0x1700736C RID: 29548
		// (get) Token: 0x06017E2F RID: 97839 RVA: 0x0090A8DC File Offset: 0x00908ADC
		internal SPListItem PreviousItem
		{
			get
			{
				if (this.m_previousItem == null && base.CurrentItemIndex > 0)
				{
					SPListItem splistItem = base.ListItems[base.CurrentItemIndex - 1];
					string serverRelativeUrlFromUrl = this.List.ParentWeb.GetServerRelativeUrlFromUrl(splistItem.Url);
					int num = serverRelativeUrlFromUrl.LastIndexOf('/');
					if (num != -1)
					{
						string text = serverRelativeUrlFromUrl.Remove(num);
						string currentFolderUrl = this.SharePointContext.MobileContext.CurrentFolderUrl;
						if (SPUtility.StsCompareStrings(text, currentFolderUrl))
						{
							this.m_previousItem = splistItem;
						}
					}
				}
				return this.m_previousItem;
			}
		}

		// Token: 0x0400F343 RID: 62275
		private SPListItem m_previousItem;
	}
}
