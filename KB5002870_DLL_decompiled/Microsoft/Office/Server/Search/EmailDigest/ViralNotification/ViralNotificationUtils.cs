using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration.EmailDigest;
using Microsoft.Office.Server.Search.EmailDigest.Common;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.EmailDigest.ViralNotification;

internal static class ViralNotificationUtils
{
	private const string ULSPrefix = "ViralNotificationUtils::";

	internal const string IconFileExtension = ".png";

	internal const string DelveIconName = "Delve_1.4xTiny";

	internal const string ViralEmailContentIdUrlParameter = "viralEmailContentId";

	internal const string ViralClickIdUrlParameter = "viralClickId";

	internal const string DelveAndroidAppLink = "https://play.google.com/store/apps/details?id=com.microsoft.delvemobile";

	internal const string DelveIOSAppLink = "https://itunes.apple.com/us/app/office-delve-for-office-365/id969258781?mt=8";

	internal const string ViralEmailHeaderImageLink = "https://gallery.mailchimp.com/c35080e7f56599a08f35c7fba/images/38036623-de3d-4326-bd83-cc30465a038e.png";

	private const string ColorCSS = "<a style='color:#999;' href={0}>";

	private const string AnchorTag = "</a>";

	private const string RedirectPath = "{0}/{1}/email.ashx?url={2}&id={3}&sourceType={4}";

	private const string LearnMoreDelveLink = "http://go.microsoft.com/fwlink/p/?LinkId=398523";

	private const string UnsubscribePath = "{0}/{1}/unsubscribe.aspx?id={2}&sourceType={3}";

	private static readonly Random random = new Random();

	private static Dictionary<string, string> SubjectStrings = new Dictionary<string, string>
	{
		{ "ViralNotificationSubjectA", "People are interested in your work" },
		{ "ViralNotificationSubjectB", "{0} people have visited your profile page" }
	};

	internal static DelveIcon GetDelveIcon()
	{
		return CommonUtils.GetDelveIcon("Delve_1.4xTiny", ".png");
	}

