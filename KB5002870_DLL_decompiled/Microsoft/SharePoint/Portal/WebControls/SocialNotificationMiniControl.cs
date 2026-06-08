using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.SocialData;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Designer(typeof(DesignTimeHtmlProviderDesigner))]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class SocialNotificationMiniControl : SocialNotificationBase
{
	public SocialNotificationMiniControl()
	{
		base.NotificationMessageFormat = "<span style='padding:3px;'>{0}</span>";
	}

	protected override void OnLoad(EventArgs e)
	{
		if (Visible)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<div class=\"ms-mini-socialNotif-Container\">");
			if ((base.AvailableSocialItemType & SocialItemType.Tag) != 0)
			{
				stringBuilder.Append("<a class=\"ms-mini-socialNotif\" id=\"AddQuickTag_" + ClientID + "\"");
				stringBuilder.Append(base.ILikeItAttr);
				stringBuilder.Append("><span><span><img style=\"border:0\" id=\"AddQuickTagImg_" + ClientID);
				stringBuilder.Append("\" alt=\"" + HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)7770)));
				stringBuilder.Append("\" src=\"" + ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "QuickTagILikeIt_24.png"));
				stringBuilder.Append("\"/></span></span></a>");
			}
			stringBuilder.Append("<a class=\"ms-mini-socialNotif\" id=\"TagsAndNotes_" + ClientID + "\"");
			stringBuilder.Append(base.TagsAndNotesAttr);
			stringBuilder.Append("><span><span><img style=\"border:0\" id=\"TagsAndNotesImg_" + ClientID);
			stringBuilder.Append("\" alt=\"" + HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)7768)));
			stringBuilder.Append("\" src=\"" + ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "SocialTagsAndNotes_24.png"));
			stringBuilder.Append("\"/></span></span></a>");
			stringBuilder.Append("</div>");
			Controls.Add(new LiteralControl(stringBuilder.ToString()));
			base.OnLoad(e);
		}
	}
}
