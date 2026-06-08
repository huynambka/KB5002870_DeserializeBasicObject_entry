using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class UserInfoListEditItemButton : FormButton
{
	public override string ButtonID
	{
		get
		{
			if (base.ButtonID == null)
			{
				return "diidIOEditItem";
			}
			return base.ButtonID;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		if (base.Web.CurrentUser == null || (base.Web.CurrentUser.ID != base.ItemId && !base.Web.UserIsSiteAdmin))
		{
			Visible = false;
		}
		if (base.Web.CurrentUser != null && base.Web.CurrentUser.ID == base.ItemId && !base.Web.DoesUserHavePermissions(SPBasePermissions.EditMyUserInfo))
		{
			Visible = false;
		}
		base.OnLoad(e);
		if (!Visible)
		{
			return;
		}
		if (string.IsNullOrEmpty(base.Text))
		{
			base.Text = SPHttpUtility.NoEncode(SPResource.GetString("ButtonTextEditItem"));
		}
		if (string.IsNullOrEmpty(base.ImageUrl))
		{
			base.ImageUrl = SPHttpUtility.NoEncode("/" + SPUtility.ContextLayoutsFolder + "/images/edititem.gif");
		}
		if (string.IsNullOrEmpty(AccessKey))
		{
			AccessKey = SPResource.GetString("ButtonTextEditItemAK");
		}
		if (string.IsNullOrEmpty(base.OnClientClick) && base.List != null)
		{
			string keyOrValueToEncode = Convert.ToString(base.ItemId, CultureInfo.InvariantCulture);
			string text = base.ItemContext.QueryStringRootFolderUrl;
			if (!string.IsNullOrEmpty(text))
			{
				text = "&RootFolder=" + text;
			}
			string text2 = "";
			if (base.List != null)
			{
				SPContentTypeId id = (SPContentTypeId)base.ListItem["ContentTypeId"];
				text2 = ((!SPBuiltInContentTypeId.SharePointGroup.IsParentOf(id)) ? (base.Web.GetServerRelativeUrlFromUrl(SPUtility.ContextLayoutsFolder + "/useredit.aspx?ID=") + SPHttpUtility.UrlKeyValueEncode(keyOrValueToEncode)) : (base.Web.GetServerRelativeUrlFromUrl(SPUtility.ContextLayoutsFolder + "/editgrp.aspx?Group=") + SPHttpUtility.UrlKeyValueEncode((string)base.ListItem["Name"])));
			}
			text2 = text2 + "&Source=" + SPHttpUtility.UrlKeyValueEncode(SPHttpUtility.UrlPathEncodeEx(RedirectUrl, allowHashParameter: true)) + text;
			if (base.Web.UIVersion > 3)
			{
				base.NavigateUrl = "javascript:ShowPopupDialog('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text2) + "')";
			}
			else
			{
				base.NavigateUrl = text2;
			}
		}
	}
}
