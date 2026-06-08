using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002618 RID: 9752
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileListTitleControl : SPMobileComponent
	{
		// Token: 0x17007274 RID: 29300
		// (get) Token: 0x06017BCA RID: 97226 RVA: 0x00902778 File Offset: 0x00900978
		protected override string TextLengthLimitKey
		{
			get
			{
				return "mobile_listtitlelimit";
			}
		}

		// Token: 0x17007275 RID: 29301
		// (get) Token: 0x06017BCB RID: 97227 RVA: 0x00902780 File Offset: 0x00900980
		protected virtual string Text
		{
			get
			{
				SPList list = this.List;
				if (list != null)
				{
					return list.Title;
				}
				return string.Empty;
			}
		}

		// Token: 0x17007276 RID: 29302
		// (get) Token: 0x06017BCC RID: 97228 RVA: 0x009027A4 File Offset: 0x009009A4
		protected override bool IsEllipsisRenderingText
		{
			get
			{
				string text = this.Text;
				return !string.IsNullOrEmpty(text) && this.TextLengthLimit > 0 && text.Length > this.TextLengthLimit;
			}
		}

		// Token: 0x06017BCD RID: 97229 RVA: 0x009027DC File Offset: 0x009009DC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			if (this.List == null || this.SharePointContext == null)
			{
				return;
			}
			this.Controls.Clear();
			string text = this.Text;
			if (this.NeedEllipsisRendering)
			{
				text = this.GetEllipsisString(text);
			}
			MobileControl mobileControl;
			if (this.Linkable)
			{
				string text2 = SPMobileUtility.AppendMobileQueryString(base.MobileDefaultViewUrl, true);
				if (this.List.BaseTemplate == SPListTemplateType.WebPageLibrary)
				{
					string text3 = this.List.RootFolderUrl + '/' + this.List.RootFolder.WelcomePage;
					if (this.List.RootFolder.Files.GetFileByUrlNoThrow(text3) != null)
					{
						text2 = SPMobileUtility.AppendMobileQueryString(text3, true);
					}
				}
				mobileControl = new Link
				{
					Text = text,
					NavigateUrl = SPHttpUtility.UrlPathEncode(text2, true, true),
					StyleReference = "MobileListTitleLinkStyle",
					BreakAfter = this.BreakAfter
				};
			}
			else
			{
				mobileControl = new Label
				{
					Text = text,
					BreakAfter = this.BreakAfter
				};
			}
			this.Controls.Add(mobileControl);
		}
	}
}
