using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x0200262E RID: 9774
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileListView : SPMobileComponent
	{
		// Token: 0x17007299 RID: 29337
		// (get) Token: 0x06017C30 RID: 97328 RVA: 0x0090440A File Offset: 0x0090260A
		protected override string TextLengthLimitKey
		{
			get
			{
				return "mobile_viewtitlelimit";
			}
		}

		// Token: 0x1700729A RID: 29338
		// (get) Token: 0x06017C31 RID: 97329 RVA: 0x00904414 File Offset: 0x00902614
		protected override bool IsEllipsisRenderingText
		{
			get
			{
				string title = this.View.Title;
				return !string.IsNullOrEmpty(title) && this.TextLengthLimit > 0 && title.Length > this.TextLengthLimit;
			}
		}

		// Token: 0x06017C32 RID: 97330 RVA: 0x00904454 File Offset: 0x00902654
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
			MobileControl mobileControl;
			if (this.Linkable)
			{
				mobileControl = new Link
				{
					Text = text,
					NavigateUrl = SPMobileUtility.GetViewUrl(this.List, this.View)
				};
			}
			else
			{
				mobileControl = new Label
				{
					Text = text
				};
			}
			mobileControl.BreakAfter = this.BreakAfter;
			this.Controls.Add(mobileControl);
		}
	}
}
