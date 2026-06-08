using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Mobile.Controls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02002586 RID: 9606
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileListView : SPMobileComponent
	{
		// Token: 0x170070CE RID: 28878
		// (get) Token: 0x0601782E RID: 96302 RVA: 0x008F5309 File Offset: 0x008F3509
		protected override string TextLengthLimitKey
		{
			get
			{
				return "mobile_viewtitlelimit";
			}
		}

		// Token: 0x170070CF RID: 28879
		// (get) Token: 0x0601782F RID: 96303 RVA: 0x008F5310 File Offset: 0x008F3510
		protected override bool IsEllipsisRenderingText
		{
			get
			{
				string title = this.View.Title;
				return !string.IsNullOrEmpty(title) && this.TextLengthLimit > 0 && title.Length > this.TextLengthLimit;
			}
		}

		// Token: 0x06017830 RID: 96304 RVA: 0x008F5350 File Offset: 0x008F3550
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			if (this.List == null || this.View == null)
			{
				return;
			}
			this.Controls.Clear();
			string text = this.View.Title;
			if (this.NeedEllipsisRendering)
			{
				text = this.GetEllipsisString(this.View.Title);
			}
			Control control;
			if (this.Linkable)
			{
				control = new Link
				{
					Text = text,
					NavigateUrl = SPMobileUtility.GetViewUrl(this.List, this.View)
				};
			}
			else
			{
				control = new global::System.Web.UI.WebControls.Label
				{
					Text = text
				};
			}
			this.Controls.Add(control);
		}
	}
}
