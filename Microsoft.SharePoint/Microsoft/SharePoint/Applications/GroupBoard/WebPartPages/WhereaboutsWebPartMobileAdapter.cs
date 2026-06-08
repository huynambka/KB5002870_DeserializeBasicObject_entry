using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Mobile.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebPartPages
{
	// Token: 0x02002FCD RID: 12237
	[EditorBrowsable(EditorBrowsableState.Never)]
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class WhereaboutsWebPartMobileAdapter : WebPartMobileAdapter
	{
		// Token: 0x17009859 RID: 39001
		// (get) Token: 0x0601D9FB RID: 121339 RVA: 0x00A3589C File Offset: 0x00A33A9C
		public new WhereaboutsWebPart Control
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return base.Control as WhereaboutsWebPart;
			}
		}

		// Token: 0x0601D9FC RID: 121340 RVA: 0x00A358A9 File Offset: 0x00A33AA9
		protected override void OnPreRenderForMobile(EventArgs e)
		{
		}

		// Token: 0x0601D9FD RID: 121341 RVA: 0x00A358AC File Offset: 0x00A33AAC
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		protected override void CreateControlsForSummaryView()
		{
			if (this.WhereaboutsList == null)
			{
				base.CreateControlsForSummaryView();
				return;
			}
			Image image = base.CreateWebPartIcon(WebPartMobileAdapter.WebPartIconLink.NoLink);
			image.BreakAfter = false;
			base.Controls.Add(image);
			Link link = new Link
			{
				Text = base.WebPartTitle,
				NavigateUrl = this.WhereaboutsViewPageUrl,
				StyleReference = "MobileWebPartTitleLinkStyle"
			};
			base.Controls.Add(link);
		}

		// Token: 0x1700985A RID: 39002
		// (get) Token: 0x0601D9FE RID: 121342 RVA: 0x00A3591A File Offset: 0x00A33B1A
		protected override string WebPartIconUrl
		{
			get
			{
				if (this.WhereaboutsList == null || string.IsNullOrEmpty(this.WhereaboutsList.ImageUrl))
				{
					return base.WebPartIconUrl;
				}
				return this.WhereaboutsList.ImageUrl;
			}
		}

		// Token: 0x1700985B RID: 39003
		// (get) Token: 0x0601D9FF RID: 121343 RVA: 0x00A35948 File Offset: 0x00A33B48
		internal SPList WhereaboutsList
		{
			get
			{
				if (this.m_whereaboutsList == null && HttpContext.Current != null)
				{
					SPContext context = SPContext.GetContext(HttpContext.Current);
					if (context != null)
					{
						this.m_whereaboutsList = SPMobileUtility.GetListFromCache(context.MobileContext, SPListTemplateType.Whereabouts);
					}
				}
				return this.m_whereaboutsList;
			}
		}

		// Token: 0x1700985C RID: 39004
		// (get) Token: 0x0601DA00 RID: 121344 RVA: 0x00A3598E File Offset: 0x00A33B8E
		private string WhereaboutsViewPageUrl
		{
			get
			{
				return SPMobileUtility.GetViewUrl(this.WhereaboutsList);
			}
		}

		// Token: 0x0601DA01 RID: 121345 RVA: 0x00A3599C File Offset: 0x00A33B9C
		protected override void CreateControlsForSummaryViewAdv()
		{
			if (this.WhereaboutsList == null)
			{
				base.CreateControlsForSummaryViewAdv();
				return;
			}
			SPMobileLink spmobileLink = new SPMobileLink
			{
				Text = base.WebPartTitle,
				NavigateUrl = this.WhereaboutsViewPageUrl,
				CssClass = "mb-wp-title-link",
				BreakAfter = false
			};
			base.Controls.Add(spmobileLink);
		}

		// Token: 0x04018C6A RID: 101482
		private SPList m_whereaboutsList;
	}
}
