using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Mobile.Controls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025DA RID: 9690
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileWeb : SPMobileComponent
	{
		// Token: 0x17007172 RID: 29042
		// (get) Token: 0x060179C9 RID: 96713 RVA: 0x008FB489 File Offset: 0x008F9689
		protected override string TextLengthLimitKey
		{
			get
			{
				return "mobile_webtitlelimit";
			}
		}

		// Token: 0x17007173 RID: 29043
		// (get) Token: 0x060179CA RID: 96714 RVA: 0x008FB490 File Offset: 0x008F9690
		protected override bool IsEllipsisRenderingText
		{
			get
			{
				string title = this.Web.Title;
				return !string.IsNullOrEmpty(title) && this.TextLengthLimit > 0 && title.Length > this.TextLengthLimit;
			}
		}

		// Token: 0x060179CB RID: 96715 RVA: 0x008FB4D0 File Offset: 0x008F96D0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			if (this.Web == null)
			{
				return;
			}
			this.Controls.Clear();
			Label label = new Label();
			label.Text = this.Web.Title;
			if (this.NeedEllipsisRendering)
			{
				label.Text = this.GetEllipsisString(this.Web.Title);
			}
			label.BreakAfter = this.BreakAfter;
			this.Controls.Add(label);
		}
	}
}
