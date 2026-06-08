using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002673 RID: 9843
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobilePostsNewFormNavigation : SPMobileNewFormNavigation
	{
		// Token: 0x170072FE RID: 29438
		// (get) Token: 0x06017D4A RID: 97610 RVA: 0x00907CD9 File Offset: 0x00905ED9
		public override SPList List
		{
			get
			{
				return MoblogUtility.GetPostsList(this.MobileContext);
			}
		}

		// Token: 0x170072FF RID: 29439
		// (get) Token: 0x06017D4B RID: 97611 RVA: 0x00907CE6 File Offset: 0x00905EE6
		protected override string PageFileName
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return "newpost.aspx";
			}
		}

		// Token: 0x06017D4C RID: 97612 RVA: 0x00907CF0 File Offset: 0x00905EF0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override string GenerateUrl()
		{
			string text = SPMobileUtility.GetUrlWithListId(this.PageFileName, this.List);
			if (!string.IsNullOrEmpty(text))
			{
				text = MoblogUtility.AppendViewType(text, false);
				text = MoblogUtility.AppendCategory(text);
			}
			return text;
		}
	}
}
