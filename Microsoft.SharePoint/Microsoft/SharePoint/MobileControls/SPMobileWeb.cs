using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020026BD RID: 9917
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileWeb : SPMobileComponent
	{
		// Token: 0x170073BB RID: 29627
		// (get) Token: 0x06017EC3 RID: 97987 RVA: 0x0090CA21 File Offset: 0x0090AC21
		protected override string TextLengthLimitKey
		{
			get
			{
				return "mobile_webtitlelimit";
			}
		}

		// Token: 0x170073BC RID: 29628
		// (get) Token: 0x06017EC4 RID: 97988 RVA: 0x0090CA28 File Offset: 0x0090AC28
		protected override bool IsEllipsisRenderingText
		{
			get
			{
				string title = this.Web.Title;
				return !string.IsNullOrEmpty(title) && this.TextLengthLimit > 0 && title.Length > this.TextLengthLimit;
			}
		}

		// Token: 0x06017EC5 RID: 97989 RVA: 0x0090CA68 File Offset: 0x0090AC68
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
