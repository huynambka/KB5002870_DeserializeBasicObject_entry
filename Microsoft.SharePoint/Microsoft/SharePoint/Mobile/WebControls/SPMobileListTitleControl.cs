using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Mobile.Controls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x0200256F RID: 9583
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMobileListTitleControl : SPMobileComponent
	{
		// Token: 0x170070A8 RID: 28840
		// (get) Token: 0x060177B1 RID: 96177 RVA: 0x008F23D7 File Offset: 0x008F05D7
		protected override string TextLengthLimitKey
		{
			get
			{
				return "mobile_listtitlelimit";
			}
		}

		// Token: 0x170070A9 RID: 28841
		// (get) Token: 0x060177B2 RID: 96178 RVA: 0x008F23E0 File Offset: 0x008F05E0
		protected virtual string Text
		{
			get
			{
				SPList list = this.List;
				if (list != null)
				{
					return list.Title;
				}
				if (base.AlternateText != null)
				{
					return base.AlternateText;
				}
				return string.Empty;
			}
		}

		// Token: 0x170070AA RID: 28842
		// (get) Token: 0x060177B3 RID: 96179 RVA: 0x008F2414 File Offset: 0x008F0614
		protected override bool IsEllipsisRenderingText
		{
			get
			{
				string text = this.Text;
				return !string.IsNullOrEmpty(text) && this.TextLengthLimit > 0 && text.Length > this.TextLengthLimit;
			}
		}

		// Token: 0x060177B4 RID: 96180 RVA: 0x008F244C File Offset: 0x008F064C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			if ((this.List == null && base.AlternateText == null) || this.SharePointContext == null)
			{
				return;
			}
			this.Controls.Clear();
			string text = this.Text;
			if (this.NeedEllipsisRendering)
			{
				text = this.GetEllipsisString(text);
			}
			Control control;
			if (this.Linkable)
			{
				string text2 = SPMobileUtility.AppendMobileQueryString(base.MobileDefaultViewUrl, true);
				SPList list = this.List;
				if (list != null && list.BaseTemplate == SPListTemplateType.WebPageLibrary)
				{
					string text3 = this.List.RootFolderUrl + '/' + this.List.RootFolder.WelcomePage;
					if (this.List.RootFolder.Files.GetFileByUrlNoThrow(text3) != null)
					{
						text2 = SPMobileUtility.AppendMobileQueryString(text3, true);
					}
				}
				control = new SPMobileStripLink
				{
					Text = text,
					NavigateUrl = SPHttpUtility.UrlPathEncode(text2, true, true)
				};
			}
			else
			{
				control = new Label
				{
					Text = text,
					BreakAfter = this.BreakAfter
				};
			}
			this.Controls.Add(control);
		}
	}
}
