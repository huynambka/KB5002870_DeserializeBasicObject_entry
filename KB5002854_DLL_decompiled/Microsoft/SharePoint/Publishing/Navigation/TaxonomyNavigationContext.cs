using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Taxonomy;

namespace Microsoft.SharePoint.Publishing.Navigation;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class TaxonomyNavigationContext
{
	private const string HttpContextKey = "_TaxonomyNavigationContext";

	private const string UrlKeyTermStoreId = "TermStoreId";

	private const string UrlKeyTermSetId = "TermSetId";

	private const string UrlKeyTermId = "TermId";

	private const string UrlKeySuffix = "UrlSuffix";

	internal static List<string> FriendlyUrlQueryParams = new List<string> { "UrlSuffix", "TermId", "TermSetId", "TermStoreId" };

	private HttpContext ownerHttpContext;

	private NavigationTerm rewrittenNavigationTerm;

	private string[] rewrittenCatalogUrlSegments = new string[0];

	private bool parsedUrl;

	private NavigationTerm navigationTerm;

	private string[] catalogUrlSegmentsValue = new string[0];

	private Term taxonomyTermWithElevation;

	private bool taxonomyTermWithElevationInitialized;

	private TaxonomySession taxonomySession;

	private static int callbackInitialized = 0;

	public static TaxonomyNavigationContext Current
	{
		get
		{
			if (!NavigationHelpers.IsWebApplication)
			{
				return null;
			}
			TaxonomyNavigationContext taxonomyNavigationContext = null;
			HttpContext current = HttpContext.Current;
			if (current != null)
			{
				taxonomyNavigationContext = current.Items["_TaxonomyNavigationContext"] as TaxonomyNavigationContext;
				if (taxonomyNavigationContext == null)
				{
					taxonomyNavigationContext = new TaxonomyNavigationContext(current);
					current.Items["_TaxonomyNavigationContext"] = taxonomyNavigationContext;
				}
			}
			return taxonomyNavigationContext;
		}
	}

	public NavigationTerm NavigationTerm
	{
		get
		{
			ParseUrlIfNeeded();
			return navigationTerm;
		}
	}

	public NavigationTerm FriendlyUrlTerm
	{
		get
		{
			NavigationTerm navigationTerm = NavigationTerm;
			if (navigationTerm == null)
			{
				return null;
			}
			if (navigationTerm.LinkType != NavigationLinkType.FriendlyUrl)
			{
				return null;
			}
			return navigationTerm;
		}
	}

	public IList<string> CatalogUrlSegments
	{
		get
		{
			ParseUrlIfNeeded();
			return new ReadOnlyCollection<string>(catalogUrlSegmentsValue);
		}
	}

	public bool HasFriendlyUrl
	{
		get
		{
			if (FriendlyUrlTerm != null)
			{
				return CatalogUrlSegments.Count == 0;
			}
			return false;
		}
	}

	public bool HasCatalogUrl
	{
		get
		{
			if (FriendlyUrlTerm != null)
			{
				return CatalogUrlSegments.Count > 0;
			}
			return false;
		}
	}

	public bool HasNavigationContext => NavigationTerm != null;

	public NavigationTerm RewrittenNavigationTerm => rewrittenNavigationTerm;

	public IList<string> RewrittenCatalogUrlSegments => new ReadOnlyCollection<string>(rewrittenCatalogUrlSegments);

	public string ResolvedDisplayUrl
	{
		get
		{
			if (!HasNavigationContext)
			{
				return string.Empty;
			}
			string resolvedDisplayUrl = NavigationTerm.GetResolvedDisplayUrl();
			if (HasCatalogUrl)
			{
				return CommonUtilities.ConcatUrls(resolvedDisplayUrl, string.Join("/", CatalogUrlSegments));
			}
			return resolvedDisplayUrl;
		}
	}

	internal Dictionary<Guid, NavigationTermSetPageInfo> NonPublishedPagesPerWeb { get; set; }

	internal HashSet<string> UniquePermissionedUrls { get; set; }

