using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Portal.UserProfiles;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class MySiteDocumentStaticProvider : SPNavigationProvider
{
	private const string CURRENTNODE = "MySiteDocumentStaticProvider_CurrentNode";

	private static SiteMapNode Current
	{
		get
		{
			return (SiteMapNode)_GetContextValue("MySiteDocumentStaticProvider_CurrentNode");
		}
		set
		{
			if (HttpContext.Current != null)
			{
				HttpContext.Current.Items["MySiteDocumentStaticProvider_CurrentNode"] = value;
			}
		}
	}

	public override SiteMapNode CurrentNode
	{
		get
		{
			if (Current == null)
			{
				((SiteMapProvider)(object)this).GetRootNodeCore();
			}
			return Current;
		}
	}

	protected override bool IsEditable => false;

	private static object _GetContextValue(string key)
	{
		if (HttpContext.Current == null)
		{
			return null;
		}
		return HttpContext.Current.Items[key];
	}

	private void AddStaticNode(SiteMapNodeCollection children, string nodeUrl, string title, string ariaLabel)
	{
		SiteMapNode siteMapNode = ((!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DocLibAccessbility)) ? new SiteMapNode((SiteMapProvider)(object)this, nodeUrl, nodeUrl, title, title) : new SiteMapNode((SiteMapProvider)(object)this, nodeUrl, nodeUrl, title, string.IsNullOrEmpty(ariaLabel) ? title : ariaLabel));
		children.Add(siteMapNode);
		if (SPAlternateUrl.ContextUri.AbsolutePath.ToUpperInvariant().Contains(nodeUrl.ToUpperInvariant()))
		{
			Current = siteMapNode;
		}
	}

	public override SiteMapNodeCollection GetChildNodes(SiteMapNode parent)
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected O, but got Unknown
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected O, but got Unknown
		if (parent == null || SPContext.Current == null || SPContext.Current.Site == null || SPContext.Current.Web == null)
		{
			return null;
		}
		if (!(HttpContext.Current.Handler is Page page))
		{
			return null;
		}
		UserProfile userProfile = null;
		try
		{
			userProfile = ProfilePropertyLoader.GetPageProfile(page);
			if (userProfile == null)
			{
				return null;
			}
			if (!userProfile.IsPlaceHolder)
			{
				SPPageContentManager.RegisterStartupScript(page, ((object)this).GetType(), "__MybraryPlaceHolder__", "document['UserProfileIsFull'] = true;");
			}
		}
		catch
		{
			return null;
		}
		bool isSelf = userProfile.IsSelf;
		if (isSelf && (!userProfile.PersonalSiteCapabilities.HasFlag(PersonalSiteCapabilities.Social) || userProfile.IsPlaceHolder))
		{
			SPMonitoredScope val = new SPMonitoredScope("MySiteDocumentStaticProvider: Check SocialDataStore feature activation", uint.MaxValue, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter(0) });
			try
			{
				if (SPContext.Current.Site.Features[FeatureIds.SocialDataStore] == null && !userProfile.IsPlaceHolder)
				{
					return null;
				}
				if (userProfile.IsPlaceHolder && SPContext.Current.Site.Features[FeatureIds.SocialDataStore] != null)
				{
					SPPageContentManager.RegisterStartupScript(page, ((object)this).GetType(), "__HasSocialDataSource__", "document['HasSocialDataSource'] = true;");
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		SiteMapNodeCollection siteMapNodeCollection = null;
		SPWeb web = SPContext.Current.Web;
		if (parent.Key == ((SiteMapProvider)(object)this).GetRootNodeCore().Key)
		{
			siteMapNodeCollection = new SiteMapNodeCollection();
			if (!isSelf)
			{
				AddChildNodesForVisitor(siteMapNodeCollection, userProfile, web);
			}
			else
			{
				AddChildNodesForOwner(siteMapNodeCollection, web);
			}
		}
		return siteMapNodeCollection;
	}

	private void AddChildNodesForVisitor(SiteMapNodeCollection nodes, UserProfile userProfile, SPWeb personalWeb)
	{
		string text = (userProfile.IsPlaceHolder ? "" : userProfile.UserProfileManager.MySiteHostUrl);
		string strValue = (string)userProfile["AccountName"].Value;
		checked
		{
			string localizedString = SPUtility.GetLocalizedString("$Resources:spscore,GlobalQuickLaunch_ProfileNotSelf_Text;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			localizedString = string.Format(CultureInfo.CurrentUICulture, localizedString, new object[1] { SearchCommon.TrimAndChopStringBySize(userProfile.DisplayName, 50) });
			string strUrl = SPUrlUtility.CombineUrl(text, "person.aspx");
			AddStaticNode(nodes, UrlUtility.SafeAppendQueryStringParameter(strUrl, "accountname", strValue), SPHttpUtility.HtmlEncode(localizedString), SPHttpUtility.HtmlEncode(localizedString));
			string mySiteDocumentLibraryFullUrl = MySiteDocumentLibraryUtil.GetMySiteDocumentLibraryFullUrl(personalWeb);
			string localizedString2 = SPUtility.GetLocalizedString("$Resources:core,cui_TabDocuments;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			AddStaticNode(nodes, mySiteDocumentLibraryFullUrl, localizedString2, null);
			if (SocialUtility.CanUseSocialFeatures(SPContext.Current))
			{
				string localizedString3 = SPUtility.GetLocalizedString("$Resources:spscore,GlobalQuickLaunch_People_Text;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				string strUrl2 = SPUrlUtility.CombineUrl(text, "mypeople.aspx");
				AddStaticNode(nodes, UrlUtility.SafeAppendQueryStringParameter(strUrl2, "accountname", strValue), localizedString3, null);
			}
			if (MySiteHostQuickLaunchProvider.WebHasPersonalBlog(personalWeb))
			{
				MySiteHostQuickLaunchProvider.AddBlogNode(personalWeb, (SiteMapProvider)(object)this, nodes, redirect: false);
			}
			string localizedString4 = SPUtility.GetLocalizedString("$Resources:spscore,GlobalQuickLaunch_Apps_Text;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			Page objPage = HttpContext.Current.Handler as Page;
			ProfilePropertyLoader profilePropertyLoader = ProfilePropertyLoader.FindLoader(objPage);
			string text2 = ((profilePropertyLoader != null && profilePropertyLoader.IsSkyDrivePage) ? SPContext.Current.Web.Url : userProfile.PersonalUrl.AbsoluteUri);
			string text3 = SPUrlUtility.CombineUrl(text2, SPUtility.ContextLayoutsFolder);
			AddStaticNode(nodes, SPUrlUtility.CombineUrl(text3, "viewlsts.aspx"), localizedString4, null);
		}
	}

	private void AddChildNodesForOwner(SiteMapNodeCollection nodes, SPWeb personalWeb)
	{
		string mySiteDocumentLibraryFullUrl = MySiteDocumentLibraryUtil.GetMySiteDocumentLibraryFullUrl(personalWeb);
		checked
		{
			string localizedString = SPUtility.GetLocalizedString("$Resources:core,My_Files;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			string localizedString2 = SPUtility.GetLocalizedString("$Resources:spscore,MySiteLeftNavDocuments_AriaLabel;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			AddStaticNode(nodes, mySiteDocumentLibraryFullUrl, localizedString, localizedString2);
			string webLayoutsFolder = SPUtility.GetWebLayoutsFolder(personalWeb);
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OneDriveRecentDocsPage))
			{
				mySiteDocumentLibraryFullUrl = SPUrlUtility.CombineUrl(webLayoutsFolder, "/RecentDocuments.aspx");
				localizedString = SPUtility.GetLocalizedString("$Resources:core,MruDocsWebPartTitle;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				localizedString2 = SPUtility.GetLocalizedString("$Resources:spscore,MySiteRecentDocuments_AriaLabel;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				AddStaticNode(nodes, mySiteDocumentLibraryFullUrl, localizedString, localizedString2);
			}
			ULS.SendTraceTag(3281617u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Verbose, "Adding Shared With Me link to quick nav.");
			mySiteDocumentLibraryFullUrl = SPUrlUtility.CombineUrl(personalWeb.ServerRelativeUrl, "/Documents/Forms/SharedWithMe.aspx");
			localizedString = SPUtility.GetLocalizedString("$Resources:spscore,PeopleFeatures_DocumentsSharedWithMeView_Text;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			localizedString2 = SPUtility.GetLocalizedString("$Resources:spscore,MySiteSharedWithMe_AriaLabel;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			AddStaticNode(nodes, mySiteDocumentLibraryFullUrl, localizedString, localizedString2);
			mySiteDocumentLibraryFullUrl = SPUrlUtility.CombineUrl(personalWeb.ServerRelativeUrl, "/Social/FollowedContent.aspx");
			localizedString = SPUtility.GetLocalizedString("$Resources:spscore,ContentFollowingOnet_Views_FollowedDocumentsDisplayName;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			localizedString2 = SPUtility.GetLocalizedString("$Resources:spscore,MySiteLeftNavFollowedDocs_AriaLabel;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			AddStaticNode(nodes, mySiteDocumentLibraryFullUrl, localizedString, localizedString2);
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SitesDocuments) && personalWeb.Site.WebApplication.IsUserLicensedForEntity("MySites"))
			{
				if (SocialDataStoreFeatureReceiver.HasFeatureUpgradedTo(personalWeb, new Version("15.0.14.0")))
				{
					ULS.SendTraceTag(4257569u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Verbose, "Adding Groups and Sites documents link to quick nav when MyGroupsDocuments features are enabled in the current flight and SocialDataStore feature is at expected version or later.");
					mySiteDocumentLibraryFullUrl = SPUrlUtility.CombineUrl(personalWeb.ServerRelativeUrl, "/Social/SitesDocuments.aspx");
					localizedString = SPUtility.GetLocalizedString("$Resources:spscore,SitesDocuments_QuickLaunch;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
					localizedString2 = SPUtility.GetLocalizedString("$Resources:spscore,MySiteLeftSharedFolders_AriaLabel;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
					AddStaticNode(nodes, mySiteDocumentLibraryFullUrl, localizedString, localizedString2);
				}
				else
				{
					ULS.SendTraceTag(4257570u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Verbose, "SocialDataStore feature has not been upgraded to the expected version, Groups and Sites documents link is not shown.");
				}
			}
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.LeftNavRecycleBin))
			{
				mySiteDocumentLibraryFullUrl = SPUrlUtility.CombineUrl(webLayoutsFolder, "/AdminRecycleBin.aspx");
				mySiteDocumentLibraryFullUrl = UrlUtility.SafeAppendQueryStringParameter(mySiteDocumentLibraryFullUrl, "mysite", "1");
				localizedString = SPUtility.GetLocalizedString("$Resources:spscore,MySiteLeftNav_RecycleBin;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				localizedString2 = SPUtility.GetLocalizedString("$Resources:spscore,MySiteRecycleBin_AriaLabel;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				AddStaticNode(nodes, mySiteDocumentLibraryFullUrl, localizedString, localizedString2);
			}
		}
	}
}
