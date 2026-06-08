using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002E38 RID: 11832
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class ImageWebPartMobileAdapter : WebPartMobileAdapter
	{
		// Token: 0x1700949D RID: 38045
		// (get) Token: 0x0601C9D8 RID: 117208 RVA: 0x009C440A File Offset: 0x009C260A
		public new ImageWebPart Control
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return base.Control as ImageWebPart;
			}
		}

		// Token: 0x0601C9D9 RID: 117209 RVA: 0x009C4418 File Offset: 0x009C2618
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		protected override void CreateControlsForSummaryView()
		{
			global::System.Web.UI.MobileControls.Image image = base.CreateWebPartIcon(WebPartMobileAdapter.WebPartIconLink.NoLink);
			image.BreakAfter = false;
			base.Controls.Add(image);
			base.Controls.Add(base.CreateWebPartLabel());
			SPMobileUtility.CreateImageChildControl(this.Control.AlternativeText, this.Control.ImageLink, this.CurrentAlignment, base.Controls);
		}

		// Token: 0x1700949E RID: 38046
		// (get) Token: 0x0601C9DA RID: 117210 RVA: 0x009C4478 File Offset: 0x009C2678
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		private Alignment CurrentAlignment
		{
			get
			{
				StringComparison stringComparison = StringComparison.InvariantCultureIgnoreCase;
				string text = this.Control.HorizontalAlignment.ToString();
				if (text.Equals(Alignment.Left.ToString(), stringComparison))
				{
					return Alignment.Left;
				}
				if (text.Equals(Alignment.Center.ToString(), stringComparison))
				{
					return Alignment.Center;
				}
				if (text.Equals(Alignment.Right.ToString(), stringComparison))
				{
					return Alignment.Right;
				}
				return Alignment.NotSet;
			}
		}

		// Token: 0x0601C9DB RID: 117211 RVA: 0x009C44E0 File Offset: 0x009C26E0
		protected override void CreateControlsForSummaryViewAdv()
		{
			if (!string.IsNullOrEmpty(this.Control.ImageLink))
			{
				base.Controls.Add(base.CreateWebPartLabelAdv());
				base.Controls.Add(new Literal
				{
					Text = "<br />"
				});
				SPMobileUtility.CreateImageChildControlAdv(this.Control.AlternativeText, this.Control.ImageLink, base.Controls);
			}
		}
	}
}
