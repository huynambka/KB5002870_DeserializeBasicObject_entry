using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002348 RID: 9032
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class UserInfoListEditItemButton : FormButton
	{
		// Token: 0x170069A2 RID: 27042
		// (get) Token: 0x06016253 RID: 90707 RVA: 0x00879E20 File Offset: 0x00878020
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

		// Token: 0x06016254 RID: 90708 RVA: 0x00879E38 File Offset: 0x00878038
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			if (base.Web.CurrentUser == null || (base.Web.CurrentUser.ID != base.ItemId && !base.Web.UserIsSiteAdmin))
			{
				this.Visible = false;
			}
			if (base.Web.CurrentUser != null && base.Web.CurrentUser.ID == base.ItemId && !base.Web.DoesUserHavePermissions(SPBasePermissions.EditMyUserInfo))
			{
				this.Visible = false;
			}
			base.OnLoad(e);
			if (this.Visible)
			{
				if (string.IsNullOrEmpty(base.Text))
				{
					base.Text = SPHttpUtility.NoEncode(SPResource.GetString("ButtonTextEditItem", new object[0]));
				}
				if (string.IsNullOrEmpty(base.ImageUrl))
				{
					base.ImageUrl = SPHttpUtility.NoEncode("/" + SPUtility.ContextLayoutsFolder + "/images/edititem.gif");
				}
				if (string.IsNullOrEmpty(this.AccessKey))
				{
					this.AccessKey = SPResource.GetString("ButtonTextEditItemAK", new object[0]);
				}
				if (string.IsNullOrEmpty(base.OnClientClick) && base.List != null)
				{
					string text = Convert.ToString(base.ItemId, CultureInfo.InvariantCulture);
					string text2 = base.ItemContext.QueryStringRootFolderUrl;
					if (!string.IsNullOrEmpty(text2))
					{
						text2 = "&RootFolder=" + text2;
					}
					string text3 = "";
					if (base.List != null)
					{
						SPContentTypeId spcontentTypeId = (SPContentTypeId)base.ListItem["ContentTypeId"];
						if (SPBuiltInContentTypeId.SharePointGroup.IsParentOf(spcontentTypeId))
						{
							text3 = base.Web.GetServerRelativeUrlFromUrl(SPUtility.ContextLayoutsFolder + "/editgrp.aspx?Group=") + SPHttpUtility.UrlKeyValueEncode((string)base.ListItem["Name"]);
						}
						else
						{
							text3 = base.Web.GetServerRelativeUrlFromUrl(SPUtility.ContextLayoutsFolder + "/useredit.aspx?ID=") + SPHttpUtility.UrlKeyValueEncode(text);
						}
					}
					text3 = text3 + "&Source=" + SPHttpUtility.UrlKeyValueEncode(SPHttpUtility.UrlPathEncodeEx(this.RedirectUrl, true)) + text2;
					if (base.Web.UIVersion > 3)
					{
						base.NavigateUrl = "javascript:ShowPopupDialog('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text3) + "')";
						return;
					}
					base.NavigateUrl = text3;
				}
			}
		}
	}
}
