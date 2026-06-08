using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025D8 RID: 9688
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobilePostsListTitle : SPMobileListTemplateSelector
	{
		// Token: 0x1700716C RID: 29036
		// (get) Token: 0x060179C1 RID: 96705 RVA: 0x008FB3A7 File Offset: 0x008F95A7
		public override string DefaultPrefix
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return "Adv_Moblog";
			}
		}

		// Token: 0x1700716D RID: 29037
		// (get) Token: 0x060179C2 RID: 96706 RVA: 0x008FB3B0 File Offset: 0x008F95B0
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

		// Token: 0x1700716E RID: 29038
		// (get) Token: 0x060179C3 RID: 96707 RVA: 0x008FB3F8 File Offset: 0x008F95F8
		public override string DefaultTemplateName
		{
			get
			{
				return this.Prefix + this.ElementSeparator + this.Suffix;
			}
		}
	}
}