	internal static Dictionary<string, string> CommonStrings()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("ViralNotificationSubject", "You Have Been Delved !");
		dictionary.Add("WeeklyActivity", "{0} {1} visited your profile page in Delve because they're interested in your work.");
		dictionary.Add("DelveIntro", "You can make it easier for people to find you by editing your Delve profile page.");
		dictionary.Add("ViralAppText", "Or try Delve on iOS or Android");
		dictionary.Add("UseDelveText", "You can use Delve to easily find documents your colleagues are working on.");
		dictionary.Add("Unsubscribe", "We hope you found this message useful. You're receiving this email because you have a work or school account in Office 365. If you prefer not to receive emails like this, {0}click here to unsubscribe.{1}");
		dictionary.Add("LearnMore", "And don't worry, your colleagues can only see what they already have access to {0}Learn more about Delve.{1}");
		dictionary.Add("Microsoft", "Microsoft");
		return dictionary;
	}

	internal static void WriteSlapiLog(SPSimpleUsageEvent spSimpleUsageEvent)
	{
		CommonUtils.WriteSlapiLog(spSimpleUsageEvent);
	}

	internal static Guid GetGuidFromStringId(string requestId)
	{
		return CommonUtils.GetGuidFromStringId(requestId);
	}

	internal static string GetRedirectUrl(string delveUserPath, string url, Guid contentId)
	{
		try
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}/{1}/email.ashx?url={2}&id={3}&sourceType={4}", new Uri(delveUserPath).GetLeftPart(UriPartial.Authority), CommonUtils.layoutFolder, url, contentId, "ViralNotification");
		}
		catch (ArgumentNullException ex)
		{
			ULS.SendTraceTag(7644309u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "ViralNotificationUtils::Delve url is empty. {0}", ex.GetType());
			return string.Empty;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(7644310u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "ViralNotificationUtils::Delve url could not be processed. {0}", ex2.GetType());
			return string.Empty;
		}
	}

	internal static string GetUnsubscribeLink(string delveUserPath, ViralNotificationContent viralNotificationContent)
	{
		Guid guidLinkedWithContentId = GetGuidLinkedWithContentId(viralNotificationContent, "unsubscribe");
		try
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}/{1}/unsubscribe.aspx?id={2}&sourceType={3}", new Uri(delveUserPath).GetLeftPart(UriPartial.Authority), CommonUtils.layoutFolder, guidLinkedWithContentId, "ViralNotification");
		}
		catch (ArgumentNullException ex)
		{
			ULS.SendTraceTag(7644311u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "ViralNotificationUtils::Delve unsubscribe url is empty. {0}", ex.GetType());
			return string.Empty;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(7644312u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "ViralNotificationUtils::Delve unsubscribe url could not be processed. {0}", ex2.GetType());
			return string.Empty;
		}
	}

	internal static string GetRandomEmailSubject(ViralNotificationContent viralNotificationContent)
	{
		int index = random.Next(SubjectStrings.Count - 1);
		KeyValuePair<string, string> keyValuePair = SubjectStrings.ElementAt(index);
		viralNotificationContent.SlapiLogEntries["ViralEmailSubjectType"] = keyValuePair.Key;
		viralNotificationContent.SlapiLogEntries["ViralEmailSubject"] = keyValuePair.Value.ToString();
		return keyValuePair.Value.ToString();
	}

	internal static string GetDelveProfileRedirectUrl(string delveUserPath, ViralNotificationContent viralNotificationContent)
	{
		Guid guidLinkedWithContentId = GetGuidLinkedWithContentId(viralNotificationContent, "profileredirect");
		return GetRedirectUrl(delveUserPath, delveUserPath, guidLinkedWithContentId);
	}

	internal static string GetLearnMoreDelveRedirectUrl(string delveUserPath, ViralNotificationContent viralNotificationContent)
	{
		Guid guidLinkedWithContentId = GetGuidLinkedWithContentId(viralNotificationContent, "learnmore");
		return GetRedirectUrl(delveUserPath, "http://go.microsoft.com/fwlink/p/?LinkId=398523", guidLinkedWithContentId);
	}

	internal static void PopulateApplinks(string delveUserPath, ViralNotificationContent viralNotificationContent)
	{
		Guid guidLinkedWithContentId = GetGuidLinkedWithContentId(viralNotificationContent, "androidApp");
		viralNotificationContent.ViralLinkToDelveAndroid = GetRedirectUrl(delveUserPath, "https://play.google.com/store/apps/details?id=com.microsoft.delvemobile", guidLinkedWithContentId);
		Guid guidLinkedWithContentId2 = GetGuidLinkedWithContentId(viralNotificationContent, "iOSApp");
		viralNotificationContent.ViralLinkToDelveIOS = GetRedirectUrl(delveUserPath, "https://itunes.apple.com/us/app/office-delve-for-office-365/id969258781?mt=8", guidLinkedWithContentId2);
		Guid guidLinkedWithContentId3 = GetGuidLinkedWithContentId(viralNotificationContent, "headerImageLink");
		viralNotificationContent.ViralEmailHeaderImageLink = GetRedirectUrl(delveUserPath, "https://gallery.mailchimp.com/c35080e7f56599a08f35c7fba/images/38036623-de3d-4326-bd83-cc30465a038e.png", guidLinkedWithContentId3);
	}

	internal static void SetViralEmailText(ViralNotificationContent content, ViralNotificationRecipient viralNotificationRecipient)
	{
		if (viralNotificationRecipient.ViewedCount == 1)
		{
			content.WeeklyActivityText = string.Format(CommonStrings()["WeeklyActivity"], viralNotificationRecipient.ViewedCount, "person");
		}
		else
		{
			content.WeeklyActivityText = string.Format(CommonStrings()["WeeklyActivity"], viralNotificationRecipient.ViewedCount, "people");
		}
		content.WeeklyActivityText = CommonStrings()["WeeklyActivity"].Replace("{0}", Convert.ToString(viralNotificationRecipient.ViewedCount));
		content.ViralUnsubscribeText = content.UnsubscribeText;
		content.ViralIntroText = CommonStrings()["DelveIntro"];
		content.ViralAppText = CommonStrings()["ViralAppText"];
		content.UseDelveText = CommonStrings()["UseDelveText"];
		content.ViralDelveIcon = content.DelveIcon;
		content.ViralLinkToDelve = content.LinkToDelve;
		content.ViralMicrosoftText = CommonStrings()["Microsoft"];
		content.ViralServiceName = content.ServiceName;
		content.ProfileViewedCount = Convert.ToString(viralNotificationRecipient.ViewedCount);
		try
		{
			content.ViralLearnMoreText = CommonStrings()["LearnMore"].Replace("{0}", string.Format(CultureInfo.InvariantCulture, "<a style='color:#999;' href={0}>", new object[1] { content.LinkToLearnMoreDelve })).Replace("{1}", "</a>");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7644313u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ViralNotificationUtils::Failed to extract LearnMore Text {0}", ex.GetType());
		}
	}

	internal static Guid GetGuidLinkedWithContentId(ViralNotificationContent content, string clickKey)
	{
		Guid result = Guid.NewGuid();
		content.SlapiLogEntries[clickKey] = result.ToString();
		return result;
	}

	internal static void LogSlapiEntries(ViralNotificationContent content)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary["EventType"] = "Usage";
		string value = "ViralNotification#{{" + string.Join(", ", content.SlapiLogEntries.Select((KeyValuePair<string, object> kvp) => $"\"{kvp.Key}\":\"{kvp.Value.ToString()}\"")) + "}}";
		dictionary["Message"] = value;
		SPSimpleUsageEventLog.WriteLog("PulseWeb", dictionary);
	}
}
