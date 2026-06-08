using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Navigation;

[ClientCallableType(ServerTypeId = "097234E9-47DA-431F-BD12-173C296B187B", FactoryType = typeof(PublishingClientObjectFactory), ObjectIdentityPropertyName = "CanonicalId", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class NavigationTermSetView : FreezableObject
{
	[Flags]
	private enum FlagsForCsomId : byte
	{
		ExcludeDeprecatedTerms = 1,
		ExcludeTermsByPermissions = 2,
		ExcludeTermsByProvider = 4
	}

	private const string cachedHttpContextIdPrefix = "HttpContextNavigationTermSetView|";

	private Guid webId;

	private string serverRelativeSiteUrl;

	private string serverRelativeWebUrl;

	private string webTitle;

	private string siteMapProviderName;

	private bool excludeDeprecatedTerms;

	private bool excludeTermsByProvider;

	private bool excludeTermsByPermissions;

	private static NavigationTermSetView empty = null;

	private string cachedCsomId;

	private string cachedHttpContextId;

	internal HttpContextTermSet contextTermSet;

	private static Regex parseCsomIdRegex = new Regex("\r\n^   ((?:[^|`]|`.)*) \\|  \r\n    ((?:[^|`]|`.)*) \\|  \r\n    ((?:[^|`]|`.)*) \\|  \r\n    (.)\r\n$", RegexOptions.Compiled | RegexOptions.IgnorePatternWhitespace);

	private static Regex csomPackableStringRegex = new Regex("^`[0-9]", RegexOptions.Compiled);

	private static List<string> csomPackableStrings = new string[4] { "GlobalNavigationSwitchableProvider", "GlobalNavigationTaxonomyProvider", "CurrentNavigationSwitchableProvider", "CurrentNavigationTaxonomyProvider" }.ToList();

	private static Regex pageUrlRegex = new Regex("^(/[^?]*\\.aspx)(?:\\?|$)", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	internal static NavigationTermSetView Empty
	{
		get
		{
			if (empty == null)
			{
				empty = new NavigationTermSetView();
				empty.Freeze();
			}
			return empty;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public Guid WebId => webId;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string ServerRelativeWebUrl => serverRelativeWebUrl;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string ServerRelativeSiteUrl => serverRelativeSiteUrl;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string WebTitle => webTitle;

	[ClientCallableProperty(ReturnThisObjectIdentity = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string SiteMapProviderName
	{
		get
		{
			return siteMapProviderName;
		}
		set
		{
			CommonUtilities.ConfirmNotNull(value, "siteMapProviderName");
			RequireNotFrozen();
			siteMapProviderName = value;
			UpdateAfterChange();
		}
	}

	[ClientCallableProperty(ReturnThisObjectIdentity = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public bool ExcludeDeprecatedTerms
	{
		get
		{
			return excludeDeprecatedTerms;
		}
		set
		{
			RequireNotFrozen();
			excludeDeprecatedTerms = value;
			UpdateAfterChange();
		}
	}

	[ClientCallableProperty(ReturnThisObjectIdentity = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public bool ExcludeTermsByPermissions
	{
		get
		{
			return excludeTermsByPermissions;
		}
		set
		{
			RequireNotFrozen();
			excludeTermsByPermissions = value;
			UpdateAfterChange();
		}
	}

	[ClientCallableProperty(ReturnThisObjectIdentity = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public bool ExcludeTermsByProvider
	{
		get
		{
			return excludeTermsByProvider;
		}
		set
		{
			RequireNotFrozen();
			excludeTermsByProvider = value;
			UpdateAfterChange();
		}
	}

	internal string CanonicalId => PublishingClientObjectFactory.GetCanonicalId(this);

	internal NavigationTermSetView()
	{
		webId = Guid.Empty;
		serverRelativeSiteUrl = string.Empty;
		serverRelativeWebUrl = string.Empty;
		webTitle = string.Empty;
		siteMapProviderName = string.Empty;
		excludeDeprecatedTerms = false;
		excludeTermsByPermissions = false;
		excludeTermsByProvider = false;
		contextTermSet = null;
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public NavigationTermSetView(SPWeb web, string siteMapProviderName)
		: this()
	{
		CommonUtilities.ConfirmNotNull(siteMapProviderName, "siteMapProviderName");
		webId = web.ID;
		serverRelativeSiteUrl = web.Site.ServerRelativeUrl;
		serverRelativeWebUrl = web.ServerRelativeUrl;
		webTitle = web.Title;
		this.siteMapProviderName = siteMapProviderName;
	}

	internal NavigationTermSetView(ICachedArea cachedArea, string siteMapProviderName)
		: this()
	{
		CommonUtilities.ConfirmNotNull(siteMapProviderName, "siteMapProviderName");
		webId = cachedArea.WebId;
		string serverRelativeUrl = cachedArea.ObjectFactory.SuperReaderSite.ServerRelativeUrl;
		if (!cachedArea.Url.StartsWith(serverRelativeUrl, StringComparison.OrdinalIgnoreCase))
		{
			throw new InvalidOperationException(Resources.GetString("GeneralInvalidObjectState"));
		}
		serverRelativeSiteUrl = cachedArea.Url.Substring(0, serverRelativeUrl.Length);
		serverRelativeWebUrl = cachedArea.Url;
		webTitle = cachedArea.Title;
		this.siteMapProviderName = siteMapProviderName;
	}

	private NavigationTermSetView(NavigationTermSetView source)
	{
		webId = source.webId;
		serverRelativeSiteUrl = source.serverRelativeSiteUrl;
		serverRelativeWebUrl = source.serverRelativeWebUrl;
		webTitle = source.webTitle;
		siteMapProviderName = source.siteMapProviderName;
		excludeDeprecatedTerms = source.excludeDeprecatedTerms;
		excludeTermsByProvider = source.excludeTermsByProvider;
		excludeTermsByPermissions = source.excludeTermsByPermissions;
		contextTermSet = null;
	}

	[ClientCallableMethod(Name = "CreateEmptyInstance", ReturnObjectIdentity = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	internal static NavigationTermSetView CreateEmptyInstanceCsom()
	{
		return new NavigationTermSetView();
	}

	private static string EncodePipes(string value)
	{
		if (value == null)
		{
			return "`0";
		}
		int num = csomPackableStrings.IndexOf(value);
		if (num >= 0)
		{
			return "`" + num.ToString(CultureInfo.InvariantCulture);
		}
		return value.Replace("`", "``").Replace("|", "`|");
	}

	private static string DecodePipes(string value)
	{
		if (value == "`0|")
		{
			return null;
		}
		if (csomPackableStringRegex.IsMatch(value))
		{
			int index = int.Parse(value.Substring(1), CultureInfo.InvariantCulture);
			return csomPackableStrings[index];
		}
		return value.Replace("`|", "|").Replace("``", "`");
	}

	internal string SerializeToCsomId()
	{
		if (cachedCsomId == null)
		{
			StringBuilder stringBuilder = new StringBuilder(256);
			stringBuilder.Append(EncodePipes(ServerRelativeSiteUrl));
			stringBuilder.Append('|');
			if (!serverRelativeWebUrl.StartsWith(serverRelativeSiteUrl, StringComparison.Ordinal))
			{
				throw new InvalidOperationException(Resources.GetString("GeneralInvalidObjectState"));
			}
			string value = serverRelativeWebUrl.Substring(serverRelativeSiteUrl.Length);
			stringBuilder.Append(EncodePipes(value));
			stringBuilder.Append('|');
			stringBuilder.Append(EncodePipes(SiteMapProviderName));
			stringBuilder.Append('|');
			FlagsForCsomId flagsForCsomId = (FlagsForCsomId)0;
			if (ExcludeDeprecatedTerms)
			{
				flagsForCsomId = (FlagsForCsomId)checked((byte)unchecked((int)(flagsForCsomId | FlagsForCsomId.ExcludeDeprecatedTerms)));
			}
			if (ExcludeTermsByPermissions)
			{
				flagsForCsomId = (FlagsForCsomId)checked((byte)unchecked((int)(flagsForCsomId | FlagsForCsomId.ExcludeTermsByPermissions)));
			}
			if (ExcludeTermsByProvider)
			{
				flagsForCsomId = (FlagsForCsomId)checked((byte)unchecked((int)(flagsForCsomId | FlagsForCsomId.ExcludeTermsByProvider)));
			}
			int num = (int)flagsForCsomId;
			stringBuilder.Append(num.ToString(CultureInfo.InvariantCulture));
			cachedCsomId = stringBuilder.ToString();
		}
		return cachedCsomId;
	}

	internal string GetCachedHttpContextId()
	{
		if (cachedHttpContextId == null)
		{
			StringBuilder stringBuilder = new StringBuilder(256);
			stringBuilder.Append("HttpContextNavigationTermSetView|");
			stringBuilder.Append('|');
			if (!serverRelativeWebUrl.StartsWith(serverRelativeSiteUrl, StringComparison.OrdinalIgnoreCase))
			{
				throw new InvalidOperationException(Resources.GetString("GeneralInvalidObjectState"));
			}
			stringBuilder.Append(EncodePipes(serverRelativeWebUrl));
			stringBuilder.Append('|');
			SPWeb contextWebForSecurityCheck = GetContextWebForSecurityCheck();
			if (contextWebForSecurityCheck != null && contextWebForSecurityCheck.CurrentUser != null && ((SPPrincipal)contextWebForSecurityCheck.CurrentUser).LoginName != null)
			{
				stringBuilder.Append(((SPPrincipal)contextWebForSecurityCheck.CurrentUser).LoginName);
			}
			cachedHttpContextId = stringBuilder.ToString();
		}
		return cachedHttpContextId;
	}

	internal static NavigationTermSetView DeserializeFromCsomId(string input)
	{
		Match match = parseCsomIdRegex.Match(input);
		if (!match.Success)
		{
			throw new InvalidOperationException(Resources.GetString("TaxonomyBadSyntaxForViewCsomId"));
		}
		string text = DecodePipes(match.Groups[1].Value);
		string text2 = DecodePipes(match.Groups[2].Value);
		string text3 = text + text2;
		if (SPContext.Current == null || SPContext.Current.Site == null)
		{
			throw new InvalidOperationException(Resources.GetString("GeneralNullSPContextCurrentSite"));
		}
		string text4 = DecodePipes(match.Groups[3].Value);
		string value = match.Groups[4].Value;
		FlagsForCsomId flagsForCsomId = (FlagsForCsomId)checked((byte)int.Parse(value, CultureInfo.InvariantCulture));
		NavigationTermSetView navigationTermSetView;
		if (!string.IsNullOrEmpty(text3))
		{
			SPWeb val = SPContext.Current.Site.OpenWeb(text3);
			try
			{
				navigationTermSetView = new NavigationTermSetView(val, text4);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		else
		{
			navigationTermSetView = new NavigationTermSetView();
			navigationTermSetView.siteMapProviderName = text4;
		}
		checked
		{
			navigationTermSetView.ExcludeDeprecatedTerms = (byte)unchecked((int)(flagsForCsomId & FlagsForCsomId.ExcludeDeprecatedTerms)) != 0;
			navigationTermSetView.ExcludeTermsByPermissions = (byte)unchecked((int)(flagsForCsomId & FlagsForCsomId.ExcludeTermsByPermissions)) != 0;
			navigationTermSetView.ExcludeTermsByProvider = (byte)unchecked((int)(flagsForCsomId & FlagsForCsomId.ExcludeTermsByProvider)) != 0;
			return navigationTermSetView;
		}
	}

	internal NavigationTermSetView GetAsFrozen()
	{
		if (base.IsFrozen)
		{
			return this;
		}
		NavigationTermSetView navigationTermSetView = new NavigationTermSetView(this);
		navigationTermSetView.Freeze();
		return navigationTermSetView;
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public NavigationTermSetView GetCopy()
	{
		return new NavigationTermSetView(this);
	}

	private void UpdateAfterChange()
	{
		cachedCsomId = null;
		cachedHttpContextId = null;
	}

	internal void DisableAllExclusions()
	{
		ExcludeDeprecatedTerms = false;
		ExcludeTermsByPermissions = false;
		ExcludeTermsByProvider = false;
	}

	internal void SetAllExclusions(bool enabled)
	{
		ExcludeDeprecatedTerms = enabled;
		ExcludeTermsByPermissions = enabled;
		ExcludeTermsByProvider = enabled;
	}

	internal bool HasAnyExclusions()
	{
		if (!ExcludeDeprecatedTerms && !ExcludeTermsByPermissions)
		{
			return ExcludeTermsByProvider;
		}
		return true;
	}

	internal ReadOnlyCollection<NavigationTerm> GetTrimmedChildTerms(CachedNavigationTermData[] termDatas)
	{
		List<NavigationTerm> list = new List<NavigationTerm>(termDatas.Length);
		foreach (CachedNavigationTermData sharedTerm in termDatas)
		{
			NavigationTerm asResolvedByView = NavigationTerm.GetAsResolvedByView(sharedTerm, this);
			if (IsVisibleInView(asResolvedByView))
			{
				list.Add(asResolvedByView);
			}
		}
		return new ReadOnlyCollection<NavigationTerm>(list);
	}

	internal bool HasTrimmedChildTerms(CachedNavigationTermData[] termDatas)
	{
		foreach (CachedNavigationTermData sharedTerm in termDatas)
		{
			NavigationTerm asResolvedByView = NavigationTerm.GetAsResolvedByView(sharedTerm, this);
			if (IsVisibleInView(asResolvedByView))
			{
				return true;
			}
		}
		return false;
	}

	internal NavigationTerm GetNearestTermVisibleInView(NavigationTerm term)
	{
		for (NavigationTerm navigationTerm = term; navigationTerm != null; navigationTerm = navigationTerm.Parent)
		{
			if (IsVisibleInView(navigationTerm))
			{
				return navigationTerm.GetWithNewView(this);
			}
		}
		return null;
	}

	internal bool IsVisibleInView(NavigationTerm term)
	{
		if (!HasAnyExclusions())
		{
			return true;
		}
		if (term.Parent != null && !IsVisibleInView(term.Parent))
		{
			return false;
		}
		if (ExcludeDeprecatedTerms && term.IsDeprecated)
		{
			return false;
		}
		if (ExcludeTermsByProvider && !string.IsNullOrEmpty(siteMapProviderName))
		{
			IList<string> excludedProviders = term.ExcludedProviders;
			if (excludedProviders.Count > 0 && excludedProviders.Contains(siteMapProviderName, NavigationHelpers.SiteMapProviderNameComparer))
			{
				return false;
			}
		}
		if (ExcludeTermsByPermissions)
		{
			bool? visibleToUser = null;
			HttpContextTerm httpContextTerm = null;
			if (contextTermSet != null && term is CachedNavigationTerm term2)
			{
				httpContextTerm = contextTermSet.GetContextTerm(term2);
				visibleToUser = httpContextTerm.visibleToUser;
			}
			if (!visibleToUser.HasValue)
			{
				try
				{
					visibleToUser = DoesUserHaveRightsToViewTargetPage(term);
				}
				catch (Exception ex)
				{
					visibleToUser = false;
					ULS.SendTraceTag(1865757u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Monitorable, "NavigationTermSetView: Security trimming failed for TermId={0}: {1}", term.Id.ToString(), ex.Message);
				}
				if (httpContextTerm != null)
				{
					httpContextTerm.visibleToUser = visibleToUser;
				}
			}
			if (!visibleToUser.Value)
			{
				return false;
			}
		}
		return true;
	}

	internal static SPWeb GetContextWebForSecurityCheck()
	{
		SPWeb val = null;
		val = CacheManagerUtils.PrivateContextSite.GetPrivateContextWeb();
		if (val == null)
		{
			val = CommonUtility.TryGetCurrentContextWeb();
		}
		return val;
	}

	private bool DoesUserHaveRightsToViewTargetPage(NavigationTerm term)
	{
		if (!NavigationHelpers.IsWebApplication)
		{
			return true;
		}
		if (term.LoadError != null)
		{
			SPWeb contextWebForSecurityCheck = GetContextWebForSecurityCheck();
			if (contextWebForSecurityCheck == null)
			{
				return false;
			}
			return TaxonomyNavigation.DoesUserHaveNavigationAuthorPermissions(term.TermSet, contextWebForSecurityCheck);
		}
		if (term.LinkType != NavigationLinkType.FriendlyUrl)
		{
			return true;
		}
		string serverRelativePageUrl = GetServerRelativePageUrl(term);
		bool flag = contextTermSet != null && term is CachedNavigationTerm && serverRelativePageUrl != null;
		if (flag)
		{
			bool? flag2 = contextTermSet.DoesUserHaveRights(serverRelativePageUrl, null);
			if (flag2.HasValue)
			{
				return flag2.Value;
			}
		}
		SPSite val = null;
		SPWeb contextWebForSecurityCheck2 = GetContextWebForSecurityCheck();
		if (contextWebForSecurityCheck2 != null)
		{
			val = contextWebForSecurityCheck2.Site;
		}
		if (val == null || contextWebForSecurityCheck2 == null)
		{
			ULS.SendTraceTag(2424921u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "NavigationTermSetView.DoesUserHaveRightsToViewTargetPage(): Trimming term because there is no context web: {0}", term);
			return false;
		}
		if (serverRelativePageUrl == null)
		{
			return TaxonomyNavigation.DoesUserHaveNavigationAuthorPermissions(term.TermSet, contextWebForSecurityCheck2);
		}
		if (flag)
		{
			bool? flag3 = contextTermSet.DoesUserHaveRights(serverRelativePageUrl, contextWebForSecurityCheck2);
			if (flag3.HasValue)
			{
				return flag3.Value;
			}
		}
		bool flag4 = DoesUserHaveRightsToViewTargetPageCore(serverRelativePageUrl, term, val, contextWebForSecurityCheck2);
		if (!flag4)
		{
			ULS.SendTraceTag(7484573u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "NavigationTermSetView: Managed navigation node security trimmed");
		}
		if (flag)
		{
			contextTermSet.UserHasRightsByPageUrl[serverRelativePageUrl] = flag4;
		}
		return flag4;
	}

	private bool CanSkipSecurityTrimming(string pageUrl, SPWeb web, ICacheManager cacheManager)
	{
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.ManagedNavigationSecurityTrimming))
		{
			try
			{
				if (EnsurePagesInfo(web, cacheManager))
				{
					NavigationTermSetPageInfo navigationTermSetPageInfo = null;
					foreach (NavigationTermSetPageInfo value in TaxonomyNavigationContext.Current.NonPublishedPagesPerWeb.Values)
					{
						if (pageUrl.StartsWith(value.PagesLibraryUrl, StringComparison.OrdinalIgnoreCase))
						{
							navigationTermSetPageInfo = value;
							break;
						}
					}
					if (navigationTermSetPageInfo == null)
					{
						if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.ManagedNavigationSubwebSecurityTrimming))
						{
							return false;
						}
						if (!AreUrlPermissionsEquivalent(pageUrl, web.ServerRelativeUrl, TaxonomyNavigationContext.Current.UniquePermissionedUrls))
						{
							return false;
						}
						navigationTermSetPageInfo = EnsurePagesInfo(pageUrl, cacheManager);
					}
					return CanSkipSecurityTrimming(pageUrl, navigationTermSetPageInfo);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(8208583u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Exception occured while checking to see if security trimming can be skipped: {0}", ex);
			}
		}
		return false;
	}

	private static bool CanSkipSecurityTrimming(string pageUrl, NavigationTermSetPageInfo pagesLibraryInfo)
	{
		if (pagesLibraryInfo.IsPagesLibraryExists && pagesLibraryInfo.IsPagesLibraryPermissionsSameAsWeb)
		{
			if (!pagesLibraryInfo.IsUrlANonPublishedPage(pageUrl))
			{
				ULS.SendTraceTag(7672994u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "NavigationTermSetView: Security trimming being skipped");
				return true;
			}
			ULS.SendTraceTag(7672995u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "NavigationTermSetView: Cannot skip security trimming as page is in unpublished state.  Page: {0}", pageUrl);
		}
		else
		{
			ULS.SendTraceTag(7673024u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "NavigationTermSetView: Cannot skip security trimming as page is not in pages library or has custom permissions.  PagesLibrary: {0} Page: {1}", pagesLibraryInfo.PagesLibraryUrl, pageUrl);
		}
		return false;
	}

	private static SPList GetPagesLibrary(SPWeb web)
	{
		return PublishingWeb.GetPublishingWeb(web)?.PagesList;
	}

	private static NavigationTermSetPageInfo PopulateNonPublishedPages(SPWeb web)
	{
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Expected O, but got Unknown
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected O, but got Unknown
		if (TaxonomyNavigationContext.Current.NonPublishedPagesPerWeb.ContainsKey(web.ID))
		{
			return TaxonomyNavigationContext.Current.NonPublishedPagesPerWeb[web.ID];
		}
		SPList pagesLibrary = GetPagesLibrary(web);
		NavigationTermSetPageInfo pageInfo;
		if (pagesLibrary != null)
		{
			pageInfo = new NavigationTermSetPageInfo(pagesLibrary.RootFolder.ServerRelativeUrl);
			pageInfo.IsPagesLibraryExists = true;
			if (AreUrlPermissionsEquivalent(pagesLibrary.RootFolder.ServerRelativeUrl, web.ServerRelativeUrl, TaxonomyNavigationContext.Current.UniquePermissionedUrls))
			{
				pageInfo.IsPagesLibraryPermissionsSameAsWeb = true;
				SPMonitoredScope val = new SPMonitoredScope("NavigationTermSetView non published pages data population", 50u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
				try
				{
					ContentIterator contentIterator = new ContentIterator();
					SPQuery val2 = new SPQuery();
					val2.Query = "<Where><Lt><FieldRef Name=\"_UIVersionString\" /><Value Type=\"Text\">1</Value></Lt></Where>" + ContentIterator.ItemEnumerationOrderByID;
					val2.ViewFields = "<FieldRef Name='_UIVersionString' />";
					contentIterator.ProcessListItems(pagesLibrary, val2, delegate(SPListItem item)
					{
						pageInfo.AddNonPublishedPage(string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2] { web.ServerRelativeUrl, item.Url }));
					}, delegate(SPListItem item, Exception err)
					{
						ULS.SendTraceTag(7635347u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "NavigationTermSetView: Getting non published pages failed: {0}", err);
						return false;
					});
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			else
			{
				ULS.SendTraceTag(7914396u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "NavigationTermSetView: Pages library has different permissions than web.");
				pageInfo.IsPagesLibraryPermissionsSameAsWeb = false;
			}
		}
		else
		{
			ULS.SendTraceTag(7673026u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "NavigationTermSetView: Pages info empty.");
			pageInfo = new NavigationTermSetPageInfo(string.Empty);
		}
		TaxonomyNavigationContext.Current.NonPublishedPagesPerWeb[web.ID] = pageInfo;
		return pageInfo;
	}

	private static NavigationTermSetPageInfo EnsurePagesInfo(string pageUrl, ICacheManager cacheManager)
	{
		SPSite superUserSite = cacheManager.ObjectFactory.SuperUserSite;
		SPWeb val = superUserSite.OpenWeb(pageUrl, false);
		try
		{
			return PopulateNonPublishedPages(val);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private bool EnsurePagesInfo(SPWeb web, ICacheManager cacheManager)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected O, but got Unknown
		if (TaxonomyNavigationContext.Current == null)
		{
			ULS.SendTraceTag(7673025u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "NavigationTermSetView: EnsurePagesInfo failed as TaxonomyNavigationContext.Current is null");
			return false;
		}
		TaxonomyNavigationContext current = TaxonomyNavigationContext.Current;
		bool flag = false;
		bool flag2 = false;
		if (current.NonPublishedPagesPerWeb == null)
		{
			current.NonPublishedPagesPerWeb = new Dictionary<Guid, NavigationTermSetPageInfo>();
		}
		if (!current.NonPublishedPagesPerWeb.ContainsKey(web.ID))
		{
			flag = true;
		}
		if (current.UniquePermissionedUrls == null)
		{
			flag2 = true;
		}
		if (flag || flag2)
		{
			SPSite superUserSite = cacheManager.ObjectFactory.SuperUserSite;
			if (flag2)
			{
				SPMonitoredScope val = new SPMonitoredScope("NavigationTermSetView unique permissions data population", 50u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
				try
				{
					Collection<SPWebListInfo> collection = (SPKillSwitch.IsActivated(new Guid("54B8476D-C589-49D8-96C4-81551264A479"), "12/10/2015", "SecurityTrimmingIgnoreUnrelatedListsWithBrokenPermissions") ? superUserSite.RootWeb.GetWebsAndListsWithUniquePermissions() : superUserSite.RootWeb.GetWebsAndListsWithUniquePermissions(true));
					HashSet<string> hashSet = new HashSet<string>();
					foreach (SPWebListInfo item in collection)
					{
						hashSet.Add(item.Url);
					}
					current.UniquePermissionedUrls = hashSet;
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			if (flag)
			{
				SPWeb val2 = superUserSite.OpenWeb(web.ID);
				try
				{
					PopulateNonPublishedPages(val2);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
		}
		return true;
	}

	private static bool AreUrlPermissionsEquivalent(string url1, string url2, HashSet<string> uniquePermissionedUrls)
	{
		string url3 = url1.TrimStart('/');
		string url4 = url2.TrimStart('/');
		string text = string.Empty;
		string text2 = string.Empty;
		foreach (string uniquePermissionedUrl in uniquePermissionedUrls)
		{
			if (IsUrlInPermissionScope(url3, uniquePermissionedUrl) && uniquePermissionedUrl.Length > text.Length)
			{
				text = uniquePermissionedUrl;
			}
			if (IsUrlInPermissionScope(url4, uniquePermissionedUrl) && uniquePermissionedUrl.Length > text2.Length)
			{
				text2 = uniquePermissionedUrl;
			}
		}
		bool flag = text2.Equals(text, StringComparison.OrdinalIgnoreCase);
		if (!flag)
		{
			ULS.SendTraceTag(7673027u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "NavigationTermSetView: Urls are different: {0} {1}", text, text2);
		}
		return flag;
	}

	private static bool IsUrlInPermissionScope(string url, string permissionScope)
	{
		bool result = false;
		if (url.StartsWith(permissionScope, StringComparison.OrdinalIgnoreCase))
		{
			if (!SPKillSwitch.IsActivated(new Guid("B3FB4C6C-421C-4BF0-9310-3C2F686B0659"), "12/10/2015", "Permission Scopes get matched for subwebs start with the full url of another subweb"))
			{
				if (url.Length == permissionScope.Length || url[permissionScope.Length] == '/')
				{
					result = true;
				}
			}
			else
			{
				result = true;
			}
		}
		return result;
	}

	private bool DoesUserHaveRightsToViewTargetPageCore(string pageUrl, NavigationTerm term, SPSite currentSite, SPWeb currentWeb)
	{
		if (!SPKillSwitch.IsActivated(new Guid("92B63E88-F661-4C6E-88A1-3E0F5E6A31F6"), "12/10/2015", "SecurityTrimmingDisabledFlagObeyed"))
		{
			SiteNavigationSettings siteNavigationSettings = SiteNavigationSettings.GetSiteNavigationSettings(currentSite);
			if (!siteNavigationSettings.SecurityTrimmingEnabled)
			{
				return true;
			}
		}
		ICacheManager manager = CacheManagerFactory.GetManager(currentSite);
		if (manager == null)
		{
			return false;
		}
		ULS.SendTraceTag(7484574u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "NavigationTermSetView: Fetching item for managed navigation node.");
		ICachedObjectFactory objectFactory = manager.ObjectFactory;
		ICachedPage cachedPage = objectFactory.TryGetObject<ICachedPage>(pageUrl, currentWeb);
		if (cachedPage == null)
		{
			if (CanSkipSecurityTrimming(pageUrl, currentWeb, manager))
			{
				return true;
			}
			cachedPage = objectFactory.CreatePageFromUrl(pageUrl, currentWeb);
		}
		if (cachedPage == null)
		{
			return TaxonomyNavigation.DoesUserHaveNavigationAuthorPermissions(term.TermSet, currentWeb);
		}
		if (cachedPage.ParentList != null && cachedPage.ParentList.WebId != currentWeb.ID)
		{
			ULS.SendTraceTag(7635348u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "NavigationTermSetView: Node being fetched that is not in current site");
		}
		return NavigationHelpers.UserHasRightsToCachedObject(cachedPage, currentWeb);
	}

	private static string GetServerRelativePageUrl(NavigationTerm term)
	{
		if (term.LinkType != NavigationLinkType.FriendlyUrl)
		{
			throw new InvalidOperationException(Resources.GetString("GeneralInvalidObjectState"));
		}
		string resolvedTargetUrlWithoutQuery = term.GetResolvedTargetUrlWithoutQuery();
		if (string.IsNullOrEmpty(resolvedTargetUrlWithoutQuery))
		{
			return null;
		}
		if (CommonUtilities.IsLayoutsUrl(resolvedTargetUrlWithoutQuery))
		{
			return null;
		}
		Match match = pageUrlRegex.Match(resolvedTargetUrlWithoutQuery);
		if (!match.Success)
		{
			return null;
		}
		return match.Groups[1].Value;
	}

	internal HttpUrlBuilder GetResolvedUrl(string treeNodeUrl, HttpUrlQueryBuilder termDrivenQuery, HttpUrlQueryBuilder browserQuery)
	{
		if (string.IsNullOrWhiteSpace(treeNodeUrl))
		{
			return null;
		}
		string url = CommonUtility.ExpandUrlTokens(treeNodeUrl, ServerRelativeSiteUrl, ServerRelativeWebUrl, null);
		HttpUrlBuilder httpUrlBuilder = new HttpUrlBuilder(url);
		if ((httpUrlBuilder.Relativity & (HttpUrlRelativity.Absolute | HttpUrlRelativity.ServerRelative)) == 0)
		{
			return null;
		}
		if (browserQuery != null)
		{
			httpUrlBuilder.Query.MergeFrom(browserQuery);
		}
		if (termDrivenQuery != null)
		{
			httpUrlBuilder.Query.MergeFrom(termDrivenQuery);
		}
		return httpUrlBuilder;
	}
}
