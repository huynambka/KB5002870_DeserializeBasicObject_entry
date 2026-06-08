using System;
using System.Globalization;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class CommunityStats : SPControl
{
	protected override void Render(HtmlTextWriter output)
	{
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		if (!CommunityUtils.IsCommunitySiteFeatureActivated(contextWeb))
		{
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.WriteEncodedText(StringResourceManager.GetString((LocStringId)8147));
			output.RenderEndTag();
			return;
		}
		int result = -1;
		if (contextWeb.AllProperties.ContainsKey("Community_MembersCount"))
		{
			string text = contextWeb.AllProperties["Community_MembersCount"] as string;
			if (!string.IsNullOrEmpty(text) && !int.TryParse(text, out result))
			{
				ULS.SendTraceTag(2404571u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Medium, "members count property is invalid");
			}
		}
		if (result == -1)
		{
			SPList communityList = FunctionalityEnablers.GetCommunityList(contextWeb, FunctionalityEnablers.CommunityListType.MembersList);
			result = communityList.ItemCount;
		}
		checked
		{
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WexLegacyCommunityTimeUpdate))
			{
				DateTime result2 = default(DateTime);
				string text2 = string.Empty;
				string text3 = string.Empty;
				string text4 = string.Empty;
				if (contextWeb.AllProperties.ContainsKey("Community_LastUpdated"))
				{
					string text5 = contextWeb.AllProperties["Community_LastUpdated"] as string;
					if (!string.IsNullOrEmpty(text5) && !DateTime.TryParse(text5, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal, out result2))
					{
						ULS.SendTraceTag(8914578u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Medium, "community last updated date time property is invalid");
					}
				}
				if (contextWeb.AllProperties.ContainsKey("Category_Name"))
				{
					text2 = contextWeb.AllProperties["Category_Name"] as string;
					text2 = SPHttpUtility.HtmlEncode(text2);
					if (string.IsNullOrEmpty(text2))
					{
						ULS.SendTraceTag(8914579u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Medium, "category name property is invalid");
					}
				}
				if (contextWeb.AllProperties.ContainsKey("Category_URL"))
				{
					text3 = contextWeb.AllProperties["Category_URL"] as string;
					text3 = SPHttpUtility.HtmlEncode(text3);
					if (string.IsNullOrEmpty(text3))
					{
						ULS.SendTraceTag(8914580u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Medium, "category url property is invalid");
					}
				}
				if (result2 != default(DateTime))
				{
					text4 = SPRelativeDateTime.GetRelativeDateString(contextWeb, DateTime.UtcNow, result2);
				}
				output.AddAttribute("class", CommunitiesConstants.ActivityContainerDivClass);
				output.RenderBeginTag("div");
				output.AddAttribute("class", "ms-webpart-titleText");
				output.RenderBeginTag("div");
				output.WriteEncodedText(SPUtility.GetLocalizedString("$Resources:spscore,Dashboard_WebPart_Title", (string)null, (uint)CultureInfo.CurrentUICulture.LCID));
				output.RenderEndTag();
				output.AddAttribute("class", CommunitiesConstants.ActivityStatsDivClass);
				output.RenderBeginTag("div");
				output.RenderBeginTag("ul");
				output.Write(CommunitiesConstants.CommunityActivityListItemFormat, ((Control)(object)this).ClientID + "Members", string.Format(CultureInfo.CurrentCulture, CommunitiesConstants.CommunityActivityNumberFormat, new object[1] { string.Format(CultureInfo.CurrentUICulture, SPLocUtility.GetLocalizedCountValue(StringResourceManager.GetString((LocStringId)8152), StringResourceManager.GetString((LocStringId)8153), result), new object[1] { result }) }));
				if (!string.IsNullOrEmpty(text4))
				{
					output.Write(CommunitiesConstants.CommunityActivityListItemFormat, ((Control)(object)this).ClientID + "CommunityLastUpdated", string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8137), new object[1] { text4 }));
				}
				if (!string.IsNullOrEmpty(text2))
				{
					output.Write(StringResourceManager.GetString((LocStringId)8138), string.Format(CommunitiesConstants.CategoryLink, text3, text2));
				}
				output.RenderEndTag();
				output.RenderEndTag();
				output.RenderEndTag();
				return;
			}
			int result3 = -1;
			int result4 = -1;
			if (contextWeb.AllProperties.ContainsKey("Community_TopicsCount"))
			{
				string text6 = contextWeb.AllProperties["Community_TopicsCount"] as string;
				if (!string.IsNullOrEmpty(text6) && !int.TryParse(text6, out result3))
				{
					ULS.SendTraceTag(2404572u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Medium, "topics count property is invalid");
				}
			}
			if (contextWeb.AllProperties.ContainsKey("Community_RepliesCount"))
			{
				string text7 = contextWeb.AllProperties["Community_RepliesCount"] as string;
				if (!string.IsNullOrEmpty(text7) && !int.TryParse(text7, out result4))
				{
					ULS.SendTraceTag(2404573u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Medium, "replies count property is invalid");
				}
			}
			if (result3 == -1 || result4 == -1)
			{
				SPList communityList2 = FunctionalityEnablers.GetCommunityList(contextWeb, FunctionalityEnablers.CommunityListType.DiscussionsList);
				result3 = communityList2.RootFolder.ItemCount;
				result4 = communityList2.ItemCount - result3;
			}
			output.AddAttribute("class", CommunitiesConstants.ActivityContainerDivClass);
			output.RenderBeginTag("div");
			output.AddAttribute("class", "ms-webpart-titleText");
			output.RenderBeginTag("div");
			output.WriteEncodedText(SPUtility.GetLocalizedString("$Resources:spscore,Dashboard_WebPart_Title", (string)null, (uint)CultureInfo.CurrentUICulture.LCID));
			output.RenderEndTag();
			output.AddAttribute("class", CommunitiesConstants.ActivityStatsDivClass);
			output.RenderBeginTag("div");
			output.RenderBeginTag("ul");
			output.Write(CommunitiesConstants.CommunityActivityListItemFormat, ((Control)(object)this).ClientID + "Members", string.Format(CultureInfo.CurrentUICulture, SPLocUtility.GetLocalizedCountValue(StringResourceManager.GetString((LocStringId)8152), StringResourceManager.GetString((LocStringId)8153), result), new object[1] { string.Format(CultureInfo.CurrentCulture, CommunitiesConstants.CommunityActivityNumberFormat, new object[1] { result }) }));
			output.Write(CommunitiesConstants.CommunityActivityListItemFormat, ((Control)(object)this).ClientID + "Discussions", string.Format(CultureInfo.CurrentUICulture, SPLocUtility.GetLocalizedCountValue(StringResourceManager.GetString((LocStringId)8150), StringResourceManager.GetString((LocStringId)8151), result3), new object[1] { string.Format(CultureInfo.CurrentCulture, CommunitiesConstants.CommunityActivityNumberFormat, new object[1] { result3 }) }));
			output.Write(CommunitiesConstants.CommunityActivityListItemFormat, ((Control)(object)this).ClientID + "Replies", string.Format(CultureInfo.CurrentUICulture, SPLocUtility.GetLocalizedCountValue(StringResourceManager.GetString((LocStringId)8148), StringResourceManager.GetString((LocStringId)8149), result4), new object[1] { string.Format(CultureInfo.CurrentCulture, CommunitiesConstants.CommunityActivityNumberFormat, new object[1] { result4 }) }));
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderEndTag();
		}
	}
}
