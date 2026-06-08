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
[XmlRoot(Namespace = "urn:schemas-microsoft-com:RelatedGroupsWebPart")]
public sealed class RelatedGroupsWebPart : WebPart, INamingContainer
{
	private long GroupID;

	public RelatedGroupsWebPart()
	{
		GroupID = long.MinValue;
		CssRegistration.Register("Themable/portal.css");
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter output)
	{
		FetchDataFromUrl();
		if (GroupID <= 0)
		{
			return;
		}
		MemberGroup memberGroup = DiscussionHelper.GetMemberGroup(GroupID);
		MemberGroup[] relatedGroups = memberGroup.GetRelatedGroups();
		if (relatedGroups.Length <= 0)
		{
			ULS.SendTraceTag(897086513u, ULSCat.msoulscat_relatedgroupswebpart_cs, ULSTraceLevel.Verbose, "No related groups were found for group Id:{0} MailNickName: {1}", memberGroup.Id, memberGroup.MailNickName);
			return;
		}
		output.Write("<table cellspacing=0 cellpadding=4 width=\"100%\" style=\"table-layout:fixed;word-wrap:break-word;\">");
		output.Write("<tr><td class=\"ms-vb ms-announcementtitle \" id=\"RelGroups_DLNameLabel\">");
		output.Write("<span class=\"ms-profilevalue\">");
		SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)6570), (TextWriter)output);
		output.Write("</span></td><td class=\"ms-vb ms-announcementtitle \" id=\"RelGroups_MembersLabel\"><span>");
		SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)6571), (TextWriter)output);
		output.Write("</span></td></tr>");
		for (int i = 0; i < relatedGroups.Length; i = checked(i + 1))
		{
			string text = "RelGroups_DLName" + i;
			_ = "RelGroups_DLMemCount" + i;
			output.Write("<tr><td valign=top class=\"ms-formbody\" id=\"" + text + "\"><span class=\"ms-profilevalue\">");
			output.Write("<a href=");
			SPHttpUtility.HtmlUrlAttributeEncode("discussion.aspx?GroupId=" + DiscussionHelper.GetNormalizedIDFromDBMemberGroupID(relatedGroups[i].Id).ToString(CultureInfo.InvariantCulture.NumberFormat), (TextWriter)output);
			output.Write(">");
			SPHttpUtility.HtmlEncode(relatedGroups[i].DisplayName, (TextWriter)output);
			output.Write("</a></span></td><td valign=top class=\"ms-formbody\" id=\"" + text + "\"><span class=\"ms-profilevalue\">");
			SPHttpUtility.HtmlEncode(relatedGroups[i].Count.ToString(CultureInfo.InvariantCulture.NumberFormat), (TextWriter)output);
			output.Write("</span></td></tr>");
		}
		output.Write("</table>");
		((WebPart)this).RenderWebPart(output);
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
				ULS.SendTraceTag(897086514u, ULSCat.msoulscat_relatedgroupswebpart_cs, ULSTraceLevel.Unexpected, "RelatedGroupsWebPart: The ID for the group was not in the URL");
			}
		}
		catch (FormatException ex)
		{
			ULS.SendTraceTag(897086515u, ULSCat.msoulscat_relatedgroupswebpart_cs, ULSTraceLevel.High, "RelatedGroupsWebPart: Could not convert the URL query string parameter to Int64 value {0}", ex.ToString());
		}
	}
}
