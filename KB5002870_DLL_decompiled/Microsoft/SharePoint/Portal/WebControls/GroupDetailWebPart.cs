using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Xml.Serialization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:GroupDetailWebPart")]
public sealed class GroupDetailWebPart : WebPart, INamingContainer
{
	private long GroupID;

	public GroupDetailWebPart()
	{
		GroupID = long.MinValue;
		CssRegistration.Register("Themable/portal.css");
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter output)
	{
		FetchDataFromUrl();
		if (GroupID > 0)
		{
			MemberGroup memberGroup = DiscussionHelper.GetMemberGroup(GroupID);
			output.Write("<table cellspacing=0 cellpadding=4 width=\"100%\" style=\"table-layout:fixed;word-wrap:break-word;\">");
			output.Write("<tr><td class=\"ms-vb ms-announcementtitle ms-smallsectionline\" id=\"GroupDetail_ValueTitle\">");
			output.Write("<span class=\"ms-profilevalue\">");
			SPHttpUtility.HtmlEncode(memberGroup.DisplayName, (TextWriter)output);
			output.Write("</span></td></tr>");
			output.Write("<tr><td valign=top class=\"ms-formbody\" id=\"GroupDetail_ValueDescription\"><span class=\"ms-profilevalue\">");
			SPHttpUtility.HtmlEncode(memberGroup.DisplayName, (TextWriter)output);
			output.Write("</span></td></tr>");
			output.Write("</table>");
			output.Write("<table cellspacing=\"0\" cellpadding=\"2\" border=\"0\" style=\"border-collapse:collapse;\">");
			output.Write("<tr><td class=\"ms-smallheader ms-smallsectionline\" colspan=\"2\"><span class=\"ms-profileheader\">");
			SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)6566), (TextWriter)output);
			output.Write("</span></td></tr>");
			output.Write("<tr><td class=\"ms-formlabel ms-rightAlign\" valign=\"top\" style=\"white-space:nowrap;\">");
			output.Write("<span class=\"ms-profilelabel\">");
			SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)6567), (TextWriter)output);
			output.Write("</span></td>");
			output.Write("<td valign=\"top\" width=\"65%\"><span class=\"ms-profilevalue\">");
			output.Write("<a href=");
			SPHttpUtility.HtmlUrlAttributeEncode("mailto:" + memberGroup.MailNickName, (TextWriter)output);
			output.Write(">");
			SPHttpUtility.HtmlEncode(memberGroup.MailNickName, (TextWriter)output);
			output.Write("</a></span></td></tr>");
			output.Write("<tr><td class=\"ms-formlabel ms-rightAlign\" valign=\"top\" style=\"white-space:nowrap;\">");
			output.Write("<span class=\"ms-profilelabel\">");
			SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)6568), (TextWriter)output);
			output.Write("</span></td>");
			output.Write("<td valign=\"top\" width=\"65%\"><span class=\"ms-profilevalue\">");
			SPHttpUtility.HtmlEncode(memberGroup.LastUpdate.ToShortDateString(), (TextWriter)output);
			output.Write("</span></td></tr>");
			output.Write("<tr><td class=\"ms-formlabel ms-rightAlign\" valign=\"top\" style=\"white-space:nowrap;\">");
			output.Write("<span class=\"ms-profilelabel\">");
			SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)6569), (TextWriter)output);
			output.Write("</span></td>");
			output.Write("<td valign=\"top\" width=\"65%\"><span class=\"ms-profilevalue\">");
			SPHttpUtility.HtmlEncode(memberGroup.Count.ToString(CultureInfo.InvariantCulture.NumberFormat), (TextWriter)output);
			output.Write("</span></td></tr>");
			output.Write("</table>");
			((WebPart)this).RenderWebPart(output);
		}
	}

	private void FetchDataFromUrl()
	{
		try
		{
			if (SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "GroupID") != null)
			{
				GroupID = SPRequestParameterUtility.GetValue<long?>(((Control)(object)this).Page.Request, "GroupID", (IFormatProvider)CultureInfo.InvariantCulture.NumberFormat, (SPRequestParameterSource)0, 0).Value;
			}
			else
			{
				ULS.SendTraceTag(897086328u, ULSCat.msoulscat_groupdetailwebpart_cs, ULSTraceLevel.Unexpected, "GroupDetailWebPart: The ID for the group was not in the URL");
			}
		}
		catch (FormatException ex)
		{
			ULS.SendTraceTag(897086329u, ULSCat.msoulscat_groupdetailwebpart_cs, ULSTraceLevel.High, "GroupDetailWebPart: Could not convert the URL query string parameter to Int64 value {0}", ex.ToString());
		}
	}
}
