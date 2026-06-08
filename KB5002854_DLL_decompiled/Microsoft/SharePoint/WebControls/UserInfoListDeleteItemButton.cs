using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class UserInfoListDeleteItemButton : FormButton
{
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

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		if (base.Web.CurrentUser == null || !base.Web.CurrentUser.IsSiteAdmin || base.ItemId == base.Web.CurrentUser.ID)
		{
			Visible = false;
		}
		base.OnLoad(e);
		if (Visible)
		{
			if (string.IsNullOrEmpty(base.Text))
			{
				base.Text = SPHttpUtility.NoEncode(SPResource.GetString("DeleteUserFromSiteCollection"));
			}
			if (string.IsNullOrEmpty(base.ImageUrl))
			{
				base.ImageUrl = SPHttpUtility.NoEncode("/" + SPUtility.ContextLayoutsFolder + "/images/delitem.gif");
			}
			if (string.IsNullOrEmpty(AccessKey))
			{
				AccessKey = SPResource.GetString("ButtonTextDeleteItemAK");
			}
			if (string.IsNullOrEmpty(base.OnClientClick))
			{
				base.OnClientClick = "return DeleteUserInfoItemConfirmation();";
			}
		}
	}

	protected override void OnClick(EventArgs e)
	{
		DeleteUserInfoItem();
	}

	protected virtual void DeleteUserInfoItem()
	{
		base.Web.SiteUsers.RemoveByID(base.ItemId);
		SPUtility.Redirect("people.aspx", SPRedirectFlags.RelativeToLayoutsPage, Context);
	}
}
