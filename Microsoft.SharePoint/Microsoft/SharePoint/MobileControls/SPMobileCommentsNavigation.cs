using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002662 RID: 9826
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileCommentsNavigation : SPMobileLinkNavigation
	{
		// Token: 0x170072E5 RID: 29413
		// (get) Token: 0x06017D05 RID: 97541 RVA: 0x0090714E File Offset: 0x0090534E
		public override SPList List
		{
			get
			{
				return MoblogUtility.GetCommentsList(this.MobileContext);
			}
		}

		// Token: 0x06017D06 RID: 97542 RVA: 0x0090715C File Offset: 0x0090535C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override string GenerateUrl()
		{
			string urlWithListId = SPMobileUtility.GetUrlWithListId(this.PageFileName, this.List);
			if (!string.IsNullOrEmpty(urlWithListId))
			{
				string text = "PID";
				string itemId = SPMobileUtility.GetItemId(this.Item, this.SharePointContext);
				string text2 = urlWithListId;
				return string.Concat(new string[] { text2, "&", text, "=", itemId });
			}
			return base.GenerateUrl();
		}
	}
}
