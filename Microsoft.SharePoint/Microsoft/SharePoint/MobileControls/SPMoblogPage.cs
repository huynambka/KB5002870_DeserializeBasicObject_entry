using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x0200267B RID: 9851
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class SPMoblogPage : SPMobilePage
	{
		// Token: 0x06017D6F RID: 97647 RVA: 0x00908490 File Offset: 0x00906690
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			SPContext context = SPContext.GetContext(this.Context);
			if (context != null)
			{
				SPList postsList = MoblogUtility.GetPostsList(context.MobileContext);
				SPList commentsList = MoblogUtility.GetCommentsList(context.MobileContext);
				SPList categoriesList = MoblogUtility.GetCategoriesList(context.MobileContext);
				bool flag = postsList != null && !string.IsNullOrEmpty(postsList.MobileDefaultViewUrl);
				bool flag2 = commentsList != null && !string.IsNullOrEmpty(commentsList.MobileDefaultViewUrl);
				bool flag3 = categoriesList != null && !string.IsNullOrEmpty(categoriesList.MobileDefaultViewUrl);
				if (!flag || !flag2 || !flag3)
				{
					throw new SPException(SPResource.GetString("MoblogAccessBlockedError", new object[0]));
				}
			}
		}
	}
}
