using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x0200269C RID: 9884
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMobileNextItemNavigation : SPMobileDispFormNavigation
	{
		// Token: 0x06017E09 RID: 97801 RVA: 0x0090A010 File Offset: 0x00908210
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override string GenerateUrl()
		{
			string dispFormUrl = SPMobileUtility.GetDispFormUrl(this.View, this.NextItem, this.SharePointContext);
			return SPMobileUtility.TryAppendFilterQueryStringsFromCurrentUrl(dispFormUrl);
		}

		// Token: 0x17007355 RID: 29525
		// (get) Token: 0x06017E0A RID: 97802 RVA: 0x0090A03B File Offset: 0x0090823B
		protected override bool DisplayNavigation
		{
			get
			{
				return this.AllowView(this.NextItem);
			}
		}

		// Token: 0x17007356 RID: 29526
		// (get) Token: 0x06017E0B RID: 97803 RVA: 0x0090A04C File Offset: 0x0090824C
		private SPListItem NextItem
		{
			get
			{
				if (this.m_nextItem == null && base.CurrentItemIndex >= 0)
				{
					int num = base.CurrentItemIndex + 1;
					if (num < base.ListItems.Count)
					{
						SPListItem splistItem = base.ListItems[num];
						string serverRelativeUrlFromUrl = this.List.ParentWeb.GetServerRelativeUrlFromUrl(splistItem.Url);
						int num2 = serverRelativeUrlFromUrl.LastIndexOf('/');
						if (num2 != -1)
						{
							string text = serverRelativeUrlFromUrl.Remove(num2);
							string currentFolderUrl = this.SharePointContext.MobileContext.CurrentFolderUrl;
							if (SPUtility.StsCompareStrings(text, currentFolderUrl))
							{
								this.m_nextItem = splistItem;
							}
						}
					}
				}
				return this.m_nextItem;
			}
		}

		// Token: 0x0400F339 RID: 62265
		private SPListItem m_nextItem;
	}
}