	private TaxonomySession TaxonomySession
	{
		get
		{
			if (taxonomySession == null)
			{
				SPSite val = CommonUtility.TryGetCurrentContextSite();
				if (val != null)
				{
					taxonomySession = new TaxonomySession(val, updateCache: false, includeOfflineTermStores: true);
				}
			}
			return taxonomySession;
		}
	}

	internal static void EnsureCallbackInitialized()
	{
		int num = Interlocked.CompareExchange(ref callbackInitialized, 1, 0);
		if (num != 1)
		{
			ULS.SendTraceTag(2487499u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "TaxonomyNavigationContext: Registering callback for TermProperty web part");
			TermProperty.RegisterContextTermCallback(delegate
			{
				ULS.SendTraceTag(2487500u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "TaxonomyNavigationContext: Performing callback for TermProperty web part");
				return Current?.GetReaderElevatedNavigationTermIfAuthorized();
			});
		}
	}

	public TaxonomyNavigationContext(HttpContext ownerHttpContext)
	{
		this.ownerHttpContext = ownerHttpContext;
	}

	public void SetNavigationTerm(NavigationTerm term, string[] catalogUrlSegments)
	{
		CommonUtilities.ConfirmNotNull(term, "term");
		CommonUtilities.ConfirmNotNull(catalogUrlSegments, "catalogUrlSegments");
		if (navigationTerm != null)
		{
			throw new InvalidOperationException();
		}
		navigationTerm = term;
		catalogUrlSegmentsValue = catalogUrlSegments;
	}

	internal void SetRewrittenNavigationTerm(NavigationTerm term, string[] catalogUrlSegments)
	{
		rewrittenNavigationTerm = term;
		catalogUrlSegmentsValue = catalogUrlSegments;
	}

	internal Term GetReaderElevatedNavigationTermIfAuthorized()
	{
		if (!taxonomyTermWithElevationInitialized)
		{
			NavigationTerm navigationTerm = NavigationTerm;
			if (navigationTerm != null)
			{
				SPWeb web = SPContext.Current.Web;
				if (web != null && TaxonomySession != null)
				{
					taxonomyTermWithElevation = TaxonomyNavigation.GetReaderElevatedNavigationTermIfAuthorized(navigationTerm, TaxonomySession);
					taxonomyTermWithElevationInitialized = true;
				}
			}
		}
		return taxonomyTermWithElevation;
	}

	internal Term GetReaderElevatedNavigationTermIfAuthorized(Guid termStoreId, Guid termSetId, Guid termId)
	{
		if (TaxonomySession == null)
		{
			return null;
		}
		if (SPContext.Current.Web == null)
		{
			return null;
		}
		NavigationTerm navigationTermFromTargetUrlGuids = TaxonomyNavigation.GetNavigationTermFromTargetUrlGuids(SPContext.Current.Web, termStoreId, termSetId, termId, includeInheritedSettings: true, enableExclusions: true);
		if (navigationTermFromTargetUrlGuids == null)
		{
			return null;
		}
		return TaxonomyNavigation.GetReaderElevatedNavigationTermIfAuthorized(navigationTermFromTargetUrlGuids, TaxonomySession);
	}

