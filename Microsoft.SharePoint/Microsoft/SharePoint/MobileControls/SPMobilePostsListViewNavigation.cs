using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002671 RID: 9841
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobilePostsListViewNavigation : SPMobileListViewNavigation
	{
		// Token: 0x170072F9 RID: 29433
		// (get) Token: 0x06017D40 RID: 97600 RVA: 0x00907BE0 File Offset: 0x00905DE0
		public override SPList List
		{
			get
			{
				return MoblogUtility.GetPostsList(this.MobileContext);
			}
		}

		// Token: 0x170072FA RID: 29434
		// (get) Token: 0x06017D41 RID: 97601 RVA: 0x00907BED File Offset: 0x00905DED
		protected override string PageFileName
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return "bloghome.aspx";
			}
		}

		// Token: 0x170072FB RID: 29435
		// (get) Token: 0x06017D42 RID: 97602 RVA: 0x00907BF4 File Offset: 0x00905DF4
		// (set) Token: 0x06017D43 RID: 97603 RVA: 0x00907BFC File Offset: 0x00905DFC
		public bool FlipViewType
		{
			get
			{
				return this.m_FlipViewType;
			}
			set
			{
				this.m_FlipViewType = value;
			}
		}

		// Token: 0x06017D44 RID: 97604 RVA: 0x00907C08 File Offset: 0x00905E08
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override string GenerateUrl()
		{
			string text = SPMobileUtility.GetPageUrl(this.PageFileName, this.Web);
			if (!string.IsNullOrEmpty(text))
			{
				text = MoblogUtility.AppendViewType(text, this.FlipViewType);
				return MoblogUtility.AppendCategory(text);
			}
			return base.GenerateUrl();
		}

		// Token: 0x0400F31D RID: 62237
		private bool m_FlipViewType;
	}
}
