using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class GroupDocumentsStaticProvider : SPNavigationProvider
{
	protected override bool IsEditable => false;

	private void AddStaticNode(SiteMapNodeCollection children, string nodeUrl, string title, string ariaLabel)
	{
		SiteMapNode value = ((!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DocLibAccessbility)) ? new SiteMapNode((SiteMapProvider)(object)this, nodeUrl, nodeUrl, title, title) : new SiteMapNode((SiteMapProvider)(object)this, nodeUrl, nodeUrl, title, string.IsNullOrEmpty(ariaLabel) ? title : ariaLabel));
		children.Add(value);
	}

	public override SiteMapNodeCollection GetChildNodes(SiteMapNode parent)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		if (parent == null || SPContext.Current == null || SPContext.Current.Site == null || SPContext.Current.Web == null)
		{
			return null;
		}
		if (!(HttpContext.Current.Handler is Page))
		{
			return null;
		}
		if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GroupsDocLibInSites) || !GroupsUtility.IsGroupSite(SPContext.Current))
		{
			ULS.SendTraceTag(7616198u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, "Either groupsdoclibinsites flight is off or a site is not a group site.");
			return null;
		}
		UserProfile userProfile = null;
		try
		{
			userProfile = ProfileLoader.GetProfileLoader().GetUserProfile(bCreateIfNotExist: true, bPlaceHolder: true);
			if (userProfile == null)
			{
				return null;
			}
		}
		catch
		{
			return null;
		}
		SiteMapNodeCollection siteMapNodeCollection = null;
		SPWeb rootWeb = new SPSite(userProfile.PersonalUrl.AbsoluteUri).RootWeb;
		if (parent.Key == ((SiteMapProvider)(object)this).GetRootNodeCore().Key)
		{
			siteMapNodeCollection = new SiteMapNodeCollection();
			AddChildNodesForGroupSite(siteMapNodeCollection, rootWeb);
		}
		return siteMapNodeCollection;
	}

	private void AddChildNodesForGroupSite(SiteMapNodeCollection nodes, SPWeb personalWeb)
	{
		string strUrl = UrlUtility.EnsureTrailingSlash(personalWeb.Site.ServerRelativeUrl) + SPUtility.ContextLayoutsFolder + "/MySite.aspx";
		string nodeUrl = UrlUtility.SafeAppendQueryStringParameter(strUrl, "MySiteRedirect", "AllDocuments");
		checked
		{
			string localizedString = SPUtility.GetLocalizedString("$Resources:core,My_Files;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			string localizedString2 = SPUtility.GetLocalizedString("$Resources:spscore,MySiteLeftNavDocuments_AriaLabel;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			AddStaticNode(nodes, nodeUrl, localizedString, localizedString2);
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OneDriveRecentDocsPage))
			{
				string nodeUrl2 = UrlUtility.SafeAppendQueryStringParameter(strUrl, "MySiteRedirect", "RecentDocuments");
				localizedString = SPUtility.GetLocalizedString("$Resources:core,MruDocsWebPartTitle;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				localizedString2 = SPUtility.GetLocalizedString("$Resources:spscore,MySiteRecentDocuments_AriaLabel;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				AddStaticNode(nodes, nodeUrl2, localizedString, localizedString2);
			}
			string nodeUrl3 = UrlUtility.SafeAppendQueryStringParameter(strUrl, "MySiteRedirect", "SharedDocuments");
			localizedString = SPUtility.GetLocalizedString("$Resources:spscore,PeopleFeatures_DocumentsSharedWithMeView_Text;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			localizedString2 = SPUtility.GetLocalizedString("$Resources:spscore,MySiteSharedWithMe_AriaLabel;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			AddStaticNode(nodes, nodeUrl3, localizedString, localizedString2);
			string nodeUrl4 = UrlUtility.SafeAppendQueryStringParameter(strUrl, "MySiteRedirect", "FollowedDocuments");
			localizedString = SPUtility.GetLocalizedString("$Resources:spscore,ContentFollowingOnet_Views_FollowedDocumentsDisplayName;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			localizedString2 = SPUtility.GetLocalizedString("$Resources:spscore,MySiteLeftNavFollowedDocs_AriaLabel;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			AddStaticNode(nodes, nodeUrl4, localizedString, localizedString2);
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SitesDocuments) && personalWeb.Site.WebApplication.IsUserLicensedForEntity("MySites"))
			{
				string nodeUrl5 = UrlUtility.SafeAppendQueryStringParameter(strUrl, "MySiteRedirect", "SiteFolders");
				localizedString = SPUtility.GetLocalizedString("$Resources:spscore,SitesDocuments_QuickLaunch;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				localizedString2 = SPUtility.GetLocalizedString("$Resources:spscore,MySiteLeftSharedFolders_AriaLabel;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				AddStaticNode(nodes, nodeUrl5, localizedString, localizedString2);
			}
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.LeftNavRecycleBin))
			{
				string nodeUrl6 = UrlUtility.SafeAppendQueryStringParameter(strUrl, "MySiteRedirect", "AdminRecycleBin");
				localizedString = SPUtility.GetLocalizedString("$Resources:spscore,MySiteLeftNav_RecycleBin;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				localizedString2 = SPUtility.GetLocalizedString("$Resources:spscore,MySiteRecycleBin_AriaLabel;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				AddStaticNode(nodes, nodeUrl6, localizedString, localizedString2);
			}
		}
	}
}
