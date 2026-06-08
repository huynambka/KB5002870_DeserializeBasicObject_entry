using System;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Microfeed;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Portal.Infrastructure;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class FeedRedirectorPage : LayoutsPageBase
{
	private const string AtMentionType = "MENTION";

	private const string HashTagType = "TAG";

	private const string PrivacySettingsType = "PRIVACY";

	protected void Page_Load(object sender, EventArgs e)
	{
		string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "type");
		string value2 = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "value");
		if (string.IsNullOrEmpty(value) || string.IsNullOrEmpty(value2))
		{
			ULS.SendTraceTag(2418121u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "FeedRedirectorPage.Page_Load: Some arguments missing.");
			ErrorUtils.RedirectToStandardErrorPage(StringResourceManager.GetString((LocStringId)8095));
			return;
		}
		string text;
		switch (value.ToUpperInvariant())
		{
		case "MENTION":
			text = BuildRedirectForAtMention(value2);
			break;
		case "TAG":
			text = BuildRedirectForHashTag(value2);
			break;
		case "PRIVACY":
			text = BuildRedirectForPrivacySettings(value2);
			break;
		default:
			ULS.SendTraceTag(2418122u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "FeedRedirectorPage.Page_Load: Invalid redirection type.");
			ErrorUtils.RedirectToStandardErrorPage(StringResourceManager.GetString((LocStringId)8095));
			return;
		}
		if (!SPUtility.Redirect(text, (SPRedirectFlags)2, ((Control)(object)this).Context))
		{
			ErrorUtils.RedirectToStandardErrorPage(StringResourceManager.GetString((LocStringId)8095));
		}
	}

	private string BuildRedirectForHashTag(string tag)
	{
		//IL_00b0: Expected O, but got Unknown
		try
		{
			string tagProfilePageUrl = MBUtilities.GetTagProfilePageUrl(GetMySiteHost());
			if (tagProfilePageUrl == null)
			{
				ULS.SendTraceTag(2418123u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Monitorable, "FeedRedirectorPage.BuildRedirectForHashTag: Unable to locate tag page");
				ErrorUtils.RedirectToStandardErrorPage(StringResourceManager.GetString((LocStringId)8096));
				return null;
			}
			TaxonomySession taxonomySession = new TaxonomySession(((UnsecuredLayoutsPageBase)this).Site);
			TermStore defaultKeywordsTermStore = taxonomySession.DefaultKeywordsTermStore;
			TermSet hashTagsTermSet = defaultKeywordsTermStore.HashTagsTermSet;
			TermCollection terms = hashTagsTermSet.GetTerms(tag, trimUnavailable: false);
			if (terms.Count != 1)
			{
				ULS.SendTraceTag(2476128u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Monitorable, "FeedRedirectorPage.BuildRedirectForHashTag: Unable to locate tag");
				ErrorUtils.RedirectToStandardErrorPage(StringResourceManager.GetString((LocStringId)8096));
				return null;
			}
			Term term = terms[0];
			return MBUtilities.ComposeTagProfileUrl(tagProfilePageUrl, term.Id);
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(2418124u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Monitorable, "FeedRedirectorPage.BuildRedirectForHashTag: Exception when building tag url:" + ((object)ex2).ToString());
			ErrorUtils.RedirectToStandardErrorPage(StringResourceManager.GetString((LocStringId)8096));
			return null;
		}
	}

	private static string GetMySiteHost()
	{
		if (UserProfileManager.IsAvailable(SPServiceContext.Current))
		{
			UserProfile userProfile = ProfileLoader.GetProfileLoader().GetUserProfile();
			if (userProfile != null)
			{
				return userProfile.UserProfileManager.MySiteHostUrl;
			}
		}
		return null;
	}

	private static string BuildRedirectForAtMention(string accountName)
	{
		//IL_0064: Expected O, but got Unknown
		try
		{
			accountName = MicrofeedEntityDictionary.DecodedClaimsProfileLookupName(accountName);
			UserProfile userProfile = MBUtilities.GetUserProfile(accountName, SPServiceContext.Current);
			if (userProfile == null || userProfile.PublicUrl == null)
			{
				ULS.SendTraceTag(2418125u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Monitorable, "FeedRedirectorPage.BuildRedirectForHashTag: Unable to locate profile for user " + accountName);
				ErrorUtils.RedirectToStandardErrorPage(StringResourceManager.GetString((LocStringId)8098));
				return null;
			}
			return userProfile.PublicUrl.ToString();
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(2418126u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Monitorable, "FeedRedirectorPage.BuildRedirectForAtMention: Exception when building user url:" + ((object)ex2).ToString());
			ErrorUtils.RedirectToStandardErrorPage(StringResourceManager.GetString((LocStringId)8098));
			return null;
		}
	}

	private static string BuildRedirectForPrivacySettings(string sourceUrl)
	{
		//IL_0014: Expected O, but got Unknown
		try
		{
			return UserProfileGlobal.GetEditProfileUrl(SPServiceContext.Current, sourceUrl, "Preferences");
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(2418127u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Monitorable, "FeedRedirectorPage.BuildRedirectForPrivacySettings: Exception when building privacy settings url:" + ((object)ex2).ToString());
			ErrorUtils.RedirectToStandardErrorPage(StringResourceManager.GetString((LocStringId)8097));
			return null;
		}
	}
}
