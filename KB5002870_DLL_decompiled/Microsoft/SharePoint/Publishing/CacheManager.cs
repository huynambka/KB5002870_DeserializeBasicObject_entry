using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing;

internal class CacheManager : ICacheManager
{
	private const string DeferCheckForChangesString = "DeferCheckForChanges";

	private const int FlushCacheThreshold = 1000;

	internal static readonly Guid GlobalLogSuperUserTokenKillSwitch = new Guid("c3e74644-5c63-489d-8fe2-79b461feec65");

	private static ISPReaderWriterLock managersLock = SPReaderWriterLock.Create("CacheManager", ULSCat.msoulscat_CMS_Caching, -1, LockRecursionPolicy.SupportsRecursion);

	private static Dictionary<Guid, CacheManager> managers = new Dictionary<Guid, CacheManager>();

	private static long totalSize;

	private long lastContentModifiedTicks;

	private long lastSecurityModifiedTicks;

	private Microsoft.SharePoint.Publishing.Internal.ThreadSafeCache<string, object> rootWebCache;

	private Microsoft.SharePoint.Publishing.Internal.ThreadSafeCache<string, object> masterPageGalleryCache;

	private Microsoft.SharePoint.Publishing.Internal.ThreadSafeCache<string, object> cacheProfilesCache;

	private MobileCache mobileCache;

	private AclCache aclCache;

	private CachedObjectFactory cachedObjectFactory;

	private Guid siteId;

	private Guid subscriptionId;

	private string siteUrl;

	private Guid cacheProfilesListId;

	private int lastCacheFlushCount;

	private SPChangeToken change;

	private SPUserToken adminToken;

	private SPUserToken superReaderToken;

	private TimeSpan timeoutValue;

	private string localServiceName;

	private string superUserName;

	private static string rootWebTime = "RootWebTime";

	internal Guid RootWebId { get; private set; }

	internal DateTime SuperUsersTokenCreated { get; private set; }

	internal Guid MasterPageGalleryListId { get; private set; }

	public Guid SiteId => siteId;

	public Guid SubscriptionId => subscriptionId;

	public string SiteUrl => siteUrl;

	public SPUserToken AdminToken
	{
		get
		{
			EnsureUserTokens();
			return adminToken;
		}
	}

	public SPUserToken SuperReaderToken
	{
		get
		{
			EnsureUserTokens();
			return superReaderToken;
		}
	}

	private bool DeferCheckForChanges
	{
		get
		{
			bool result = false;
			HttpContext current = HttpContext.Current;
			if (current != null && current.Items.Contains(CheckForChangesDeferredKeyName))
			{
				result = true;
			}
			return result;
		}
		set
		{
			HttpContext current = HttpContext.Current;
			if (current == null)
			{
				ULS.SendTraceTag(6369696u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "Trying to SET DeferCheckForChanges called when HttpContext is null is not supported.");
				throw new InvalidOperationException();
			}
			if (value)
			{
				current.Items[CheckForChangesDeferredKeyName] = true;
				ULS.SendTraceTag(6369697u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "DeferCheckForChanges: Set to TRUE. We will do CheckForChanges later");
			}
			else if (current.Items.Contains(CheckForChangesDeferredKeyName))
			{
				current.Items.Remove(CheckForChangesDeferredKeyName);
				ULS.SendTraceTag(6369698u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "DeferCheckForChanges: Set to FALSE. This means we must have done the check for changes");
			}
		}
	}

	private string CheckForChangesDeferredKeyName => "DeferCheckForChanges" + siteId;

	public ICachedObjectFactory ObjectFactory => cachedObjectFactory;

	public Microsoft.SharePoint.Publishing.Internal.ThreadSafeCache<string, object> RootWebItemCache => rootWebCache;

	public DateTime RootWebTime => (DateTime)rootWebCache[rootWebTime];

	public Microsoft.SharePoint.Publishing.Internal.ThreadSafeCache<string, object> MasterPageGalleryCache => masterPageGalleryCache;

