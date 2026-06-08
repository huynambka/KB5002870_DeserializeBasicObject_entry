using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020026BC RID: 9916
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobilePostsListNavigation : SPMobileListNavigation
	{
		// Token: 0x170073B8 RID: 29624
		// (get) Token: 0x06017EBF RID: 97983 RVA: 0x0090C9B1 File Offset: 0x0090ABB1
		public override string DefaultPrefix
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return "Moblog";
			}
		}

		// Token: 0x170073B9 RID: 29625
		// (get) Token: 0x06017EC0 RID: 97984 RVA: 0x0090C9B8 File Offset: 0x0090ABB8
		public override string Suffix
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				string text = string.Empty;
				int viewType = MoblogUtility.GetViewType();
				if (viewType == 2)
				{
					text = MoblogViewTypes.AllPosts.ToString();
				}
				else
				{
					text = MoblogViewTypes.MyPosts.ToString();
				}
				return text + this.ElementSeparator + "Navigation";
			}
		}

		// Token: 0x170073BA RID: 29626
		// (get) Token: 0x06017EC1 RID: 97985 RVA: 0x0090CA00 File Offset: 0x0090AC00
		public override string DefaultTemplateName
		{
			get
			{
				return this.Prefix + this.ElementSeparator + this.Suffix;
			}
		}
	}
}
