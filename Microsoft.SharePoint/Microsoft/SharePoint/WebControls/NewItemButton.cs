using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002346 RID: 9030
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class NewItemButton : FormButton
	{
		// Token: 0x1700699F RID: 27039
		// (get) Token: 0x0601624B RID: 90699 RVA: 0x008792C0 File Offset: 0x008774C0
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

		// Token: 0x0601624C RID: 90700 RVA: 0x008792D8 File Offset: 0x008774D8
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
				this.ConvertThisButtonToDiscussionReplyButton();
			}
			if (string.IsNullOrEmpty(base.Text))
			{
				if (base.List.BaseTemplate == SPListTemplateType.Survey)
				{
					base.Text = SPHttpUtility.NoEncode(SPResource.GetString("ButtonTextNewResponse", new object[0]));
				}
				else
				{
					base.Text = SPHttpUtility.NoEncode(SPResource.GetString("ButtonTextNewItem", new object[0]));
				}
			}
			if (string.IsNullOrEmpty(base.ImageUrl))
			{
				base.ImageUrl = SPHttpUtility.NoEncode("/" + SPUtility.ContextLayoutsFolder + "/images/newitem.gif");
			}
			if (string.IsNullOrEmpty(this.AccessKey))
			{
				this.AccessKey = SPResource.GetString("ButtonTextNewItemAK", new object[0]);
			}
			if (string.IsNullOrEmpty(base.NavigateUrl) && base.List != null)
			{
				string text = base.List.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture);
				string text2 = 8.ToString(CultureInfo.InvariantCulture);
				base.NavigateUrl = string.Concat(new string[]
				{
					base.Web.ServerRelativeUrl,
					(base.Web.ServerRelativeUrl[base.Web.ServerRelativeUrl.Length - 1] == '/') ? "" : "/",
					SPUtility.ContextLayoutsFolder,
					"/listform.aspx?ListId=",
					SPHttpUtility.UrlKeyValueEncode(text),
					"&PageType=",
					text2,
					"&Source=",
					SPHttpUtility.UrlKeyValueEncode(SPHttpUtility.UrlPathEncodeEx(this.RedirectUrl, true))
				});
			}
			base.PermissionContext = PermissionContext.CurrentFolder;
			if (base.Permissions == SPBasePermissions.EmptyMask)
			{
				base.Permissions = SPBasePermissions.AddListItems;
			}
		}

		// Token: 0x0601624D RID: 90701 RVA: 0x008794FC File Offset: 0x008776FC
		private void ConvertThisButtonToDiscussionReplyButton()
		{
			SPListItem listItem = base.ListItem;
			if (listItem == null)
			{
				this.Visible = false;
				return;
			}
			if (string.IsNullOrEmpty(base.Text))
			{
				base.Text = SPHttpUtility.NoEncode(SPResource.GetString("ReplyToThisItem", new object[0]));
			}
			if (string.IsNullOrEmpty(base.ImageUrl))
			{
				base.ImageUrl = SPHttpUtility.NoEncode("/" + SPUtility.ContextLayoutsFolder + "/images/newitem.gif");
			}
			if (string.IsNullOrEmpty(this.AccessKey))
			{
				this.AccessKey = SPResource.GetString("ButtonTextNewItemAK", new object[0]);
			}
			if (string.IsNullOrEmpty(base.NavigateUrl) && base.List != null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				string text = base.List.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture);
				string text2 = 8.ToString(CultureInfo.InvariantCulture);
				stringBuilder.Append(string.Concat(new string[]
				{
					base.Web.ServerRelativeUrl,
					(base.Web.ServerRelativeUrl.Length == 1) ? "" : "/",
					SPUtility.ContextLayoutsFolder,
					"/listform.aspx?ListId=",
					SPHttpUtility.UrlKeyValueEncode(text),
					"&PageType=",
					text2
				}));
				stringBuilder.Append("&Source=");
				stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(SPHttpUtility.UrlPathEncodeEx(this.RedirectUrl, true)));
				stringBuilder.Append("&RootFolder=");
				string text3 = (string)listItem["FileRef"];
				if (listItem.FileSystemObjectType != SPFileSystemObjectType.Folder)
				{
					text3 = "/" + SPUtility.GetUrlDirectory(text3);
				}
				stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(text3));
				stringBuilder.Append("&ContentTypeId=");
				stringBuilder.Append(SPBuiltInContentTypeId.Message.ToString());
				stringBuilder.Append("&DiscussionParentID=");
				stringBuilder.Append(listItem.ID.ToString(CultureInfo.InvariantCulture));
				base.NavigateUrl = stringBuilder.ToString();
			}
		}
	}
}
