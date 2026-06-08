using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.SocialData;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Designer(typeof(DesignTimeHtmlProviderDesigner))]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class SocialNotificationControl : SocialNotificationBase
{
	public SocialNotificationControl()
	{
		base.NotificationMessageFormat = "{0}";
		base.TagsAndNotesHasClusteredImgStyle = "border:0; left:-0px !important;top:-332px !important;position:absolute;";
	}

	protected override void OnLoad(EventArgs e)
	{
		if (Visible)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<div class=\"ms-socialNotif-Container\">");
			stringBuilder.Append("<span class=\"ms-socialNotif-groupSeparator\"></span>");
			if ((base.AvailableSocialItemType & SocialItemType.Tag) != 0)
			{
				stringBuilder.Append("<a class=\"ms-socialNotif\" id=\"AddQuickTag_" + ClientID + "\"");
				stringBuilder.Append(base.ILikeItAttr);
				stringBuilder.Append("><span><span style=\"");
				stringBuilder.Append("height:32px;width:32px;position:relative;display:inline-block;overflow:hidden;");
				stringBuilder.Append("\"><img style=\"border:0; ");
				stringBuilder.Append("left:-0px !important;top:-132px !important;position:absolute;");
				stringBuilder.Append("\" id=\"AddQuickTagImg_" + ClientID);
				stringBuilder.Append("\" alt=\"" + HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)7770)));
				stringBuilder.Append("\" src=\"/_layouts/15/images/mossfgimg.png?rev=43");
				stringBuilder.Append("\"/></span><span class=\"ms-socialNotif-text\">");
				stringBuilder.Append(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7769)));
				stringBuilder.Append("</span></span></a>");
			}
			stringBuilder.Append("<a class=\"ms-socialNotif\" id=\"TagsAndNotes_" + ClientID + "\"");
			stringBuilder.Append(base.TagsAndNotesAttr);
			stringBuilder.Append("><span><span style=\"");
			stringBuilder.Append("height:32px;width:32px;position:relative;display:inline-block;overflow:hidden;");
			stringBuilder.Append("\"><img style=\"border:0; ");
			stringBuilder.Append("left:-0px !important;top:-300px !important;position:absolute;");
			stringBuilder.Append("\" id=\"TagsAndNotesImg_" + ClientID);
			stringBuilder.Append("\" alt=\"" + HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)7768)));
			stringBuilder.Append("\" src=\"/_layouts/15/images/mossfgimg.png?rev=43");
			stringBuilder.Append("\"/></span><span class=\"ms-socialNotif-text\">");
			stringBuilder.Append(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7766)));
			stringBuilder.Append("</span></span></a>");
			stringBuilder.Append("</div>");
			Controls.Add(new LiteralControl(stringBuilder.ToString()));
			base.OnLoad(e);
		}
	}
}
