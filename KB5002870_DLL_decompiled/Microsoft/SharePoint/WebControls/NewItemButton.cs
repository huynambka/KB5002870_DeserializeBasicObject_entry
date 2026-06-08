using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class NewItemButton : FormButton
{
	public override string ButtonID
	{
		get
		{
			if (base.ButtonID == null)
			{
				return "diidIONewItem";
			}
			return base.ButtonID;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (base.List != null && base.List.HasExternalDataSource && !base.List.DataSource.HasCreator)
		{
			base.Visible = false;
			return;
		}
		SPContentTypeId id = base.ItemContext.ContentType.Id;
		if (id.IsChildOf(SPBuiltInContentTypeId.Message) || id.IsChildOf(SPBuiltInContentTypeId.Discussion))
		{
			ConvertThisButtonToDiscussionReplyButton();
		}
		if (string.IsNullOrEmpty(base.Text))
		{
			if (base.List.BaseTemplate == SPListTemplateType.Survey)
			{
				base.Text = SPHttpUtility.NoEncode(SPResource.GetString("ButtonTextNewResponse"));
			}
			else
			{
				base.Text = SPHttpUtility.NoEncode(SPResource.GetString("ButtonTextNewItem"));
			}
		}
		if (string.IsNullOrEmpty(base.ImageUrl))
		{
			base.ImageUrl = SPHttpUtility.NoEncode("/" + SPUtility.ContextLayoutsFolder + "/images/newitem.gif");
		}
		if (string.IsNullOrEmpty(AccessKey))
		{
			AccessKey = SPResource.GetString("ButtonTextNewItemAK");
		}
		if (string.IsNullOrEmpty(base.NavigateUrl) && base.List != null)
		{
			string keyOrValueToEncode = base.List.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture);
			string text = 8.ToString(CultureInfo.InvariantCulture);
			base.NavigateUrl = base.Web.ServerRelativeUrl + ((base.Web.ServerRelativeUrl[base.Web.ServerRelativeUrl.Length - 1] == '/') ? "" : "/") + SPUtility.ContextLayoutsFolder + "/listform.aspx?ListId=" + SPHttpUtility.UrlKeyValueEncode(keyOrValueToEncode) + "&PageType=" + text + "&Source=" + SPHttpUtility.UrlKeyValueEncode(SPHttpUtility.UrlPathEncodeEx(RedirectUrl, allowHashParameter: true));
		}
		base.PermissionContext = PermissionContext.CurrentFolder;
		if (base.Permissions == SPBasePermissions.EmptyMask)
		{
			base.Permissions = SPBasePermissions.AddListItems;
		}
	}

	private void ConvertThisButtonToDiscussionReplyButton()
	{
		SPListItem listItem = base.ListItem;
		if (listItem == null)
		{
			Visible = false;
			return;
		}
		if (string.IsNullOrEmpty(base.Text))
		{
			base.Text = SPHttpUtility.NoEncode(SPResource.GetString("ReplyToThisItem"));
		}
		if (string.IsNullOrEmpty(base.ImageUrl))
		{
			base.ImageUrl = SPHttpUtility.NoEncode("/" + SPUtility.ContextLayoutsFolder + "/images/newitem.gif");
		}
		if (string.IsNullOrEmpty(AccessKey))
		{
			AccessKey = SPResource.GetString("ButtonTextNewItemAK");
		}
		if (string.IsNullOrEmpty(base.NavigateUrl) && base.List != null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string keyOrValueToEncode = base.List.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture);
			string text = 8.ToString(CultureInfo.InvariantCulture);
			stringBuilder.Append(base.Web.ServerRelativeUrl + ((base.Web.ServerRelativeUrl.Length == 1) ? "" : "/") + SPUtility.ContextLayoutsFolder + "/listform.aspx?ListId=" + SPHttpUtility.UrlKeyValueEncode(keyOrValueToEncode) + "&PageType=" + text);
			stringBuilder.Append("&Source=");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(SPHttpUtility.UrlPathEncodeEx(RedirectUrl, allowHashParameter: true)));
			stringBuilder.Append("&RootFolder=");
			string text2 = (string)listItem["FileRef"];
			if (listItem.FileSystemObjectType != SPFileSystemObjectType.Folder)
			{
				text2 = "/" + SPUtility.GetUrlDirectory(text2);
			}
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(text2));
			stringBuilder.Append("&ContentTypeId=");
			stringBuilder.Append(SPBuiltInContentTypeId.Message.ToString());
			stringBuilder.Append("&DiscussionParentID=");
			stringBuilder.Append(listItem.ID.ToString(CultureInfo.InvariantCulture));
			base.NavigateUrl = stringBuilder.ToString();
		}
	}
}
