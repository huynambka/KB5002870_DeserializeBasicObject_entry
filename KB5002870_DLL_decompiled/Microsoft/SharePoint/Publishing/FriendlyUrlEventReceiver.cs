using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing;

internal static class FriendlyUrlEventReceiver
{
	public static void ItemAdded(SPItemEventProperties eventProperties)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(3539592u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "FriendlyUrlEventReceiver.ItemAdded");
		CommonUtilities.ConfirmNotNull(eventProperties, "eventProperties");
		if (eventProperties.BeforeUrl != null || eventProperties.AfterUrl != null)
		{
			return;
		}
		SPListItem item = eventProperties.ListItem;
		if (item == null || (int)item.FileSystemObjectType != 0)
		{
			return;
		}
		if (!item.Url.EndsWith(".aspx", StringComparison.OrdinalIgnoreCase) || !CommonUtilities.GetBooleanValueFromField(item, FieldId.IsFurlPage))
		{
			return;
		}
		string itemUrl = CommonUtilities.GetServerRelativeUrlForListItem(item);
		ProcessNavigationTerms(eventProperties.Web, delegate(TaxonomySession taxonomySession, NavigationTerm navigationTerm, List<NavigationTerm> postProcessTerms)
		{
			if (navigationTerm.LinkType == NavigationLinkType.SimpleLink && string.IsNullOrEmpty(navigationTerm.SimpleLinkUrl) && IsResolvedUrlEqual(navigationTerm.View, navigationTerm.TargetUrl.Value, itemUrl))
			{
				ULS.SendTraceTag(1975942u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "FriendlyUrlEventReceiver.ItemAdded: Converting NavigationTerm '{0}' from SimpleLink to FriendlyUrl", navigationTerm.Title);
				NavigationTerm asEditable = navigationTerm.GetAsEditable(taxonomySession);
				asEditable.LinkType = NavigationLinkType.FriendlyUrl;
				postProcessTerms.Add(navigationTerm);
				return true;
			}
			return false;
		}, delegate(TaxonomySession taxonomySession, IList<NavigationTerm> postProcessTerms)
		{
			if (postProcessTerms.Count > 0)
			{
				return false;
			}
			PublishingPage publishingPage = PublishingPage.TryGetPublishingPage(item);
			if (publishingPage != null)
			{
				PublishingWeb publishingWeb = publishingPage.PublishingWeb;
				string title = item.Title;
				if (FriendlyUrlUtilities.GetPreferredTermSetForWeb(publishingWeb.Web) is NavigationTermSet navigationTermSet)
				{
					NavigationTermSet asEditable = navigationTermSet.GetAsEditable(taxonomySession);
					try
					{
						FriendlyUrlUtilities.CreateTermAndFriendlyUrl(title, asEditable, publishingPage);
					}
					catch (UnauthorizedAccessException)
					{
						ULS.SendTraceTag(1975943u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "FriendlyUrlEventReceiver.ItemAdded: UnauthorizedAccessException when trying to create new term '{0}' in term set '{1}'.", title, asEditable.TaxonomyName);
					}
					return true;
				}
			}
			else
			{
				ULS.SendTraceTag(1975944u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "FriendlyUrlEventReceiver.ItemAdded: Could not get PublishingPage for item '{0}'", itemUrl);
			}
			return false;
		});
	}

	public static void ItemUpdated(SPItemEventProperties eventProperties)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.ConfirmNotNull(eventProperties, "eventProperties");
		if (!(eventProperties.BeforeUrl != eventProperties.AfterUrl))
		{
			return;
		}
		SPListItem listItem = eventProperties.ListItem;
		if (listItem != null && (int)listItem.FileSystemObjectType == 0)
		{
			CommonUtilities.ConfirmNotNull(eventProperties.BeforeUrl, "eventProperties.BeforeUrl");
			CommonUtilities.ConfirmNotNull(eventProperties.AfterUrl, "eventProperties.AfterUrl");
			if (eventProperties.BeforeUrl.EndsWith(".aspx", StringComparison.OrdinalIgnoreCase) && eventProperties.AfterUrl.EndsWith(".aspx", StringComparison.OrdinalIgnoreCase))
			{
				UpdateTargetUrls(eventProperties.Web, eventProperties.BeforeUrl, eventProperties.AfterUrl);
			}
		}
	}

	internal static void UpdateTargetUrls(SPWeb web, string beforeUrl, string afterUrl)
	{
		afterUrl = CommonUtilities.EnsureUrlStartsWithSlash(CommonUtilities.ConcatUrls(web.ServerRelativeUrl, afterUrl));
		beforeUrl = CommonUtilities.EnsureUrlStartsWithSlash(CommonUtilities.ConcatUrls(web.ServerRelativeUrl, beforeUrl));
		ProcessNavigationTerms(web, delegate(TaxonomySession taxonomySession, NavigationTerm navigationTerm, List<NavigationTerm> postProcessTerms)
		{
			string termAfterUrl = null;
			string termAfterUrl2 = null;
			string termAfterUrl3 = null;
			string termAfterUrl4 = null;
			string termAfterUrl5 = null;
			bool afterUrlIfMatch = GetAfterUrlIfMatch(web, beforeUrl, afterUrl, navigationTerm.SimpleLinkUrl, out termAfterUrl);
			afterUrlIfMatch |= !navigationTerm.TargetUrl.UsesDefaultValue && GetAfterUrlIfMatch(web, beforeUrl, afterUrl, navigationTerm.TargetUrl.Value, out termAfterUrl2);
			afterUrlIfMatch |= !navigationTerm.TargetUrlForChildTerms.UsesDefaultValue && GetAfterUrlIfMatch(web, beforeUrl, afterUrl, navigationTerm.TargetUrlForChildTerms.Value, out termAfterUrl3);
			afterUrlIfMatch |= !navigationTerm.CatalogTargetUrl.UsesDefaultValue && GetAfterUrlIfMatch(web, beforeUrl, afterUrl, navigationTerm.CatalogTargetUrl.Value, out termAfterUrl4);
			afterUrlIfMatch |= !navigationTerm.CatalogTargetUrlForChildTerms.UsesDefaultValue && GetAfterUrlIfMatch(web, beforeUrl, afterUrl, navigationTerm.CatalogTargetUrlForChildTerms.Value, out termAfterUrl5);
			if (afterUrlIfMatch)
			{
				ULS.SendTraceTag(1975945u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "FriendlyUrlEventReceiver.ItemUpdated: Updating URLs on NavigationTerm '{0}'", navigationTerm.Title);
				EditableNavigationTerm editableNavigationTerm = (EditableNavigationTerm)navigationTerm.GetAsEditable(taxonomySession);
				NavigationLinkType linkType = editableNavigationTerm.LinkType;
				if (!string.IsNullOrEmpty(termAfterUrl))
				{
					if (editableNavigationTerm.LinkType != NavigationLinkType.SimpleLink)
					{
						editableNavigationTerm.LinkType = NavigationLinkType.SimpleLink;
					}
					editableNavigationTerm.SimpleLinkUrl = termAfterUrl;
				}
				UpdateEditableNavigationTermFriendlyUrl(editableNavigationTerm, editableNavigationTerm.TargetUrl, termAfterUrl2);
				UpdateEditableNavigationTermFriendlyUrl(editableNavigationTerm, editableNavigationTerm.TargetUrlForChildTerms, termAfterUrl3);
				UpdateEditableNavigationTermFriendlyUrl(editableNavigationTerm, editableNavigationTerm.CatalogTargetUrl, termAfterUrl4);
				UpdateEditableNavigationTermFriendlyUrl(editableNavigationTerm, editableNavigationTerm.CatalogTargetUrlForChildTerms, termAfterUrl5);
				if (editableNavigationTerm.LinkType != linkType)
				{
					editableNavigationTerm.LinkType = linkType;
				}
			}
			return afterUrlIfMatch;
		}, null);
	}

	private static bool GetAfterUrlIfMatch(SPWeb web, string pageBeforeUrl, string pageAfterUrl, string termBeforeUrl, out string termAfterUrl)
	{
		termAfterUrl = null;
		if (!string.IsNullOrEmpty(termBeforeUrl))
		{
			if (!HttpUrlBuilder.TryCreate(termBeforeUrl, out var builder))
			{
				return false;
			}
			HttpUrlRelativity relativity = builder.Relativity;
			builder.RemoveExtraSlashes();
			if (builder.TryChangeRelativityTo(HttpUrlRelativity.ServerRelative, web) && string.Compare(builder.ToString(), pageBeforeUrl, StringComparison.OrdinalIgnoreCase) == 0)
			{
				if (!HttpUrlBuilder.TryCreate(pageAfterUrl, out var builder2))
				{
					return false;
				}
				if (!builder2.TryChangeRelativityTo(relativity, web))
				{
					if (relativity == HttpUrlRelativity.ServerRelative)
					{
						return false;
					}
					if (!builder2.TryChangeRelativityTo(HttpUrlRelativity.ServerRelative, web))
					{
						return false;
					}
				}
				termAfterUrl = builder2.ToString();
				return true;
			}
		}
		return false;
	}

	private static void UpdateEditableNavigationTermFriendlyUrl(EditableNavigationTerm editableNavigationTerm, CustomizableString urlObject, string newUrl)
	{
		if (!string.IsNullOrEmpty(newUrl))
		{
			if (editableNavigationTerm.LinkType != NavigationLinkType.FriendlyUrl)
			{
				editableNavigationTerm.LinkType = NavigationLinkType.FriendlyUrl;
			}
			urlObject.Value = newUrl;
		}
	}

	public static void ItemDeleted(SPItemEventProperties eventProperties)
	{
		ULS.SendTraceTag(3539593u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "FriendlyUrlEventReceiver.ItemDeleted");
		CommonUtilities.ConfirmNotNull(eventProperties, "eventProperties");
		if (string.IsNullOrWhiteSpace(eventProperties.BeforeUrl))
		{
			return;
		}
		if (!eventProperties.BeforeUrl.EndsWith(".aspx", StringComparison.OrdinalIgnoreCase))
		{
			return;
		}
		string beforeUrl = CommonUtilities.EnsureUrlStartsWithSlash(CommonUtilities.ConcatUrls(eventProperties.RelativeWebUrl, eventProperties.BeforeUrl));
		ProcessNavigationTerms(eventProperties.Web, delegate(TaxonomySession taxonomySession, NavigationTerm navigationTerm, List<NavigationTerm> postProcessTerms)
		{
			bool result = false;
			if (navigationTerm.LinkType == NavigationLinkType.FriendlyUrl && IsResolvedUrlEqual(navigationTerm.View, navigationTerm.TargetUrl.Value, beforeUrl))
			{
				postProcessTerms.Add(navigationTerm);
				result = true;
			}
			if (!navigationTerm.TargetUrlForChildTerms.UsesDefaultValue && IsResolvedUrlEqual(navigationTerm.View, navigationTerm.TargetUrlForChildTerms.Value, beforeUrl))
			{
				NavigationTerm asEditable = navigationTerm.GetAsEditable(taxonomySession);
				asEditable.TargetUrlForChildTerms.UsesDefaultValue = true;
				result = true;
			}
			return result;
		}, delegate(TaxonomySession taxonomySession, IList<NavigationTerm> postProcessTerms)
		{
			if (postProcessTerms.Count == 0)
			{
				return false;
			}
			if (postProcessTerms.Count == 1)
			{
				NavigationTerm navigationTerm = postProcessTerms[0];
				EditableNavigationTerm navigationTerm2 = navigationTerm.GetAsEditable(taxonomySession) as EditableNavigationTerm;
				FriendlyUrlUtilities.DeleteFriendlyUrlTerm(navigationTerm2);
			}
			else
			{
				foreach (NavigationTerm postProcessTerm in postProcessTerms)
				{
					NavigationTerm asEditable = postProcessTerm.GetAsEditable(taxonomySession);
					asEditable.LinkType = NavigationLinkType.SimpleLink;
					asEditable.SimpleLinkUrl = string.Empty;
				}
			}
			return true;
		});
	}

	private static void ProcessNavigationTerms(SPWeb web, Func<TaxonomySession, NavigationTerm, List<NavigationTerm>, bool> actionDelegate, Func<TaxonomySession, IList<NavigationTerm>, bool> postActionDelegate)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("FriendlyUrlEventReceiver.ProcessNavigationTerms", 500u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			ICacheManager manager = CacheManagerFactory.GetManager(web.Site, useContextSite: false, allowContextSiteOptimization: false);
			if (manager == null)
			{
				ULS.SendTraceTag(1975948u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "FriendlyUrlEventReceiver.ProcessNavigationTerms: Could not get ICacheManager for SPSite {0}", web.Url);
				return;
			}
			ICachedArea cachedArea = manager.ObjectFactory.CreateWebFromUrl(web.ServerRelativeUrl);
			if (cachedArea == null)
			{
				ULS.SendTraceTag(1975949u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "FriendlyUrlEventReceiver.ProcessNavigationTerms: Could not get ICachedArea for web '{0}'", web.ServerRelativeUrl);
				return;
			}
			CachedAreaLookupBase cachedAreaLookup = new CachedAreaLookupBase(web.Site, cachedArea);
			List<NavigationTerm> list = TaxonomyNavigation.EnumerateNavigationTermsForWeb(cachedAreaLookup, includeInheritedSettings: true, enableExclusions: false).ToList();
			if (list.Count <= 0)
			{
				return;
			}
			TaxonomySession taxonomySession = TaxonomyNavigation.CreateTaxonomySessionForEdit(web);
			HashSet<Guid> hashSet = new HashSet<Guid>();
			HashSet<Tuple<Guid, Guid>> hashSet2 = new HashSet<Tuple<Guid, Guid>>();
			bool flag = false;
			using (TaxonomyNavigation.BeginElevationIfAuthorized(taxonomySession))
			{
				List<NavigationTerm> list2 = new List<NavigationTerm>();
				if (actionDelegate != null)
				{
					foreach (NavigationTerm item2 in list)
					{
						if (actionDelegate(taxonomySession, item2, list2))
						{
							Guid termStoreId = item2.TermSet.TermStoreId;
							if (!hashSet.Contains(termStoreId))
							{
								hashSet.Add(termStoreId);
							}
							Tuple<Guid, Guid> item = new Tuple<Guid, Guid>(termStoreId, item2.TermSet.Id);
							if (!hashSet2.Contains(item))
							{
								hashSet2.Add(item);
							}
							flag = true;
						}
					}
				}
				if (postActionDelegate != null)
				{
					flag = postActionDelegate(taxonomySession, list2) || flag;
				}
			}
			if (!flag)
			{
				return;
			}
			foreach (Guid item3 in hashSet)
			{
				TermStore termStore = taxonomySession.TermStores[item3];
				termStore.CommitAll();
			}
			foreach (Tuple<Guid, Guid> item4 in hashSet2)
			{
				TaxonomyNavigation.FlushTermSetFromCacheWithoutSecurityCheck(web.Site, item4.Item1, item4.Item2);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static bool IsResolvedUrlEqual(NavigationTermSetView view, string unresolvedUrl, string compareUrl)
	{
		HttpUrlBuilder resolvedUrl = view.GetResolvedUrl(unresolvedUrl, null, null);
		if (resolvedUrl != null && resolvedUrl.Relativity == HttpUrlRelativity.ServerRelative)
		{
			return string.Compare(resolvedUrl.ToString(), compareUrl, StringComparison.OrdinalIgnoreCase) == 0;
		}
		return false;
	}
}
