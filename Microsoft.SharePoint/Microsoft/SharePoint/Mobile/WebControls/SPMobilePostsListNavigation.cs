using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025D9 RID: 9689
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobilePostsListNavigation : SPMobileListNavigation
	{
		// Token: 0x1700716F RID: 29039
		// (get) Token: 0x060179C5 RID: 96709 RVA: 0x008FB419 File Offset: 0x008F9619
		public override string DefaultPrefix
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return "Adv_Moblog";
			}
		}

		// Token: 0x17007170 RID: 29040
		// (get) Token: 0x060179C6 RID: 96710 RVA: 0x008FB420 File Offset: 0x008F9620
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

		// Token: 0x17007171 RID: 29041
		// (get) Token: 0x060179C7 RID: 96711 RVA: 0x008FB468 File Offset: 0x008F9668
		public override string DefaultTemplateName
		{
			get
			{
				return this.Prefix + this.ElementSeparator + this.Suffix;
			}
		}
	}
}
