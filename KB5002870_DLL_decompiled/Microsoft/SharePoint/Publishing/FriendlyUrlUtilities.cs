using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing.Design;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing;

internal static class FriendlyUrlUtilities
{
	private static readonly string[] TaxonomyNavigationProviderPrecedence = new string[2] { "CurrentNavigationTaxonomyProvider", "GlobalNavigationTaxonomyProvider" };

	private static string LayoutFolder => "_catalogs/masterpage";

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	internal static PublishingPage CreateNewFriendlyUrlPage(PublishingPage sourcePage, NavigationTerm targetTerm, bool doChangeChildren, bool doChangeSiblings)
	{
		return CreateNewFriendlyUrlPage(sourcePage, targetTerm, doChangeChildren, doChangeSiblings, isCatalog: false);
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	internal static PublishingPage CreateNewFriendlyUrlPage(PublishingPage sourcePage, NavigationTerm targetTerm, bool doChangeChildren, bool doChangeSiblings, bool isCatalog)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Invalid comparison between Unknown and I4
		targetTerm.RequireEditable();
		SPFile file = sourcePage.ListItem.File;
		SPFolder parentFolder = file.ParentFolder;
		string url = parentFolder.Url;
		PublishingWeb publishingWeb = sourcePage.PublishingWeb;
		string value = targetTerm.Title.Value;
		string uniquePageName = PublishingPage.GetUniquePageName(value, tryNakedToken: true, publishingWeb, doRemoveInvalidUrlChars: true, parentFolder);
		string text = CommonUtilities.ConcatUrls(url, uniquePageName);
		string strUrl = CommonUtilities.ConcatUrls(parentFolder.ServerRelativeUrl, uniquePageName);
		file.CopyTo(text);
		PublishingPage publishingPage = publishingWeb.GetPublishingPage(strUrl);
		SPFile file2 = publishingPage.ListItem.File;
		if (file2.RequiresCheckout && (int)file2.CheckOutType == 2)
		{
			publishingPage.CheckOut();
		}
		publishingPage.Title = targetTerm.Title.Value;
		publishingPage.Update();
		try
		{
			SetFriendlyUrlForNavTerm(publishingPage, targetTerm, doChangeChildren, doChangeSiblings, string.Empty, isCatalog, doResetChildren: false);
			targetTerm.GetTaxonomyTermStore().CommitAll();
		}
		catch (TermStoreOperationException ex)
		{
			ULS.SendTraceTag(2885762u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "TermStoreOperationException: failed to create friendly URL for newly created page {0}. {1}", publishingPage.Url, ex.ToString());
			((SPItem)publishingPage.ListItem).Delete();
			throw;
		}
		TaxonomyNavigation.FlushTermSetFromCache(publishingWeb.Web, targetTerm.TermSet);
		ULS.SendTraceTag(1435105u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Created topic page for term '{2}' by copying '{0}' to '{1}'", file.Url, text, targetTerm.TaxonomyName);
		return publishingPage;
	}

	internal static void SetSharedPageForNavTerm(NavigationTerm navTerm, PublishingPage page, PublishingPage viewerPage)
	{
		SetSharedPageForNavTerm(navTerm, page, includeInNavigation: true, NavigationLinkType.FriendlyUrl, viewerPage);
	}

	internal static void GetContextPageAndTerm(TaxonomyNavigationContext taxNavContext, HttpRequest request, SPSite currentSite, SPWeb currentWeb, out PublishingPage currentPage, out Term friendlyUrlTerm, out SPWeb pageWebToClose)
	{
		currentPage = null;
		friendlyUrlTerm = null;
		pageWebToClose = null;
		if (taxNavContext != null && taxNavContext.FriendlyUrlTerm != null)
		{
			friendlyUrlTerm = taxNavContext.GetReaderElevatedNavigationTermIfAuthorized();
			currentPage = GetSharedPageForTerm(taxNavContext.FriendlyUrlTerm, currentWeb);
			return;
		}
		string text = ((request.QueryString["source"] == null) ? request.UrlReferrer.AbsoluteUri : request.QueryString["source"]);
		if (!string.IsNullOrEmpty(text) && currentSite != null)
		{
			currentPage = PublishingPage.GetPublishingPage(text, currentSite, out pageWebToClose);
		}
	}

	internal static void SetSharedPageForNavTerm(NavigationTerm navTerm, PublishingPage page, bool includeInNavigation, NavigationLinkType linkType, PublishingPage viewerPage)
	{
		switch (linkType)
		{
		case NavigationLinkType.FriendlyUrl:
			SetFriendlyUrlForNavTerm(page, navTerm, doChangeDefaultForChildren: true, doChangeSiblings: false, string.Empty, isCatalog: false, doResetChildren: false);
			if (viewerPage != null)
			{
				SetFriendlyUrlForNavTerm(viewerPage, navTerm, doChangeDefaultForChildren: true, doChangeSiblings: false, string.Empty, isCatalog: true, doResetChildren: false);
			}
			break;
		case NavigationLinkType.SimpleLink:
		{
			string siteCollectionRelativeUrlForPage = CommonUtilities.GetSiteCollectionRelativeUrlForPage(page);
			navTerm.LinkType = NavigationLinkType.SimpleLink;
			navTerm.SimpleLinkUrl = siteCollectionRelativeUrlForPage.ToString();
			break;
		}
		}
		if (!includeInNavigation)
		{
			navTerm.ExcludeFromCurrentNavigation = true;
			navTerm.ExcludeFromGlobalNavigation = true;
		}
	}

	internal static void ResetChildTermsToUseDefaultUrls(NavigationTerm currentNavTerm, bool isCatalog)
	{
		foreach (NavigationTerm term in currentNavTerm.Terms)
		{
			if (isCatalog)
			{
				term.CatalogTargetUrl.UsesDefaultValue = true;
				term.CatalogTargetUrlForChildTerms.UsesDefaultValue = true;
			}
			else
			{
				term.TargetUrl.UsesDefaultValue = true;
				term.TargetUrlForChildTerms.UsesDefaultValue = true;
			}
			ResetChildTermsToUseDefaultUrls(term, isCatalog);
		}
	}

	internal static void SetFriendlyUrlForNavTerm(PublishingPage targetPage, NavigationTerm navigationTerm, bool doChangeDefaultForChildren, bool doChangeSiblings, string viewerPageUrl, bool isCatalog, bool doResetChildren)
	{
		string siteCollectionRelativeUrlForPage = CommonUtilities.GetSiteCollectionRelativeUrlForPage(targetPage);
		if (navigationTerm.LinkType != NavigationLinkType.FriendlyUrl)
		{
			navigationTerm.LinkType = NavigationLinkType.FriendlyUrl;
		}
		if (isCatalog)
		{
			navigationTerm.CatalogTargetUrl.CustomValue = siteCollectionRelativeUrlForPage;
		}
		else
		{
			navigationTerm.TargetUrl.CustomValue = siteCollectionRelativeUrlForPage;
		}
		if (doChangeDefaultForChildren)
		{
			if (isCatalog)
			{
				navigationTerm.CatalogTargetUrlForChildTerms.CustomValue = siteCollectionRelativeUrlForPage;
			}
			else
			{
				navigationTerm.TargetUrlForChildTerms.CustomValue = siteCollectionRelativeUrlForPage;
			}
			if (doResetChildren)
			{
				ResetChildTermsToUseDefaultUrls(navigationTerm, isCatalog);
			}
		}
		if (!string.IsNullOrEmpty(viewerPageUrl))
		{
			HttpUrlBuilder httpUrlBuilder = HttpUrlBuilder.CreateRelativeUrlFromPath(HttpUrlRelativity.WebRelative, viewerPageUrl);
			navigationTerm.CatalogTargetUrl.CustomValue = httpUrlBuilder.ToString();
			navigationTerm.CatalogTargetUrlForChildTerms.CustomValue = httpUrlBuilder.ToString();
		}
		if (!doChangeSiblings)
		{
			return;
		}
		NavigationTermSetItem navigationTermSetItem = navigationTerm.Parent;
		if (navigationTermSetItem == null)
		{
			navigationTermSetItem = navigationTerm.TermSet;
		}
		foreach (NavigationTerm term in navigationTermSetItem.Terms)
		{
			if (term.Id != navigationTerm.Id)
			{
				if (isCatalog)
				{
					term.CatalogTargetUrl.CustomValue = siteCollectionRelativeUrlForPage;
				}
				else
				{
					term.TargetUrl.CustomValue = siteCollectionRelativeUrlForPage;
				}
			}
		}
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	internal static string CreateTermAndFriendlyUrl(string suggestedTermName, NavigationTermSetItem navTermSetItem, PublishingPage targetPage)
	{
		return CreateTermAndFriendlyUrl(suggestedTermName, navTermSetItem, targetPage, doCreateFriendlyUrl: true, doAddToNav: true, doAddAsSibling: true);
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	internal static string CreateTermAndFriendlyUrl(string suggestedTermName, NavigationTermSetItem currentTermOrTermSet, PublishingPage targetPage, bool doCreateFriendlyUrl, bool doAddToNav)
	{
		return CreateTermAndFriendlyUrl(suggestedTermName, currentTermOrTermSet, targetPage, doCreateFriendlyUrl, doAddToNav, doAddAsSibling: true);
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	internal static string CreateTermAndFriendlyUrl(string suggestedTermName, NavigationTermSetItem currentTermOrTermSet, PublishingPage targetPage, bool doCreateFriendlyUrl, bool doAddToNav, bool doAddAsSibling)
	{
		string empty = string.Empty;
		string termName = suggestedTermName;
		NavigationTermSetItem newFriendlyUrlParent = GetNewFriendlyUrlParent(currentTermOrTermSet, doAddAsSibling);
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.PublishingPageTermSetCacheFlush))
		{
			TermStore taxonomyTermStore = currentTermOrTermSet.GetTaxonomyTermStore();
			if (newFriendlyUrlParent is NavigationTermSet)
			{
				TermSet termSet = taxonomyTermStore.GetTermSet(newFriendlyUrlParent.Id);
				taxonomyTermStore.RemoveItemFromCache(termSet);
			}
			else
			{
				Term term = taxonomyTermStore.GetTerm(newFriendlyUrlParent.Id);
				taxonomyTermStore.RemoveItemFromCache(term);
			}
			newFriendlyUrlParent = GetNewFriendlyUrlParent(currentTermOrTermSet, doAddAsSibling);
		}
		newFriendlyUrlParent.RequireEditable();
		int num = 0;
		while (newFriendlyUrlParent.Terms.Any((NavigationTerm navigationTerm2) => navigationTerm2.TaxonomyName == termName))
		{
			num = checked(num + 1);
			termName = suggestedTermName + num.ToString(CultureInfo.InvariantCulture);
		}
		NavigationTerm navigationTerm = newFriendlyUrlParent.CreateTerm(termName, doCreateFriendlyUrl ? NavigationLinkType.FriendlyUrl : NavigationLinkType.SimpleLink);
		SetSharedPageForNavTerm(navigationTerm, targetPage, doAddToNav, navigationTerm.LinkType, null);
		navigationTerm.GetTaxonomyTermStore().CommitAll();
		TaxonomyNavigation.FlushTermSetFromCache(targetPage.PublishingWeb.Web, navigationTerm.TermSet);
		if (navigationTerm.LinkType == NavigationLinkType.FriendlyUrl)
		{
			return GetServerRelativeFriendlyUrl(navigationTerm);
		}
		return targetPage.ListItem.File.ServerRelativeUrl;
	}

	internal static NavigationTermSetItem GetNewFriendlyUrlParent(NavigationTermSetItem currentTermOrTermSet, bool doAddAsSibling)
	{
		NavigationTermSetItem navigationTermSetItem = null;
		if (doAddAsSibling)
		{
			if (currentTermOrTermSet is NavigationTerm navigationTerm)
			{
				if (navigationTerm.Parent != null)
				{
					return navigationTerm.Parent;
				}
				return navigationTerm.TermSet;
			}
			return currentTermOrTermSet;
		}
		return currentTermOrTermSet;
	}

	internal static bool DeleteFriendlyUrlPage(NavigationTerm navigationTerm, SPWeb contextWeb)
	{
		if (CanDeleteFriendlyUrlPage(navigationTerm, contextWeb, out var listItem))
		{
			CommonUtilities.DeleteListItem(listItem);
			return true;
		}
		return false;
	}

	internal static bool CanDeleteFriendlyUrlPage(NavigationTerm navigationTerm, SPWeb contextWeb, out SPListItem listItem)
	{
		listItem = null;
		if (navigationTerm.LinkType != NavigationLinkType.FriendlyUrl)
		{
			ULS.SendTraceTag(1975950u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "DeleteFriendlyUrlPage: Cannot delete page at {0} because the NavigationTerm not of type FriendlyUrl.", navigationTerm.GetResolvedDisplayUrl());
			return false;
		}
		PublishingPage sharedPageForTerm = GetSharedPageForTerm(navigationTerm, contextWeb);
		if (sharedPageForTerm == null)
		{
			ULS.SendTraceTag(1975951u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "DeleteFriendlyUrlPage: Could not find target URL {0} corresponding to friendly URL {1}.", navigationTerm.GetResolvedTargetUrlWithoutQuery(), navigationTerm.GetResolvedDisplayUrl());
			return false;
		}
		listItem = sharedPageForTerm.ListItem;
		return true;
	}

	internal static void DeleteFriendlyUrlTerm(NavigationTerm navigationTerm)
	{
		string taxonomyName = navigationTerm.TaxonomyName;
		string taxonomyName2 = navigationTerm.TermSet.TaxonomyName;
		if (navigationTerm.Terms.Count > 0)
		{
			navigationTerm.LinkType = NavigationLinkType.SimpleLink;
			navigationTerm.SimpleLinkUrl = string.Empty;
			ULS.SendTraceTag(1975952u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "DeleteFriendlyUrlPageAction: (N-FURL) Converted navigation node '{0}|{1}' to heading-only", taxonomyName2, taxonomyName);
		}
		else if (navigationTerm.IsPinned)
		{
			navigationTerm.ExcludeFromGlobalNavigation = true;
			navigationTerm.ExcludeFromCurrentNavigation = true;
			navigationTerm.LinkType = NavigationLinkType.SimpleLink;
			navigationTerm.SimpleLinkUrl = string.Empty;
			ULS.SendTraceTag(1975953u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "DeleteFriendlyUrlPageAction: (N-FURL) Hidden pinned node '{0}|{1}' from navigation", taxonomyName2, taxonomyName);
		}
		else
		{
			navigationTerm.Delete();
			ULS.SendTraceTag(1975954u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "DeleteFriendlyUrlPageAction: (N-FURL) Deleted term corresponding to navigation node '{0}|{1}'", taxonomyName2, taxonomyName);
		}
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	internal static PublishingPage GetSharedPageForTerm(NavigationTerm navTerm, SPWeb contextWeb)
	{
		PublishingPage result = null;
		HttpUrlBuilder resolvedTargetUrlBuilder = navTerm.GetResolvedTargetUrlBuilder(null, null);
		resolvedTargetUrlBuilder.Query.AsString = string.Empty;
		string text = resolvedTargetUrlBuilder.ToString();
		SPListItem val = null;
		try
		{
			val = contextWeb.GetListItem(text);
		}
		catch (FileNotFoundException)
		{
			val = null;
		}
		if (val != null)
		{
			result = new PublishingPage(val);
		}
		return result;
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	internal static string GetFullyQualifiedFriendlyUrl(NavigationTermSetItem navTermSetItem, SPSite site)
	{
		HttpUrlBuilder resolvedDisplayUrlBuilder = navTermSetItem.GetResolvedDisplayUrlBuilder();
		if (resolvedDisplayUrlBuilder.Relativity != HttpUrlRelativity.ServerRelative)
		{
			resolvedDisplayUrlBuilder.TryChangeRelativityTo(HttpUrlRelativity.ServerRelative, site);
		}
		return site.MakeFullUrl(resolvedDisplayUrlBuilder.ToString());
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	internal static string GetServerRelativeFriendlyUrl(NavigationTerm navTerm)
	{
		string empty = string.Empty;
		if (navTerm.LinkType == NavigationLinkType.FriendlyUrl)
		{
			HttpUrlBuilder resolvedDisplayUrlBuilder = navTerm.GetResolvedDisplayUrlBuilder();
			if (resolvedDisplayUrlBuilder.Relativity != HttpUrlRelativity.ServerRelative)
			{
				resolvedDisplayUrlBuilder.TryChangeRelativityTo(HttpUrlRelativity.ServerRelative);
			}
			return resolvedDisplayUrlBuilder.ToString();
		}
		throw new NotSupportedException();
	}

	internal static NavigationTermSetItem GetContextTermOrTermSet(bool nullIfMissing = false)
	{
		NavigationTermSetItem contextTermOrTermSetCore = GetContextTermOrTermSetCore();
		if (contextTermOrTermSetCore == null && !nullIfMissing)
		{
			throw new InvalidOperationException(Resources.GetString("TaxonomyNavNoNavigationTermSetInContext"));
		}
		return contextTermOrTermSetCore;
	}

	private static NavigationTermSetItem GetContextTermOrTermSetCore()
	{
		TaxonomyNavigationContext current = TaxonomyNavigationContext.Current;
		if (current != null && current.NavigationTerm != null)
		{
			return current.NavigationTerm;
		}
		if (SPContext.Current == null)
		{
			return null;
		}
		SPWeb web = SPContext.Current.Web;
		if (web == null)
		{
			return null;
		}
		return GetPreferredTermSetForWeb(web);
	}

	internal static NavigationTermSetItem GetPreferredTermSetForWeb(SPWeb web)
	{
		string[] taxonomyNavigationProviderPrecedence = TaxonomyNavigationProviderPrecedence;
		foreach (string siteMapProviderName in taxonomyNavigationProviderPrecedence)
		{
			NavigationTermSet termSetForWeb = TaxonomyNavigation.GetTermSetForWeb(web, siteMapProviderName, includeInheritedSettings: true);
			if (termSetForWeb != null)
			{
				return termSetForWeb;
			}
		}
		return null;
	}

	internal static string GetNavProviderNameAssociatedWithTermSet(NavigationTermSet navigationTermSet, SPWeb web)
	{
		string result = "";
		string[] taxonomyNavigationProviderPrecedence = TaxonomyNavigationProviderPrecedence;
		foreach (string text in taxonomyNavigationProviderPrecedence)
		{
			NavigationTermSet termSetForWeb = TaxonomyNavigation.GetTermSetForWeb(web, text, includeInheritedSettings: true);
			if (termSetForWeb != null && termSetForWeb.Id == navigationTermSet.Id)
			{
				result = text;
				break;
			}
		}
		return result;
	}

	internal static NavigationTermSet GetContextTermSet(bool nullIfMissing = false)
	{
		NavigationTermSetItem contextTermOrTermSet = GetContextTermOrTermSet(nullIfMissing);
		if (contextTermOrTermSet == null)
		{
			return null;
		}
		if (contextTermOrTermSet is NavigationTermSet result)
		{
			return result;
		}
		return ((NavigationTerm)contextTermOrTermSet).TermSet;
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	internal static PageLayout GetFriendlyUrlPageLayout(PublishingWeb pubWeb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		PageLayout pageLayout = null;
		PageLayout[] availablePageLayouts = pubWeb.GetAvailablePageLayouts(ContentTypeId.SearchBoundPage);
		if (availablePageLayouts.Length > 0)
		{
			return availablePageLayouts[0];
		}
		return pubWeb.DefaultPageLayout;
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	internal static Term GetTaxonomyTerm(TaxonomyWebTaggingControl pickerControl, TaxonomySession taxSession)
	{
		Term result = null;
		if (pickerControl != null)
		{
			List<Term> validatedTerms = pickerControl.GetValidatedTerms();
			if (validatedTerms != null && validatedTerms.Count > 0)
			{
				Term term = validatedTerms[0];
				result = ((taxSession == null) ? term : (GetTaxonomyTerm(term.TermStore.Id, term.TermSet.Id, term.Id, taxSession) as Term));
			}
		}
		return result;
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	internal static TermSetItem GetTaxonomyTerm(Guid termstoreId, Guid termsetId, Guid termId, TaxonomySession taxSession)
	{
		TermSetItem result = null;
		if (taxSession != null)
		{
			TermStore termStore = taxSession.TermStores[termstoreId];
			if (termStore != null)
			{
				TermSet termSet = termStore.GetTermSet(termsetId);
				result = ((!(termId == Guid.Empty)) ? ((TermSetItem)termSet.GetTerm(termId)) : ((TermSetItem)termSet));
			}
		}
		return result;
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	internal static Term GetTaxonomyTerm(TaxonomyWebTaggingControl pickerControl)
	{
		return GetTaxonomyTerm(pickerControl, null);
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	internal static bool ConfigureNavigationTermPicker(TaxonomyWebTaggingControl pickerControl)
	{
		pickerControl.WebServiceUrl = new Uri(SPContext.Current.Web.Url + "/_vti_bin/TaxonomyInternalService.json");
		pickerControl.IsMulti = false;
		pickerControl.IsIncludeDeprecated = false;
		pickerControl.IsIncludeUnavailable = true;
		pickerControl.Language = CultureInfo.CurrentUICulture.LCID;
		pickerControl.IsSpanTermSets = false;
		pickerControl.IsSpanTermStores = false;
		pickerControl.AllowFillIn = true;
		List<NavigationTermSet> list = TaxonomyNavigation.EnumerateNavigationTermSetsForWeb(new CachedAreaLookupBase(SPContext.Current.Web), includeInheritedSettings: true, enableExclusions: false).ToList();
		pickerControl.SSPList = string.Join(";", list.Select((NavigationTermSet ts) => ts.TermStoreId));
		pickerControl.TermSetList = string.Join(";", list.Select((NavigationTermSet ts) => ts.Id));
		pickerControl.IsDisplayPickerButton = list.Count > 0;
		return list.Count > 0;
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	internal static void CreateRollupHierarchy(PublishingWeb currentPublishingWeb, NavigationTermSetItem parentNavTermOrTermSet, TermSetItem taggingItemToAdd, bool doPinning, PublishingPage sharedPage, bool includeParent, PublishingPage viewerPage)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			CommonUtilities.ConfirmNotNull(taggingItemToAdd, "taggingItemToAdd");
			if (includeParent || (taggingItemToAdd.Terms.Count == 0 && taggingItemToAdd is Term))
			{
				AddTaggingHierarchyToNavigation(currentPublishingWeb, parentNavTermOrTermSet, taggingItemToAdd, doPinning, sharedPage, viewerPage);
				return;
			}
			foreach (Term term in taggingItemToAdd.Terms)
			{
				AddTaggingHierarchyToNavigation(currentPublishingWeb, parentNavTermOrTermSet, term, doPinning, sharedPage, viewerPage);
			}
		}
		catch (TermStoreOperationException ex)
		{
			ULS.SendTraceTag(1716367u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Creating rollup hierarchy failed for web '{0}' and parent termset item '{1}'.  Exception: {2}", currentPublishingWeb.Url, taggingItemToAdd.Name, ex.ToString());
			throw new SPException(ex.Message, (Exception)ex);
		}
	}

	internal static string GetNameWithoutExtensionForCatalog(CatalogConnectionSettings currentCatalog, bool forLayout, string termName)
	{
		string result = string.Empty;
		if (currentCatalog != null)
		{
			string text = (string.IsNullOrEmpty(termName) ? currentCatalog.CatalogUrl.GetHashCode().ToString(CultureInfo.InvariantCulture) : termName);
			string resourceName = (forLayout ? "CatalogViewerPageLayoutName" : "CatalogViewerPageName");
			result = Resources.GetFormattedString(resourceName, text);
		}
		return result;
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "21EEBA2C-E56D-475F-A7A6-DC5D17E3D18D", "0AE2BB42-276D-43D3-AC83-A51C54B04C26" })]
	internal static PublishingPage CreateSharedCategoryPage(SPSite site, PublishingWeb currentPublishingWeb, CatalogConnectionSettings catalog, SPListItem masterPageItem, string pageBaseName)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		string formattedString = Resources.GetFormattedString("NavigationRollupPageLayoutName", pageBaseName);
		string uniqueFileName = CommonUtilities.GetUniqueFileName(site.RootWeb, LayoutFolder, formattedString, ".html", removeInvalidUrlChars: true);
		string fileNameWithOutExtension = CommonUtilities.GetFileNameWithOutExtension(uniqueFileName);
		if (string.IsNullOrEmpty(uniqueFileName))
		{
			return null;
		}
		string url = CommonUtilities.ConcatUrls(CommonUtilities.ConcatUrls(site.ServerRelativeUrl, LayoutFolder), fileNameWithOutExtension + ".aspx");
		string newPageLayoutEditablePath = CommonUtilities.ConcatUrls(LayoutFolder, uniqueFileName);
		PublishingPage publishingPage = null;
		DesignFile designFile = (DesignFile)DesignUtilities.GetFileWithStatus(site.RootWeb, masterPageItem);
		SPContentTypeId searchBoundPage = ContentTypeId.SearchBoundPage;
		designFile.CreatePageLayout(newPageLayoutEditablePath, fileNameWithOutExtension, searchBoundPage, catalog, isCategory: true);
		SPFile val = CommonUtilities.TryGetFileFromUrl(url, site.RootWeb);
		if (val != null)
		{
			PageLayout layout = new PageLayout(val.Item);
			string formattedString2 = Resources.GetFormattedString("NavigationRollupPageName", pageBaseName);
			string uniquePageName = PublishingPage.GetUniquePageName(formattedString2, tryNakedToken: true, currentPublishingWeb, doRemoveInvalidUrlChars: true);
			publishingPage = currentPublishingWeb.AddPublishingPage(uniquePageName, layout);
			if (publishingPage != null)
			{
				publishingPage.IsFriendlyUrlPage = true;
				currentPublishingWeb.Update();
			}
		}
		return publishingPage;
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "21EEBA2C-E56D-475F-A7A6-DC5D17E3D18D", "0AE2BB42-276D-43D3-AC83-A51C54B04C26" })]
	internal static PublishingPage CreateCatalogViewerPage(SPSite site, PublishingWeb currentPublishingWeb, CatalogConnectionSettings catalog, SPListItem masterPageItem, string pageBaseName)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		string uniqueFileName = CommonUtilities.GetUniqueFileName(site.RootWeb, LayoutFolder, GetNameWithoutExtensionForCatalog(catalog, forLayout: true, pageBaseName), ".html", removeInvalidUrlChars: true);
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(uniqueFileName);
		if (string.IsNullOrEmpty(uniqueFileName))
		{
			return null;
		}
		string url = CommonUtilities.ConcatUrls(CommonUtilities.ConcatUrls(site.ServerRelativeUrl, LayoutFolder), fileNameWithoutExtension + ".aspx");
		string newPageLayoutEditablePath = CommonUtilities.ConcatUrls(LayoutFolder, uniqueFileName);
		PublishingPage publishingPage = null;
		DesignFile designFile = (DesignFile)DesignUtilities.GetFileWithStatus(site.RootWeb, masterPageItem);
		SPContentTypeId searchBoundPage = ContentTypeId.SearchBoundPage;
		designFile.CreatePageLayout(newPageLayoutEditablePath, fileNameWithoutExtension, searchBoundPage, catalog);
		SPFile val = CommonUtilities.TryGetFileFromUrl(url, site.RootWeb);
		if (val != null)
		{
			PageLayout layout = new PageLayout(val.Item);
			string nameWithoutExtensionForCatalog = GetNameWithoutExtensionForCatalog(catalog, forLayout: false, pageBaseName);
			string uniquePageName = PublishingPage.GetUniquePageName(nameWithoutExtensionForCatalog, tryNakedToken: true, currentPublishingWeb, doRemoveInvalidUrlChars: true);
			publishingPage = currentPublishingWeb.AddPublishingPage(uniquePageName, layout);
			if (publishingPage != null)
			{
				currentPublishingWeb.Update();
			}
		}
		return publishingPage;
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	internal static void AddTaggingHierarchyToNavigation(PublishingWeb currentPublishingWeb, NavigationTermSetItem parentNavTermOrTermSet, TermSetItem taggingItemToAdd, bool doPinning, PublishingPage sharedPage, PublishingPage viewerPage)
	{
		TermSetItem taxonomyTermSetItem = parentNavTermOrTermSet.GetTaxonomyTermSetItem();
		if (taggingItemToAdd is Term sourceTerm)
		{
			Term term = null;
			term = ((!doPinning) ? taxonomyTermSetItem.ReuseTerm(sourceTerm, reuseBranch: true) : taxonomyTermSetItem.ReuseTermWithPinning(sourceTerm));
			NavigationTerm asResolvedByView = NavigationTerm.GetAsResolvedByView(term, parentNavTermOrTermSet.View);
			SetSharedPageForNavTerm(asResolvedByView, sharedPage, viewerPage);
			SearchEngineOptimization.SetTaxonomySeoProperty(asResolvedByView.GetTaxonomyTerm(), "_Sys_Seo_PropBrowserTitle", asResolvedByView.TaxonomyName);
			taxonomyTermSetItem.TermStore.CommitAll();
			TaxonomyNavigation.FlushTermSetFromCache(currentPublishingWeb.Web, term.TermSet);
		}
		else
		{
			if (!(taggingItemToAdd is TermSet termSet))
			{
				return;
			}
			foreach (Term term2 in termSet.Terms)
			{
				AddTaggingHierarchyToNavigation(currentPublishingWeb, parentNavTermOrTermSet, term2, doPinning, sharedPage, viewerPage);
			}
		}
	}

	internal static HttpUrlBuilder GetAdminPageUrlForCurrentTerm(SiteAdminPages page, bool includeSourceUrls, bool preserveExistingUrls)
	{
		HttpUrlBuilder httpUrlBuilder = new HttpUrlBuilder(SiteAdminUrls.GetUrl(page));
		HttpUrlQueryBuilder query = httpUrlBuilder.Query;
		if (HttpContext.Current != null && HttpContext.Current.Request != null)
		{
			NavigationTerm navigationTerm = TaxonomyNavigationContext.Current.NavigationTerm;
			if (navigationTerm != null)
			{
				query.AppendFrom(TaxonomyNavigationContext.GetTargetUrlQuery(navigationTerm, null));
			}
			if (preserveExistingUrls)
			{
				HttpUrlQueryBuilder httpUrlQueryBuilder = new HttpUrlQueryBuilder(HttpContext.Current.Request.QueryString);
				if (httpUrlQueryBuilder["Source"] != null)
				{
					query.AddPair("Source", httpUrlQueryBuilder["Source"]);
					if (httpUrlQueryBuilder["CancelSource"] != null)
					{
						query.AddPair("CancelSource", httpUrlQueryBuilder["CancelSource"]);
					}
					includeSourceUrls = false;
				}
			}
			if (includeSourceUrls)
			{
				HttpUrlBuilder httpUrlBuilder2 = new HttpUrlBuilder(GetCurrentFriendlyUrl());
				string value = httpUrlBuilder2.ToString(HttpUrlEncoding.Iri);
				query.AddPair("Source", value);
				query.AddPair("CancelSource", value);
			}
		}
		return httpUrlBuilder;
	}

	internal static string GetCurrentFriendlyUrl(bool getPhysicalUrlIfNecessary = true)
	{
		string text = null;
		NavigationTerm navigationTerm = TaxonomyNavigationContext.Current.NavigationTerm;
		if (navigationTerm != null)
		{
			try
			{
				text = GetServerRelativeFriendlyUrl(navigationTerm);
			}
			catch (NotSupportedException)
			{
				text = null;
			}
		}
		if (getPhysicalUrlIfNecessary && string.IsNullOrEmpty(text))
		{
			text = CommonUtilities.CurrentUri.PathAndQuery;
		}
		return text;
	}

	internal static void AddFriendlyUrlPageContextInfo(Page currentPage)
	{
		if (TaxonomyNavigationContext.Current != null)
		{
			NavigationTerm navigationTerm = TaxonomyNavigationContext.Current.NavigationTerm;
			if (navigationTerm != null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendLine();
				stringBuilder.AppendLine("var _spFriendlyUrlPageContextInfo = {");
				stringBuilder.Append("termId: '");
				stringBuilder.Append(navigationTerm.Id);
				stringBuilder.AppendLine("',");
				stringBuilder.Append("termSetId: '");
				stringBuilder.Append(navigationTerm.TermSet.Id);
				stringBuilder.AppendLine("',");
				stringBuilder.Append("termStoreId: '");
				stringBuilder.Append(navigationTerm.TermSet.TermStoreId);
				stringBuilder.AppendLine("',");
				stringBuilder.Append("title: '");
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(navigationTerm.Title.Value));
				stringBuilder.AppendLine("'};");
				SPPageContentManager.RegisterStartupScript(currentPage, typeof(SPPageStateControl), "SP.Publishing.FriendlyUrlPageContextInfo", stringBuilder.ToString());
			}
		}
	}

	internal static void AddFriendlyUrlPageStatusScript(Page currentPage)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		SPContext current = SPContext.Current;
		if (current != null && (int)current.FileLevel != 1)
		{
			AuthoringStatesEx authoringStatesEx = ConsoleNode.CurrentStateEx();
			string text = null;
			string text2 = null;
			string s = null;
			if ((authoringStatesEx & AuthoringStatesEx.IsCatalogUrlPageTrue) != 0 || TaxonomyNavigation.DoesTargetUrlHaveMultipleFriendlyUrls(current.ListItem, includeInheritedSettings: true))
			{
				text = "PageStatusNFUrlPageTitle";
				text2 = "PageStatusNFUrlPage";
				s = GetAdminPageUrlForCurrentTerm(SiteAdminPages.EditPageUrls, includeSourceUrls: true, preserveExistingUrls: false).ToString(HttpUrlEncoding.Uri);
			}
			if (text2 != null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				string format = SPHttpUtility.EcmaScriptStringLiteralEncode(Resources.GetString(text2));
				string text3 = ((!string.IsNullOrEmpty(text)) ? SPHttpUtility.EcmaScriptStringLiteralEncode(Resources.GetString(text)) : string.Empty);
				stringBuilder.AppendLine("ExecuteOrDelayUntilScriptLoaded(function(){");
				stringBuilder.Append("var statusId = addStatus(\"" + text3 + "\", \"");
				stringBuilder.AppendFormat(CultureInfo.CurrentUICulture, format, new object[2]
				{
					"<a href='" + HttpUtility.HtmlAttributeEncode(s) + "' style='text-decoration: underline'>",
					"</a>"
				});
				stringBuilder.AppendLine("\", false);");
				stringBuilder.AppendLine("setStatusPriColor(statusId, 'blue');");
				stringBuilder.AppendLine("}, 'sp.ui.pub.ribbon.js');");
				SPPageContentManager.RegisterStartupScript(currentPage, typeof(SPPageStateControl), "FriendlyUrlPageStatus", stringBuilder.ToString());
			}
		}
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	internal static bool ActivateManagedNavigation(SPWeb web)
	{
		ULS.SendTraceTag(2373410u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Activating managed navigation for web {0}", web.ServerRelativeUrl);
		TaxonomySession taxonomySession = TaxonomyNavigation.CreateTaxonomySessionForEdit(web);
		WebNavigationSettings webNavigationSettings = new WebNavigationSettings(web);
		if (web.IsRootWeb)
		{
			bool createdTermSet = false;
			CmsSecurityUtilities.RunWithWebCulture(web, delegate
			{
				string termSetName = Resources.GetString("TaxonomyNavigationDefaultTermSetName");
				createdTermSet = InitializeDefaultNavigationTermSet(webNavigationSettings, web, termSetName, taxonomySession, enableTagging: true);
			});
			if (!createdTermSet)
			{
				ULS.SendTraceTag(2373411u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "Could not create navigation term set for web {0}", web.ServerRelativeUrl);
				return false;
			}
		}
		else
		{
			webNavigationSettings.GlobalNavigation.Source = StandardNavigationSource.InheritFromParentWeb;
			webNavigationSettings.CurrentNavigation.Source = StandardNavigationSource.InheritFromParentWeb;
		}
		webNavigationSettings.AddNewPagesToNavigation = true;
		webNavigationSettings.CreateFriendlyUrlsForNewPages = true;
		try
		{
			webNavigationSettings.Update(taxonomySession);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2373440u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "Error saving WebNavigationSettings: " + ex.Message);
			return false;
		}
		ULS.SendTraceTag(2373441u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Successfully activated managed navigation for web {0}", web.ServerRelativeUrl);
		return true;
	}

	internal static bool InitializeDefaultNavigationTermSet(WebNavigationSettings webNavigationSettings, SPWeb web, string termSetName, TaxonomySession taxonomySession, bool enableTagging)
	{
		ULS.SendTraceTag(1589521u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Creating navigation term set for web at {0}", web.Url);
		TermStore defaultSiteCollectionTermStore = taxonomySession.DefaultSiteCollectionTermStore;
		if (defaultSiteCollectionTermStore == null)
		{
			ULS.SendTraceTag(1589522u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "Default site collection term store not found; Cannot create managed navigation for web '{0}'.", web.Url);
			return false;
		}
		Group siteCollectionGroup = defaultSiteCollectionTermStore.GetSiteCollectionGroup(web.Site);
		TermSet termSet = siteCollectionGroup.CreateSiteCollectionTermSet(termSetName);
		termSet.IsAvailableForTagging = enableTagging;
		NavigationTermSet asResolvedByWeb = NavigationTermSet.GetAsResolvedByWeb(termSet, web, "GlobalNavigationTaxonomyProvider");
		asResolvedByWeb.SetAttachedWeb(new NavigationTermSetAttachedWeb(web));
		asResolvedByWeb.IsNavigationTermSet = true;
		defaultSiteCollectionTermStore.CommitAll();
		ULS.SendTraceTag(1589523u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Created navigation term set '{0}' for web at {1}", asResolvedByWeb.TaxonomyName, web.Url);
		webNavigationSettings.GlobalNavigation.Source = StandardNavigationSource.TaxonomyProvider;
		webNavigationSettings.CurrentNavigation.Source = StandardNavigationSource.TaxonomyProvider;
		webNavigationSettings.GlobalNavigation.TermStoreId = defaultSiteCollectionTermStore.Id;
		webNavigationSettings.GlobalNavigation.TermSetId = termSet.Id;
		webNavigationSettings.CurrentNavigation.TermStoreId = defaultSiteCollectionTermStore.Id;
		webNavigationSettings.CurrentNavigation.TermSetId = termSet.Id;
		return true;
	}
}
