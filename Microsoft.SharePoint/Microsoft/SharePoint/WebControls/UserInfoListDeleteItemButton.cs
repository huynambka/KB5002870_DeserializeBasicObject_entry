using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002349 RID: 9033
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class UserInfoListDeleteItemButton : FormButton
	{
		// Token: 0x170069A3 RID: 27043
		// (get) Token: 0x06016256 RID: 90710 RVA: 0x0087A086 File Offset: 0x00878286
		public override string ButtonID
		{
			get
			{
				if (base.ButtonID == null)
				{
					return "diidIODeleteItem";
				}
				return base.ButtonID;
			}
		}

		// Token: 0x06016257 RID: 90711 RVA: 0x0087A09C File Offset: 0x0087829C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			if (base.Web.CurrentUser == null || !base.Web.CurrentUser.IsSiteAdmin || base.ItemId == base.Web.CurrentUser.ID)
			{
				this.Visible = false;
			}
			base.OnLoad(e);
			if (this.Visible)
			{
				if (string.IsNullOrEmpty(base.Text))
				{
					base.Text = SPHttpUtility.NoEncode(SPResource.GetString("DeleteUserFromSiteCollection", new object[0]));
				}
				if (string.IsNullOrEmpty(base.ImageUrl))
				{
					base.ImageUrl = SPHttpUtility.NoEncode("/" + SPUtility.ContextLayoutsFolder + "/images/delitem.gif");
				}
				if (string.IsNullOrEmpty(this.AccessKey))
				{
					this.AccessKey = SPResource.GetString("ButtonTextDeleteItemAK", new object[0]);
				}
				if (string.IsNullOrEmpty(base.OnClientClick))
				{
					base.OnClientClick = "return DeleteUserInfoItemConfirmation();";
				}
			}
		}

		// Token: 0x06016258 RID: 90712 RVA: 0x0087A188 File Offset: 0x00878388
		protected override void OnClick(EventArgs e)
		{
			this.DeleteUserInfoItem();
		}

		// Token: 0x06016259 RID: 90713 RVA: 0x0087A190 File Offset: 0x00878390
		protected virtual void DeleteUserInfoItem()
		{
			base.Web.SiteUsers.RemoveByID(base.ItemId);
			SPUtility.Redirect("people.aspx", SPRedirectFlags.RelativeToLayoutsPage, this.Context);
		}
	}
}