	public IMobileCache MobileCache
	{
		get
		{
			if (mobileCache == null)
			{
				mobileCache = new MobileCache(this);
			}
			return mobileCache;
		}
	}

	public Microsoft.SharePoint.Publishing.Internal.ThreadSafeCache<string, object> CacheProfilesListCache => cacheProfilesCache;

	public IAclCache AclCache => aclCache;

	private static int GroupsOffset(SPUserToken token)
	{
		byte[] binaryToken = token.BinaryToken;
		int num = -1;
		if (binaryToken == null)
		{
			return -1;
		}
		if (binaryToken.Length < 24)
		{
			return -1;
		}
		return checked(40 + binaryToken[20] + binaryToken[21] * 256 + binaryToken[22] * 256 * 256 + binaryToken[23] * 256 * 256 * 256);
	}

	private static IEnumerable<SPClaim> EnumerateClaims(SPUserToken token)
	{
		byte[] binaryToken = token.BinaryToken;
		if (binaryToken == null)
		{
			yield return null;
		}
		int groupOffset = GroupsOffset(token);
		if (groupOffset == -1)
		{
			yield return null;
		}
		if (!SPKillSwitch.IsActivated(new Guid("3BFC86CC-1213-4A6E-8DD5-4BFFF7B264B7"), "12/09/2015", "LogClaimsProperly") && groupOffset >= binaryToken.Length)
		{
			yield return null;
			yield break;
		}
		if (groupOffset > binaryToken.Length)
		{
			yield return null;
			yield break;
		}
		SPClaimProviderManager claimMgr = SPClaimProviderManager.Local;
		checked
		{
			int groupCount = binaryToken[groupOffset] + binaryToken[groupOffset + 1] * 256 + binaryToken[groupOffset + 2] * 256 * 256 + binaryToken[groupOffset + 3] * 256 * 256 * 256;
			for (int i = 0; i < groupCount; i++)
			{
				int offset = groupOffset + binaryToken[groupOffset + 4 + i * 8] + binaryToken[groupOffset + 4 + i * 8 + 1] * 256 + binaryToken[groupOffset + 4 + i * 8 + 2] * 256 * 256 + binaryToken[groupOffset + 4 + i * 8 + 3] * 256 * 256 * 256;
				int sidSize = binaryToken[groupOffset + 8 + i * 8] + binaryToken[groupOffset + 8 + i * 8 + 1] * 256 + binaryToken[groupOffset + 8 + i * 8 + 2] * 256 * 256 + binaryToken[groupOffset + 8 + i * 8 + 3] * 256 * 256 * 256;
				string encodedClaim = Encoding.UTF8.GetString(binaryToken, offset, sidSize);
				SPClaim decodedClaim = null;
				try
				{
					decodedClaim = claimMgr.DecodeClaim(encodedClaim);
				}
				catch (ArgumentException)
				{
					ULS.SendTraceTag(17114841u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "Couldn't decode claim. EncodedClaim: '{0}'.", encodedClaim);
				}
				yield return decodedClaim;
			}
		}
	}

