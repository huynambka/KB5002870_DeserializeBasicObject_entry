using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020026BB RID: 9915
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobilePostsListTitle : SPMobileListTemplateSelector
	{
		// Token: 0x170073B5 RID: 29621
		// (get) Token: 0x06017EBB RID: 97979 RVA: 0x0090C93F File Offset: 0x0090AB3F
		public override string DefaultPrefix
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return "Moblog";
			}
		}

		// Token: 0x170073B6 RID: 29622
		// (get) Token: 0x06017EBC RID: 97980 RVA: 0x0090C948 File Offset: 0x0090AB48
		public override string Suffix
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				string text = string.Empty;
				int viewType = MoblogUtility.GetViewType();
				if (viewType == 2)
				{
					text = MoblogViewTypes.MyPosts.ToString();
				}
				else
				{
					text = MoblogViewTypes.AllPosts.ToString();
				}
				return text + this.ElementSeparator + "Title";
			}
		}

		// Token: 0x170073B7 RID: 29623
		// (get) Token: 0x06017EBD RID: 97981 RVA: 0x0090C990 File Offset: 0x0090AB90
		public override string DefaultTemplateName
		{
			get
			{
				return this.Prefix + this.ElementSeparator + this.Suffix;
			}
		}
	}
}