	private void ParseUrlIfNeeded()
	{
		if (parsedUrl || navigationTerm != null || ownerHttpContext.Request == null)
		{
			return;
		}
		SPContext context = SPContext.GetContext(ownerHttpContext);
		if (context == null)
		{
			return;
		}
		SPWeb web = context.Web;
		if (web == null)
		{
			return;
		}
		parsedUrl = true;
		ULS.SendTraceTag(1388747u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "TaxonomyNavigationContext: Checking for target URL query parameters");
		try
		{
			HttpUrlQueryBuilder queryBuilder = new HttpUrlQueryBuilder(ownerHttpContext.Request.QueryString);
			if (TryParseTargetUrlQuery(queryBuilder, out var termStoreId, out var termSetId, out var termId, out var remainingUrlSegments))
			{
				ULS.SendTraceTag(1388748u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "TaxonomyNavigationContext: Successfully parsed target URL query parameters");
				NavigationTerm navigationTermFromTargetUrlGuids = TaxonomyNavigation.GetNavigationTermFromTargetUrlGuids(web, termStoreId, termSetId, termId, includeInheritedSettings: true, enableExclusions: true);
				if (navigationTermFromTargetUrlGuids == null)
				{
					ULS.SendTraceTag(1388749u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "TaxonomyNavigationContext: Unable to set FriendlyUrlTerm; the GUID was not found");
				}
				else if (navigationTermFromTargetUrlGuids.LinkType != NavigationLinkType.FriendlyUrl)
				{
					ULS.SendTraceTag(2368594u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "TaxonomyNavigationContext: Unable to set FriendlyUrlTerm because the LinkType is {0}", navigationTermFromTargetUrlGuids.LinkType);
				}
				else if (string.IsNullOrEmpty(navigationTermFromTargetUrlGuids.CatalogTargetUrl.Value) && remainingUrlSegments.Length > 0)
				{
					ULS.SendTraceTag(1388750u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "TaxonomyNavigationContext: Unable to set FriendlyUrlTerm because the term is not configured to support CatalogUrlSegments");
				}
				else
				{
					navigationTerm = navigationTermFromTargetUrlGuids;
					catalogUrlSegmentsValue = remainingUrlSegments;
					ULS.SendTraceTag(1388751u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "TaxonomyNavigationContext: Setting NavigationTerm=" + navigationTermFromTargetUrlGuids.Id.ToString());
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1388752u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "TaxonomyNavigationContext: Lookup failed: " + ex.Message);
		}
	}

	internal static HttpUrlQueryBuilder GetTargetUrlQuery(NavigationTerm term, string[] catalogUrlSegments)
	{
		if (term.LinkType != NavigationLinkType.FriendlyUrl)
		{
			throw new InvalidOperationException(Resources.GetString("TaxonomyNavNotTermDrivenNode"));
		}
		HttpUrlQueryBuilder httpUrlQueryBuilder = new HttpUrlQueryBuilder();
		httpUrlQueryBuilder.AddPair("TermStoreId", term.TermSet.TermStoreId.ToString());
		httpUrlQueryBuilder.AddPair("TermSetId", term.TermSet.Id.ToString());
		httpUrlQueryBuilder.AddPair("TermId", term.Id.ToString());
		if (catalogUrlSegments != null && catalogUrlSegments.Length > 0)
		{
			httpUrlQueryBuilder.AddPair("UrlSuffix", string.Join("/", catalogUrlSegments));
		}
		return httpUrlQueryBuilder;
	}

	internal static bool TryParseTargetUrlQuery(HttpUrlQueryBuilder queryBuilder, out Guid termStoreId, out Guid termSetId, out Guid termId, out string[] remainingUrlSegments)
	{
		termStoreId = Guid.Empty;
		termSetId = Guid.Empty;
		termId = Guid.Empty;
		remainingUrlSegments = null;
		string text = queryBuilder["TermStoreId"];
		string text2 = queryBuilder["TermSetId"];
		string text3 = queryBuilder["TermId"];
		if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2) || string.IsNullOrEmpty(text3))
		{
			return false;
		}
		string text4 = queryBuilder["UrlSuffix"];
		if (!Guid.TryParse(text, out termStoreId))
		{
			return false;
		}
		if (!Guid.TryParse(text2, out termSetId))
		{
			return false;
		}
		if (!Guid.TryParse(text3, out termId))
		{
			return false;
		}
		if (string.IsNullOrEmpty(text4))
		{
			remainingUrlSegments = new string[0];
		}
		else
		{
			remainingUrlSegments = text4.Split('/');
		}
		return true;
	}

	internal static void RemoveTargetUrlQueryParameters(HttpUrlQueryBuilder queryBuilder)
	{
		queryBuilder.GetPairAndRemove("TermStoreId");
		queryBuilder.GetPairAndRemove("TermSetId");
		queryBuilder.GetPairAndRemove("TermId");
		queryBuilder.GetPairAndRemove("UrlSuffix");
	}

	internal static bool IsPossiblyATargetUrl(string url)
	{
		if (string.IsNullOrEmpty(url))
		{
			return false;
		}
		return url.IndexOf("TermId", StringComparison.OrdinalIgnoreCase) >= 0;
	}
}