	internal static void DontCallLogTokenClaims(SPUserToken token)
	{
		try
		{
			string text = Encoding.UTF8.GetString(token.BinaryToken);
			ULS.SendTraceTag(17114842u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "Tracing out SuperReader token - full encoded claim is : '{0}'.", text);
			foreach (SPClaim item in EnumerateClaims(token))
			{
				if (item != null)
				{
					ULS.SendTraceTag(17114843u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "Claim in token. Claim: '{0}'.", item.ToString(true));
				}
				else
				{
					ULS.SendTraceTag(17114844u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "Claim in token. Claim: null");
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17114845u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Unexpected, "Exception logging claims from the token. Exception: '{0}'.", ex);
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "9ce3745c-a049-4e2f-86ca-14ed4cfedc03" })]
	private CacheManager(SPSite site)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		int num = 10;
		SPMonitoredScope val = new SPMonitoredScope("Create CacheManager", 500u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter(num) });
		try
		{
			siteId = site.ID;
			subscriptionId = CommonUtilities.GetSubscriptionIdForSite(site);
			siteUrl = site.Url;
			rootWebCache = new Microsoft.SharePoint.Publishing.Internal.ThreadSafeCache<string, object>();
			rootWebCache[rootWebTime] = DateTime.Now;
			SuperUsersTokenCreated = CacheSuperUsers.TimeAdminTokenCreated;
			masterPageGalleryCache = new Microsoft.SharePoint.Publishing.Internal.ThreadSafeCache<string, object>();
			cacheProfilesCache = new Microsoft.SharePoint.Publishing.Internal.ThreadSafeCache<string, object>();
			aclCache = new AclCache(site.Url + "(ACL)", this);
			timeoutValue = SPWebService.ContentService.TokenTimeout.Subtract(new TimeSpan(0, 15, 0));
			PopulateSuperStarUsers(this, site, timeoutValue);
			cachedObjectFactory = new CachedObjectFactory(this, CachedAreaUtils.GetAreaId(site.RootWeb));
			RootWebId = site.RootWeb.ID;
			SPWeb val2 = cachedObjectFactory.OpenWebFromSuperUserSite(RootWebId);
			try
			{
				SPList list = val2.GetList(SPUrlUtility.CombineUrl(val2.ServerRelativeUrl, "_catalogs/masterpage"));
				MasterPageGalleryListId = list.ID;
			}
			catch (FileNotFoundException)
			{
				MasterPageGalleryListId = Guid.Empty;
				ULS.SendTraceTag(6369688u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Could not find Master Page Gallery for site {0}. This might be because this is a non-publishing site.", site.Url);
			}
			catch (ArgumentException)
			{
				MasterPageGalleryListId = Guid.Empty;
				ULS.SendTraceTag(6369689u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Could not find Master Page Gallery for site {0}. This might be because this is a non-publishing site.", site.Url);
			}
			catch (UnauthorizedAccessException ex3)
			{
				ULS.SendTraceTag(7964750u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Could not find Master Page Gallery for site {0}. Access denied.", site.Url);
				using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("CacheManager-Constructor-GetMasterPageGallery", TaggingUtilities.ReserveTag(7964751u), TaggingUtilities.ReserveTag(7964752u), TaggingUtilities.ReserveTag(7964753u), (SPLogType)0))
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7964754u), ex3);
				}
				throw;
			}
			try
			{
				SPList list2 = val2.GetList(SPUrlUtility.CombineUrl(val2.ServerRelativeUrl, "Cache Profiles"));
				cacheProfilesListId = list2.ID;
			}
			catch (FileNotFoundException)
			{
				cacheProfilesListId = Guid.Empty;
			}
			catch (ArgumentException)
			{
				cacheProfilesListId = Guid.Empty;
			}
			catch (UnauthorizedAccessException ex6)
			{
				ULS.SendTraceTag(7964755u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Could not find Cache Profiles for site {0}. Access denied.", site.Url);
				using (SPReliabilityMonitor sPReliabilityMonitor2 = new SPReliabilityMonitor("CacheManager-Constructor-GetCacheProfiles", TaggingUtilities.ReserveTag(7964756u), TaggingUtilities.ReserveTag(7964757u), TaggingUtilities.ReserveTag(7964758u), (SPLogType)0))
				{
					sPReliabilityMonitor2.UnexpectedFailure(TaggingUtilities.ReserveTag(7964759u), ex6);
				}
				throw;
			}
			SiteCacheSettings siteCacheSettings = SiteCacheSettings.GetSiteCacheSettings((ICacheManager)this);
			lastCacheFlushCount = siteCacheSettings.FarmCacheFlushCount;
			cachedObjectFactory.SetMaximumCacheSize(siteCacheSettings.ObjectCacheSize);
			change = site.CurrentChangeToken;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal bool HasTimedOut()
	{
		return SuperUsersTokenCreated.Add(timeoutValue) < DateTime.UtcNow;
	}

	private static void PopulateSuperStarUsers(CacheManager manager, SPSite site, TimeSpan timeOutValue)
	{
		bool isSystemAccountUsedAsPortalSuperUser = true;
		bool isClaimsSuperUserFailure = false;
		bool isClaimsSuperReaderFailure = false;
		string configuredSuperUserName = string.Empty;
		string configuredReaderUserName = string.Empty;
		if (CacheSuperUsers.IsInitialized)
		{
			manager.superUserName = CacheSuperUsers.SuperUserName;
			manager.adminToken = CacheSuperUsers.SuperUserToken;
			manager.localServiceName = CacheSuperUsers.SuperReaderName;
			manager.superReaderToken = CacheSuperUsers.SuperReaderToken;
			CacheSuperUsers.TimeOutValue = timeOutValue;
			return;
		}
		CommonUtilities.RunWithElevatedSite(site, allowUnsafeUpdates: true, delegate(SPSite newSite)
		{
			//IL_01cd: Expected O, but got Unknown
			SPWeb rootWeb = newSite.RootWeb;
			rootWeb.AllowUnsafeUpdates = true;
			if (((SPPersistedObject)newSite.WebApplication).Properties.ContainsKey("portalsuperuseraccount"))
			{
				string empty = string.Empty;
				configuredSuperUserName = ((SPPersistedObject)newSite.WebApplication).Properties["portalsuperuseraccount"] as string;
				if (!string.IsNullOrEmpty(configuredSuperUserName))
				{
					try
					{
						empty = CommonUtilities.GetUserNameFromNTUserName(configuredSuperUserName, newSite.WebApplication);
						manager.superUserName = empty;
						manager.adminToken = rootWeb.GetUserToken(manager.superUserName);
						isSystemAccountUsedAsPortalSuperUser = false;
					}
					catch (SPException)
					{
						isClaimsSuperUserFailure = true;
					}
					catch (ArgumentException)
					{
						isClaimsSuperUserFailure = true;
					}
				}
			}
			if (isSystemAccountUsedAsPortalSuperUser)
			{
				manager.UseSystemAsSuperUser(newSite);
			}
			string value = string.Empty;
			if (((SPPersistedObject)rootWeb.Site.WebApplication).Properties.ContainsKey("portalsuperreaderaccount"))
			{
				configuredReaderUserName = ((SPPersistedObject)rootWeb.Site.WebApplication).Properties["portalsuperreaderaccount"] as string;
				try
				{
					value = CommonUtilities.GetUserNameFromNTUserName(configuredReaderUserName, newSite.WebApplication);
				}
				catch (SPException)
				{
					isClaimsSuperReaderFailure = true;
				}
				catch (ArgumentException)
				{
					isClaimsSuperReaderFailure = true;
				}
			}
			if (string.IsNullOrEmpty(value))
			{
				ULS.SendTraceTag(8177358u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "SuperReaderName not retrieved. Falling back to LocalServiceSid.");
				manager.localServiceName = new SecurityIdentifier(WellKnownSidType.LocalServiceSid, null).Translate(typeof(NTAccount)).Value;
			}
			else
			{
				manager.localServiceName = value;
			}
			try
			{
				manager.superReaderToken = rootWeb.GetUserToken(manager.localServiceName);
				if (!SPKillSwitch.IsActivated(GlobalLogSuperUserTokenKillSwitch, "10/21/2015", "LogSuperReaderToken"))
				{
					DontCallLogTokenClaims(manager.superReaderToken);
				}
			}
			catch (SPException ex5)
			{
				SPException ex6 = ex5;
				ULS.SendTraceTag(6369690u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Monitorable, "Could not get token super reader token.  User is {0}.  No user to default to, throwing exception. Exception: {1}. Stacktrace: {2}.", manager.localServiceName, ((Exception)(object)ex6).Message, ((Exception)(object)ex6).StackTrace);
				throw;
			}
			if (isClaimsSuperUserFailure || isClaimsSuperReaderFailure)
			{
				LogClaimsFailure(configuredSuperUserName, configuredReaderUserName, isClaimsSuperUserFailure, isClaimsSuperReaderFailure);
			}
		});
		if (!CacheSuperUsers.IsInitialized)
		{
			CacheSuperUsers.Initialize(manager.superUserName, manager.adminToken, manager.localServiceName, manager.superReaderToken, timeOutValue, forcedInitialize: false);
		}
	}

	private void EnsureUserTokens()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		CodeToRunElevated val = null;
		if (CacheSuperUsers.IsInitialized && !(subscriptionId == Guid.Empty))
		{
			return;
		}
		if (val == null)
		{
			val = (CodeToRunElevated)delegate
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_000c: Expected O, but got Unknown
				SPSite val2 = new SPSite(siteId);
				try
				{
					PopulateSuperStarUsers(this, val2, timeoutValue);
					if (subscriptionId == Guid.Empty)
					{
						subscriptionId = CommonUtilities.GetSubscriptionIdForSite(val2);
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			};
		}
		SPSecurity.RunWithElevatedPrivileges(val);
	}

	private void UseSystemAsSuperUser(SPSite elevatedSite)
	{
		ULS.SendTraceTag(6369691u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Monitorable, "Could not get token super user token, reverting to system account.  User is {0}", superUserName);
		adminToken = elevatedSite.RootWeb.CurrentUser.UserToken;
		LogSuperUserMisconfigured(((SPPrincipal)elevatedSite.RootWeb.CurrentUser).LoginName);
	}

	private static void LogClaimsFailure(string superUserNameToLog, string superReaderNameToLog, bool isClaimsSuperUserFailure, bool isClaimsSuperReaderFailure)
	{
		string text = (isClaimsSuperUserFailure ? string.Format(CultureInfo.InvariantCulture, "portalsuperuseraccount : {0}", new object[1] { superUserNameToLog }) : string.Empty);
		if (isClaimsSuperReaderFailure)
		{
			if (!string.IsNullOrEmpty(text))
			{
				text += " and";
			}
			text += string.Format(CultureInfo.InvariantCulture, "portalsuperreaderaccount : {0}", new object[1] { superReaderNameToLog });
		}
		ULS.SendTraceTag(6369692u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Monitorable, "Could not get tokens for the following account(s) : ", text);
		LogClaimsFailureMessage(text);
	}

	private static void LogSuperUserMisconfigured(string userName)
	{
		ULSEvent.eventCmsObjectCacheSuperUserMisconfigured_s.Send(userName);
	}

	private static void LogClaimsFailureMessage(string userName)
	{
		ULSEvent.eventCmsObjectCacheSuperReaderMisconfigured_s.Send(userName);
	}

	public static ICacheManager TryGetManager(SPSite site)
	{
		CacheManager value = null;
		if (HttpContext.Current != null)
		{
			value = HttpContext.Current.Items["CacheManager" + site.ID] as CacheManager;
		}
		if (value != null && value.HasTimedOut())
		{
			ULS.SendTraceTag(8943201u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Cache manager has timed out for site: {0}", site.ID);
			value.FlushCache(logFlush: false);
			value = null;
		}
		if (value == null)
		{
			using (managersLock.AcquireUpgradableReaderLock())
			{
				managers.TryGetValue(site.ID, out value);
				if (value != null && !string.IsNullOrEmpty(value.SiteUrl) && !value.SiteUrl.Equals(site.Url, StringComparison.OrdinalIgnoreCase))
				{
					value.FlushCache(logFlush: true);
					value = null;
				}
			}
		}
		return value;
	}

	internal static ICacheManager GetManager(SPSite site, bool useContextSite, bool allowContextSiteOptimization, bool refreshIfNoContext)
	{
		CacheManager value = null;
		bool flag = false;
		if (useContextSite && HttpContext.Current != null)
		{
			value = HttpContext.Current.Items["ContextCacheManager"] as CacheManager;
			site = CacheManagerUtils.SPContext.Site;
		}
		if (value == null && HttpContext.Current != null)
		{
			value = HttpContext.Current.Items["CacheManager" + site.ID.ToString()] as CacheManager;
		}
		if (value == null || value.DeferCheckForChanges)
		{
			if (value == null)
			{
				if (allowContextSiteOptimization && CacheManagerUtils.CurrentSite != null && (useContextSite || CacheManagerUtils.SPContext.Site.ID == site.ID))
				{
					useContextSite = true;
					site = CacheManagerUtils.SPContext.Site;
				}
				using (managersLock.AcquireReaderLock())
				{
					managers.TryGetValue(site.ID, out value);
				}
			}
			if (value != null && value.HasTimedOut())
			{
				ULS.SendTraceTag(8943202u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Cache manager has timed out for site: {0}", site.ID);
				value.FlushCache(logFlush: false);
				value = null;
			}
			if (value == null)
			{
				value = new CacheManager(site);
				flag = true;
				using (managersLock.AcquireWriterLock())
				{
					managers[site.ID] = value;
				}
			}
			else if ((HttpContext.Current != null && useContextSite) || refreshIfNoContext)
			{
				value.CheckForChanges(site, forceGetChanges: false);
			}
			if (HttpContext.Current != null)
			{
				HttpContext.Current.Items["CacheManager" + site.ID.ToString()] = value;
				if (useContextSite)
				{
					HttpContext.Current.Items["ContextCacheManager"] = value;
				}
			}
			if (flag && HttpContext.Current != null)
			{
				ICachedArea rootArea = value.ObjectFactory.RootArea;
				ULS.SendTraceTag(6369693u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.VerboseEx, "Creating Cached Root Area in ICacheManager init. Url : '{0}'", rootArea.Url);
			}
		}
		return value;
	}

	public void CheckForChanges(SPSite site, bool forceGetChanges)
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected O, but got Unknown
		if (CacheManagerUtils.PrivateContextSite.GetPrivateContextSite() != null)
		{
			DeferCheckForChanges = true;
			return;
		}
		long num = lastContentModifiedTicks;
		long num2 = lastSecurityModifiedTicks;
		lastContentModifiedTicks = site.LastContentModifiedDate.Ticks;
		lastSecurityModifiedTicks = site.LastSecurityModifiedDate.Ticks;
		aclCache.UpdateGlobalVersion(lastSecurityModifiedTicks);
		MaintainCachesByUsage();
		if (forceGetChanges || lastContentModifiedTicks > num || lastSecurityModifiedTicks > num2)
		{
			SiteCacheSettings siteCacheSettings = SiteCacheSettings.GetSiteCacheSettings(site);
			if (checked(forceGetChanges || lastContentModifiedTicks > siteCacheSettings.ImportCacheThrashPreventionFactorInTicks + num || lastSecurityModifiedTicks > siteCacheSettings.ImportCacheThrashPreventionFactorInTicks + num2))
			{
				SPSite val = null;
				try
				{
					bool flag = true;
					bool threwException = false;
					SPChangeToken latestToken = null;
					SPChangeCollection val2 = null;
					SuppressAccessDeniedRedirectInScope val3 = new SuppressAccessDeniedRedirectInScope();
					try
					{
						val2 = GetChanges(site, out threwException, out latestToken);
					}
					catch (UnauthorizedAccessException)
					{
						flag = false;
						ULS.SendTraceTag(6369694u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Current user : {0} does not have rights to run site.GetChanges.", (site.RootWeb.CurrentUser == null) ? "Anonymous" : ((object)site.RootWeb.CurrentUser).ToString());
					}
					finally
					{
						((IDisposable)val3)?.Dispose();
					}
					if (!flag)
					{
						val = ObjectFactory.SuperUserSite;
						val2 = GetChanges(val, out threwException, out latestToken);
					}
					change = latestToken;
					if (!threwException && ((SPBaseCollection)val2).Count < 1000)
					{
						HandleChanges(val2);
						cachedObjectFactory.HandleChanges(val2);
						cachedObjectFactory.SetMaximumCacheSize(siteCacheSettings.ObjectCacheSize);
						aclCache.MaintainCacheByUsage();
						if (lastCacheFlushCount < siteCacheSettings.FarmCacheFlushCount)
						{
							FlushCache(logFlush: true);
						}
					}
					else
					{
						if (val2 != null && ((SPBaseCollection)val2).Count == 1000)
						{
							ULS.SendTraceTag(6369695u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "Too many changes found.  Flushing the cache.");
						}
						FlushCache(logFlush: true);
					}
				}
				finally
				{
					if (val != null)
					{
						CachedObjectFactoryUtils.DisposeOfContextSiteIfNecessary(val);
					}
				}
			}
		}
		if (DeferCheckForChanges)
		{
			DeferCheckForChanges = false;
		}
	}

	private SPChangeCollection GetChanges(SPSite site, out bool threwException, out SPChangeToken latestToken)
	{
		//IL_0040: Expected O, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		latestToken = site.CurrentChangeToken;
		SPChangeCollection result = null;
		try
		{
			SPChangeQuery val = new SPChangeQuery(true, true);
			val.ChangeTokenStart = change;
			val.ChangeTokenEnd = latestToken;
			val.FetchLimit = 1000L;
			result = site.GetChanges(val);
			threwException = false;
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			threwException = true;
			ULS.SendTraceTag(6369699u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Unexpected, "Exception occurred while getting changes. Flushing the cache. Start ChangeToken: '{0}', End ChangeToken : '{1}'. Exception : {2}", (change == (SPChangeToken)null) ? "null" : ((object)change).ToString(), latestToken, ((object)ex2).ToString());
		}
		return result;
	}

	private void HandleChanges(SPChangeCollection changes)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		foreach (SPChange item in (SPBaseCollection)changes)
		{
			SPChange val = item;
			SPChangeSite val2 = (SPChangeSite)(object)((val is SPChangeSite) ? val : null);
			if (val2 != null)
			{
				masterPageGalleryCache.Flush();
				rootWebCache.Flush();
				rootWebCache[rootWebTime] = DateTime.Now;
				break;
			}
			SPChangeItem val3 = (SPChangeItem)(object)((val is SPChangeItem) ? val : null);
			if (val3 != null)
			{
				if (val3.ListId == MasterPageGalleryListId)
				{
					masterPageGalleryCache.Flush();
				}
				if (val3.ListId == cacheProfilesListId)
				{
					cacheProfilesCache.Flush();
				}
				if (val3.WebId == RootWebId)
				{
					rootWebCache.Flush();
					rootWebCache[rootWebTime] = DateTime.Now;
				}
				if (mobileCache != null)
				{
					mobileCache.FlushCachedMappingsFile(val3);
					mobileCache.FlushCachedMobileChannels(val3.ListId);
				}
				continue;
			}
			SPChangeList val4 = (SPChangeList)(object)((val is SPChangeList) ? val : null);
			if (val4 != null)
			{
				if (val4.Id == MasterPageGalleryListId)
				{
					masterPageGalleryCache.Flush();
				}
				if (val4.Id == cacheProfilesListId)
				{
					cacheProfilesCache.Flush();
				}
				if (val4.WebId == RootWebId)
				{
					rootWebCache.Flush();
					rootWebCache[rootWebTime] = DateTime.Now;
				}
				if (mobileCache != null)
				{
					mobileCache.FlushCachedMobileChannels(val4);
				}
				continue;
			}
			SPChangeWeb val5 = (SPChangeWeb)(object)((val is SPChangeWeb) ? val : null);
			if (val5 != null)
			{
				if (val5.Id == RootWebId)
				{
					rootWebCache.Flush();
					rootWebCache[rootWebTime] = DateTime.Now;
				}
				if (mobileCache != null)
				{
					mobileCache.FlushCachedMappingsFile(val5);
				}
			}
		}
	}

	public void FlushCache(bool logFlush)
	{
		using (managersLock.AcquireWriterLock())
		{
			ObjectFactory.FlushCache(logFlush);
			managers.Remove(siteId);
		}
		TaxonomyNavigation.FlushSiteFromCacheWithoutSecurityCheck(subscriptionId, siteId);
	}

	private static void MaintainCachesByUsage()
	{
		double num = 1.1;
		double num2 = 0.75;
		checked
		{
			int num3 = managers.Keys.Count * 2;
			if (CacheManagerUtils.MaxCacheSize <= 0 || !((double)totalSize > (double)CacheManagerUtils.MaxCacheSize * num))
			{
				return;
			}
			Stack<DictionaryEntry>[] array = new Stack<DictionaryEntry>[num3];
			AclCache[] array2 = new AclCache[num3];
			ICachedObjectFactory[] array3 = new ICachedObjectFactory[num3];
			int num4 = 0;
			foreach (CacheManager value in managers.Values)
			{
				array3[num4] = ((ICacheManager)value).ObjectFactory;
				if (((ICacheManager)value).ObjectFactory is CachedObjectFactory cachedObjectFactory)
				{
					array[num4] = cachedObjectFactory.GetCacheEntriesSortedByUsage();
					num4++;
				}
				array2[num4] = ((ICacheManager)value).AclCache as AclCache;
				if (array2[num4] != null)
				{
					array[num4] = array2[num4].GetCacheEntriesSortedByUsage();
					num4++;
				}
			}
			long num5 = (long)((double)CacheManagerUtils.MaxCacheSize * num2);
			if (num5 < 1)
			{
				num5 = 1L;
			}
			bool flag = true;
			while (totalSize > num5 && flag)
			{
				flag = false;
				int num6 = -1;
				int num7 = int.MaxValue;
				for (int i = 0; i < num3; i++)
				{
					if (array[i] != null && array[i].Count > 0)
					{
						flag = true;
						int num8 = (int)array[i].Peek().Value;
						if (num8 < num7)
						{
							num7 = num8;
							num6 = i;
						}
					}
				}
				if (flag)
				{
					DictionaryEntry dictionaryEntry = array[num6].Pop();
					if (array2[num6] != null)
					{
						array2[num6].RemoveKey((Guid)dictionaryEntry.Key);
					}
					else if (array3[num6] is CachedObjectFactory cachedObjectFactory2)
					{
						cachedObjectFactory2.RemoveKey((string)dictionaryEntry.Key);
					}
				}
				else
				{
					ULS.SendTraceTag(6369728u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Unexpected, "MaintainCachesByUsage : Empty caches with non-zero caceh size. Flush all the caches.");
					FlushAllCaches();
				}
			}
		}
	}

	internal static void FlushAllCaches()
	{
		ULS.SendTraceTag(6369729u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "FlushAllCaches : Flushing all the caches.");
		int count = managers.Count;
		AclCache[] array = new AclCache[count];
		ICachedObjectFactory[] array2 = new ICachedObjectFactory[count];
		int num = 0;
		foreach (CacheManager value in managers.Values)
		{
			array2[num] = value.ObjectFactory;
			array[num] = value.aclCache;
			num = checked(num + 1);
		}
		if (count > 0)
		{
			ICachedObjectFactory[] array3 = array2;
			foreach (ICachedObjectFactory cachedObjectFactory in array3)
			{
				if (cachedObjectFactory != null && cachedObjectFactory.CacheManager != null)
				{
					ULS.SendTraceTag(6369730u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "FlushAllCaches : Flushing object cache for site id : '{0}'", cachedObjectFactory.CacheManager.SiteId);
					cachedObjectFactory.CacheManager.FlushCache(logFlush: true);
				}
			}
			AclCache[] array4 = array;
			for (int j = 0; j < array4.Length; j++)
			{
				array4[j]?.Flush();
			}
		}
		if (totalSize > 0)
		{
			ULS.SendTraceTag(6369731u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "FlushAllCaches : Even after flushing all caches the totalSize != 0. (CacheManager.totalSize = {0}). Now resetting it to 0", totalSize);
			Interlocked.Exchange(ref totalSize, 0L);
		}
	}

	internal static void AdjustEstimatedCacheSize(long change)
	{
		Interlocked.Add(ref totalSize, change);
	}
}
