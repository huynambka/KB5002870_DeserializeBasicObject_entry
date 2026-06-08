using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x0200265A RID: 9818
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileCommentsTitleControl : SPMobileListTitleControl
	{
		// Token: 0x170072C7 RID: 29383
		// (get) Token: 0x06017CD1 RID: 97489 RVA: 0x009067F4 File Offset: 0x009049F4
		protected override string Text
		{
			get
			{
				string text = "PID";
				int urlKeyValueAsInt = SPMobileUtility.GetUrlKeyValueAsInt(this.Context, text);
				SPList postsList = MoblogUtility.GetPostsList(this.MobileContext);
				if (urlKeyValueAsInt == -1 || postsList == null)
				{
					return base.Text;
				}
				SPListItem itemByIdSelectedFields = postsList.GetItemByIdSelectedFields(urlKeyValueAsInt, new string[] { "Title" });
				string text2 = itemByIdSelectedFields["Title"] as string;
				if (string.IsNullOrEmpty(text2))
				{
					return SPResource.GetString("NoTitle", new object[0]);
				}
				return text2;
			}
		}
	}
}
