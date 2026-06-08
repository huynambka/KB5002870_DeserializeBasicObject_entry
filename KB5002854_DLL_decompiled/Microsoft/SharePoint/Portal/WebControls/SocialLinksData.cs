using System.Globalization;
using Microsoft.Office.Server;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class SocialLinksData
{
	public readonly string DocumentsText;

	public readonly string DocumentsUrl;

	public readonly string NewsfeedText;

	public readonly string NewsfeedUrl;

	public readonly string SitesText;

	public readonly string SitesUrl;

	public readonly string YammerText;

	public readonly string YammerUrl;

	public static SocialLinksData GetSocialLinks(string mySiteHostUrl, string personalDocumentsHostUrl = null, string personalSitesHostUrl = null)
	{
		bool isSiteHybird = true;
		bool isDocumentsHostHybrid = true;
		if (string.IsNullOrEmpty(personalDocumentsHostUrl))
		{
			personalDocumentsHostUrl = mySiteHostUrl;
			isDocumentsHostHybrid = false;
		}
		if (string.IsNullOrEmpty(personalSitesHostUrl))
		{
			personalSitesHostUrl = mySiteHostUrl;
			isSiteHybird = false;
		}
		return new SocialLinksData(isSiteHybird, isDocumentsHostHybrid, mySiteHostUrl, personalDocumentsHostUrl, personalSitesHostUrl);
	}

	private SocialLinksData(bool isSiteHybird, bool isDocumentsHostHybrid, string mySiteHostURL, string personalDocumentsHostUrl, string personalSitesHostUrl)
	{
		if (SPContext.Current == null)
		{
			personalSitesHostUrl = personalDocumentsHostUrl;
		}
		NewsfeedText = StringResourceManager.GetString((LocStringId)7098);
		YammerText = "Yammer";
		SitesText = (ServerApplication.IsSPO ? StringResourceManager.GetString((LocStringId)7099) : StringResourceManager.GetString((LocStringId)4109));
		DocumentsText = SPUtility.GetLocalizedString("$Resources:spscore,OneDrive;", (string)null, checked((uint)CultureInfo.CurrentUICulture.LCID));
		NewsfeedUrl = SPUrlUtility.CombineUrl(mySiteHostURL, "/default.aspx");
		YammerUrl = "https://go.microsoft.com/fwlink/?LinkId=327802";
		SitesUrl = SPUrlUtility.CombineUrl(personalSitesHostUrl, SPUrlUtility.CombineUrl(SPUtility.RELATIVE_LAYOUTS_LATESTVERSION, ServerApplication.IsSPO ? ("/MySite.aspx?MySiteRedirect=AllSites" + (isSiteHybird ? "&Source=SP2016" : "")) : "/sharepoint.aspx"));
		DocumentsUrl = SPUrlUtility.CombineUrl(personalDocumentsHostUrl, SPUrlUtility.CombineUrl(SPUtility.RELATIVE_LAYOUTS_LATESTVERSION, "/MySite.aspx?MySiteRedirect=AllDocuments" + (isDocumentsHostHybrid ? "&Source=SP2016" : "")));
	}
}
