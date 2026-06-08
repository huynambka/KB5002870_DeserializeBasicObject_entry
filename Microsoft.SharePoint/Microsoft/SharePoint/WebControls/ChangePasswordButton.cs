using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200234C RID: 9036
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ChangePasswordButton : FormButton
	{
		// Token: 0x170069A6 RID: 27046
		// (get) Token: 0x06016262 RID: 90722 RVA: 0x0087A497 File Offset: 0x00878697
		public override string ButtonID
		{
			get
			{
				if (base.ButtonID == null)
				{
					return "diidIOChangePassword";
				}
				return base.ButtonID;
			}
		}

		// Token: 0x06016263 RID: 90723 RVA: 0x0087A4B0 File Offset: 0x008786B0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			this.Visible = base.Web.IsADAccountCreationMode && base.Web.CurrentUser != null && (base.Web.CurrentUser.ID == base.ItemId || base.Web.CurrentUser.IsSiteAdmin) && base.Web.CurrentUser.ID != 1073741823;
			base.OnLoad(e);
			if (this.Visible)
			{
				if (string.IsNullOrEmpty(base.Text))
				{
					base.Text = SPHttpUtility.NoEncode(SPResource.GetString("ButtonTextChangePassword", new object[0]));
				}
				if (string.IsNullOrEmpty(this.AccessKey))
				{
					this.AccessKey = SPResource.GetString("ButtonTextChangePasswordAK", new object[0]);
				}
				base.NavigateUrl = base.Web.GetServerRelativeUrlFromUrl(string.Concat(new string[]
				{
					SPUtility.ContextLayoutsFolder,
					"/password.aspx?ID=",
					SPHttpUtility.UrlKeyValueEncode(base.ItemId),
					"&Source=",
					SPHttpUtility.UrlKeyValueEncode(SPHttpUtility.UrlPathEncodeEx(this.RedirectUrl, true))
				}));
			}
		}
	}
}
