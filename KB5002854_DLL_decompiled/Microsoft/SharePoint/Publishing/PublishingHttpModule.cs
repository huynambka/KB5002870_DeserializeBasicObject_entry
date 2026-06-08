using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.Configuration;
using System.Web.Hosting;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing.Fields;
using Microsoft.SharePoint.Publishing.GlobalEnums;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Publishing;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PublishingHttpModule : IHttpModule
{
	internal struct ChangeSettings
	{
		public bool checkForUpdates;

		public DateTime lastSiteChangeTime;

		public bool checkForRights;

		public ChangeSettings(bool checkForUpdates, bool checkForRights)
		{
			this.checkForUpdates = checkForUpdates;
			lastSiteChangeTime = SPContext.GetContext(HttpContext.Current).Site.LastContentModifiedDate;
			this.checkForRights = checkForRights;
		}
	}

	private const string PublishingCachingHeadersAdded = "PublishingCachingHeadersAdded";

	private const string CLEANEDUPREQUESTS = "cleanedUpSPRequests";

	internal const string DefaultSPContextKey = "DefaultSPContext";

	private static bool moduleInitialized;

	private static object moduleInitializedSyncObject = new object();

	private IVaryByCustomHandler varyByCustomHandler = (IVaryByCustomHandler)(object)new CmsVaryByCustomHandler();

	private static Microsoft.SharePoint.Publishing.Internal.ThreadSafeCache<Guid, bool> publishingSiteActiveMap = new Microsoft.SharePoint.Publishing.Internal.ThreadSafeCache<Guid, bool>();

	private static Microsoft.SharePoint.Publishing.Internal.ThreadSafeCache<Guid, bool> sbwSiteActiveMap = new Microsoft.SharePoint.Publishing.Internal.ThreadSafeCache<Guid, bool>();

	private static readonly Guid EncodeAppRelativePathKillSwitch = new Guid("c97b00fd-3af1-40c3-a98f-e4d83897f1c6");

	private static List<string> allowedHttpVerbs = new List<string> { "GET", "HEAD", "POST" };

	private static HashSet<string> mediaFileExtensions = new HashSet<string>(MediaWebPart.MediaFileExtensions);

	private static readonly Guid DoNotCreateCacheManagerIfNoneExistKillSwitch = new Guid("DF27362A-3C4B-4675-B2AC-3C1D8CF4AD67");

	internal static bool IsSitePublishingSite(SPSite site)
	{
		bool value = false;
		if (!publishingSiteActiveMap.TryGetValue(site.ID, out value))
		{
			value = site.Features[FeatureIds.OfficePublishingSite] != null;
			publishingSiteActiveMap[site.ID] = value;
		}
		return value;
	}

	internal static bool IsSbwPublishingSite(SPSite site)
	{
		bool value = false;
		if (!sbwSiteActiveMap.TryGetValue(site.ID, out value))
		{
			value = site.IsSmallBusinessWebsite();
			sbwSiteActiveMap[site.ID] = value;
		}
		return value;
	}

	public PublishingHttpModule()
	{
		TaxonomyNavigationContext.EnsureCallbackInitialized();
	}

	internal static void MarkRequestForCaching()
	{
		HttpContext.Current.Items["MarkForCache"] = "true";
		DisableWSSCacheHeaders();
		InvalidateOutputCacheRequestItem(HttpContext.Current);
	}

	internal static SPField CreateSPField(string fieldTypeName, SPFieldCollection collection, string fieldName)
	{
		return (SPField)(fieldTypeName.Substring(0, fieldTypeName.IndexOf(',')) switch
		{
			"Microsoft.SharePoint.Publishing.Fields.ContentTypeIdFieldType" => new ContentTypeIdFieldType(collection, fieldName), 
			"Microsoft.SharePoint.Publishing.Fields.SummaryLinkField" => new SummaryLinkField(collection, fieldName), 
			"Microsoft.SharePoint.Publishing.Fields.ImageField" => new ImageField(collection, fieldName), 
			"Microsoft.SharePoint.Publishing.Fields.LinkField" => new LinkField(collection, fieldName), 
			"Microsoft.SharePoint.Publishing.Fields.HtmlField" => new HtmlField(collection, fieldName), 
			"Microsoft.SharePoint.Publishing.Fields.MediaField" => new MediaField(collection, fieldName), 
			_ => null, 
		});
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Init(HttpApplication app)
	{
		if (app != null)
		{
			SPHttpApplication val = (SPHttpApplication)(object)((app is SPHttpApplication) ? app : null);
			if (val != null)
			{
				app.BeginRequest += BeginRequestHandler;
				app.AuthenticateRequest += AuthenticateRequestHandler;
				app.AuthorizeRequest += AuthorizeRequestHandler;
				app.PostAuthorizeRequest += PostAuthorizeRequestHandler;
				app.PostLogRequest += PostLogRequestHandler;
				app.PreSendRequestHeaders += PreSendRequestHeaders;
				app.PreRequestHandlerExecute += PreRequestHandlerExecute;
				app.PostReleaseRequestState += PostReleaseRequestStateHandler;
				app.Error += AppErrorHandler;
				val.SharePointEndRequest += EndRequestHandler;
				val.RegisterGetVaryByCustomStringHandler(varyByCustomHandler);
			}
		}
	}

	private void PreRequestHandlerExecute(object sender, EventArgs e)
	{
		if (HttpContext.Current.Items["DefaultSPContext"] == null)
		{
			return;
		}
		SPSite site = SPContext.Current.Site;
		if (site != null)
		{
			if (IsSbwPublishingSite(site))
			{
				HttpContext.Current.Items["__OverrideThemesLocation"] = true;
				string additionalLocation = SPUrlUtility.CombineUrl(SPUtility.GetServerRelativeUrlFromPrefixedUrl("~sitecollection/Style Library"), "Installed Designs");
				AddDesignNewThemesLocation(additionalLocation);
			}
			if (site.Features[FeatureIds.HtmlDesign] != null)
			{
				HttpContext.Current.Items["__OverrideThemesLocation"] = true;
				string serverRelativeUrlFromPrefixedUrl = SPUtility.GetServerRelativeUrlFromPrefixedUrl("~sitecollection/_catalogs/masterpage/Themable");
				AddDesignNewThemesLocation(serverRelativeUrlFromPrefixedUrl);
			}
		}
	}

	private static void AddDesignNewThemesLocation(string additionalLocation)
	{
		if (!string.IsNullOrEmpty(additionalLocation))
		{
			if (HttpContext.Current.Items.Contains("__NewThemesLocation"))
			{
				HttpContext.Current.Items["__NewThemesLocation"] = string.Concat(HttpContext.Current.Items["__NewThemesLocation"], ",", additionalLocation);
			}
			else
			{
				HttpContext.Current.Items["__NewThemesLocation"] = additionalLocation;
			}
		}
	}

	private static void EnsureInitialize()
	{
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Expected O, but got Unknown
		if (moduleInitialized)
		{
			return;
		}
		checked
		{
			lock (moduleInitializedSyncObject)
			{
				if (moduleInitialized)
				{
					return;
				}
				HttpContext current = HttpContext.Current;
				CommonUtilities.ConfirmNotNull(current, "context");
				CommonUtilities.ConfirmNotNull(current.Request, "context.Request");
				CommonUtilities.ConfirmNotNull(current.Request.ServerVariables, "context.Request.ServerVariables");
				CommonUtilities.ConfirmNotNull(CommonUtilities.CurrentUri, "CommonUtilities.RealCurrentUri");
				ULS.Initialize();
				CmsVirtualPathProvider virtualPathProvider = new CmsVirtualPathProvider();
				HostingEnvironment.RegisterVirtualPathProvider(virtualPathProvider);
				string applicationID = HostingEnvironment.ApplicationID;
				applicationID = applicationID.Substring(10, applicationID.IndexOf('/', 10) - 10);
				string sectionName = "SharePoint/BlobCache";
				if (WebConfigurationManager.GetSection(sectionName) is Hashtable hashtable)
				{
					hashtable["INSTANCE_ID"] = applicationID;
					BlobCache blobCache = BlobCache.GetBlobCache(hashtable, current);
					if (blobCache == null || (blobCache.EnabledPerConfig && !blobCache.IsValid))
					{
						ULSEvent.eventCmsCantBlobCache_ss.Send(applicationID, CommonUtilities.CurrentUri.AbsoluteUri);
					}
				}
				else
				{
					ULSEvent.eventCmsCantBlobCacheWebConfigProblem_ss.Send(applicationID, CommonUtilities.CurrentUri.AbsoluteUri);
				}
				if (!IsMOSSFISStd() && !CacheManagerFactory.ObjectCachePerRequestEnabled())
				{
					string sectionName2 = "SharePoint/ObjectCache";
					if (WebConfigurationManager.GetSection(sectionName2) is Hashtable hashtable2)
					{
						string key = "maxSize";
						int num = 25;
						try
						{
							string s = hashtable2[key] as string;
							int result = 0;
							if (int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out result))
							{
								if (result > 1 && result < 2048)
								{
									num = result;
								}
								else
								{
									ULS.SendTraceTag(1714844468u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "ObjectCache setting in web.config set to '{0}' is ignored since it is out of range. Please set the size between 1 & 2048", result);
								}
							}
						}
						catch (ArgumentNullException)
						{
						}
						catch (FormatException)
						{
						}
						catch (OverflowException)
						{
						}
						CacheManagerUtils.MaxCacheSize = num * 1024 * 1024;
						ULS.SendTraceTag(1714844469u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "ObjectCache size is set to {0} megs.", num);
					}
					else
					{
						ULS.SendTraceTag(1647930936u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Unexpected, "Couldn't find ObjectCache section in Web.config.  Defaulting to {0} megs.", 25);
					}
				}
				else
				{
					ULS.SendTraceTag(1714844470u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "MOSSFIS SKU og cache by request enabled");
				}
				string sectionName3 = "SharePoint/OutputCacheProfiles";
				if (WebConfigurationManager.GetSection(sectionName3) is Hashtable hashtable3)
				{
					string key2 = "useCacheProfileOverrides";
					bool flag = false;
					try
					{
						string value = hashtable3[key2] as string;
						flag = bool.Parse(value);
					}
					catch (ArgumentNullException)
					{
					}
					catch (FormatException)
					{
					}
					catch (OverflowException)
					{
					}
					if (flag)
					{
						CacheProfileFactory.LoadStaticCacheProfiles(hashtable3);
					}
				}
				else
				{
					ULS.SendTraceTag(1701673528u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "Couldn't find OutputCacheProfiles section in Web.config.  Defaulting to normal behaviour.");
				}
				SPFieldCollection.AddSPFieldCreatorDelegate(new CreateSPFieldCallback(CreateSPField));
				ULS.SendTraceTag(947549543u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PublishingHttpModule.Init() calling AppDomainUnloadListener.Register()");
				AppDomainUnloadListener.Register();
				moduleInitialized = true;
			}
		}
	}

	private static bool IsMOSSFISStd()
	{
		bool result = false;
		if (SetupLicensing.IsProductInstalled(SetupLicensingConstants.Acid.OfficeServerFisStandardTrial, SetupLicensingConstants.Acid.OfficeServerFisStandard))
		{
			result = true;
		}
		return result;
	}

	public void BeginRequestHandler(object sender, EventArgs ea)
	{
		EnsureInitialize();
		if (DeveloperDashboard.IsEnabled)
		{
			ULS.TraceLevelOverrideStart(ULSTraceLevel.VerboseEx);
		}
		OverrideUsageAnalyticsData();
	}

	private void AuthorizeRequestHandler(object sender, EventArgs ea)
	{
		PictureHttpModule pictureHttpModule = new PictureHttpModule(sender);
		pictureHttpModule.ProcessPictureRequest();
		BlobCache blobCache = BlobCache.CurrentBlobCache();
		if (blobCache != null)
		{
			blobCache.RewriteUrl(sender, ea, preAuthenticate: false);
		}
		else
		{
			ULS.SendTraceTag(18104350u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.VerboseEx, "Blob Cache unable to rewrite URL because it is null.");
		}
		if (!CacheManagerFactory.ObjectCachePerRequestEnabled())
		{
			CachedObjectFactory.EnsureCacheResyncThread();
		}
	}

	private void PostAuthorizeRequestHandler(object sender, EventArgs e)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected O, but got Unknown
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected O, but got Unknown
		HttpApplication httpApplication = (HttpApplication)sender;
		HttpContext context = httpApplication.Context;
		try
		{
			string item = context.Request.HttpMethod.ToUpper(CultureInfo.InvariantCulture);
			if (!allowedHttpVerbs.Contains(item) || !HttpUrlBuilder.TryCreate(CommonUtilities.CurrentUri, out var builder) || !TaxonomyNavigation.IsFriendlyUrlCandidate(builder))
			{
				return;
			}
			ULS.SendTraceTag(554378u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "PublishingHttpModule.PostAuthorizeRequestHandler(): Handling the URL rewrite for friendly URLs.");
			SPSite val = new SPSite(builder.ToString());
			try
			{
				if (!IsSitePublishingSite(val))
				{
					return;
				}
				using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("PublishingHttpModule.PostAuthorizeRequestHandler: PublishingFriendlyUrl", TaggingUtilities.ReserveTag(24957768u), TaggingUtilities.ReserveTag(24957769u), TaggingUtilities.ReserveTag(24957770u), SPComponentId.Publishing, SPFeatureId.Publishing_PageRender, SPOperationId.Publishing_PageRender_PostAuthorizeRequestHandler, (SPLogType)0);
				SPMonitoredScope val2 = new SPMonitoredScope("PublishingHttpModule: PostAuthorizeRequestHandler", 10u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter() });
				try
				{
					using (new CacheManagerUtils.PrivateContextSite(val, disposeSites: true))
					{
						HttpUrlBuilder httpUrlBuilder = null;
						string[] catalogUrlSegments = null;
						NavigationTerm friendlyUrlTerm;
						ICachedArea cachedAreaForUrl;
						try
						{
							if (!TaxonomyNavigation.TryParseFriendlyUrlInternal(val, builder, out friendlyUrlTerm, out catalogUrlSegments, out cachedAreaForUrl))
							{
								sPReliabilityMonitor.Success();
								return;
							}
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(132041u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "TaxonomyNavigation.TryParseFriendlyUrlInternal has thrown exception : {0}", ex.ToString());
							sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24957771u), ex);
							throw;
						}
						if (friendlyUrlTerm != null)
						{
							httpUrlBuilder = friendlyUrlTerm.GetResolvedTargetUrlBuilder(builder.Query, catalogUrlSegments);
							if (httpUrlBuilder == null)
							{
								sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24957772u), "Unable to resolve the FURL to a TargetUrl");
								return;
							}
							if (catalogUrlSegments.Length == 0)
							{
								HttpUrlBuilder resolvedDisplayUrlBuilder = friendlyUrlTerm.GetResolvedDisplayUrlBuilder(builder.Query);
								HttpUrlBuilder httpUrlBuilder2 = new HttpUrlBuilder(builder);
								httpUrlBuilder2.Path.AsString = resolvedDisplayUrlBuilder.Path.AsString;
								httpUrlBuilder2.Query.AsString = resolvedDisplayUrlBuilder.Query.AsString;
								HttpContext.Current.Items["CanonicalURLWithParameters"] = httpUrlBuilder2.ToString();
								if (builder.IsAbsolute)
								{
									HttpUrlBuilder httpUrlBuilder3 = new HttpUrlBuilder(builder);
									httpUrlBuilder3.Query.AsString = string.Empty;
									httpUrlBuilder3.Path.AsString = resolvedDisplayUrlBuilder.Path.AsString;
									HttpContext.Current.Items[CommonUtilities.UsageEventUrlHttpContextKey] = httpUrlBuilder3.ToString();
								}
								else
								{
									ULS.SendTraceTag(1865729u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PublishingHttpModule: HttpRequest URL is not absolute: " + builder.ToString());
								}
							}
						}
						else
						{
							CachedAreaLookupBase cachedAreaLookup = new CachedAreaLookupBase(val, cachedAreaForUrl);
							string targetForRootFriendlyUrl = TaxonomyNavigation.GetTargetForRootFriendlyUrl(cachedAreaLookup, checkFeatureEnabled: false);
							if (string.IsNullOrEmpty(targetForRootFriendlyUrl))
							{
								sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24957773u), "Unable to get target for root FURL");
								return;
							}
							httpUrlBuilder = new HttpUrlBuilder(targetForRootFriendlyUrl);
							HttpUrlBuilder httpUrlBuilder4 = new HttpUrlBuilder(builder);
							httpUrlBuilder4.Path.AsString = cachedAreaForUrl.Url;
							httpUrlBuilder4.RemoveExtraSlashes();
							HttpContext.Current.Items["CanonicalURLWithParameters"] = httpUrlBuilder4.ToString();
							HttpUrlBuilder httpUrlBuilder5 = new HttpUrlBuilder(httpUrlBuilder4);
							httpUrlBuilder5.Query.AsString = string.Empty;
							HttpContext.Current.Items[CommonUtilities.UsageEventUrlHttpContextKey] = httpUrlBuilder5.ToString();
						}
						if (!httpUrlBuilder.TryChangeRelativityTo(HttpUrlRelativity.AppRelative))
						{
							string text = $"PublishingHttpModule.PostAuthorizeRequestHandler(): Cannot get AppRelative URL for {httpUrlBuilder.ToString()}";
							ULS.SendTraceTag(2168343u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, text);
							sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24957774u), text);
							return;
						}
						string text2 = EncodeAppRelativePath(httpUrlBuilder);
						ULS.SendTraceTag(132042u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PublishingHttpModule: Rewriting Friendly URL as: " + text2);
						context.RewritePath(text2, rebaseClientPath: false);
						SPContext.UpdateAfterUrlRewrite();
						if (friendlyUrlTerm != null)
						{
							TaxonomyNavigationContext.Current.SetRewrittenNavigationTerm(friendlyUrlTerm, catalogUrlSegments);
						}
						HttpUrlBuilder httpUrlBuilder6 = new HttpUrlBuilder(SPAlternateUrl.ContextUri.ToString());
						if (httpUrlBuilder6.Relativity == HttpUrlRelativity.Absolute && httpUrlBuilder6.Path.Segments.Count > 0)
						{
							httpUrlBuilder6.Path.Segments[checked(httpUrlBuilder6.Path.Segments.Count - 1)] = string.Empty;
							httpUrlBuilder6.Query.AsString = string.Empty;
							PublishingBaseUrl.FolderUrl = httpUrlBuilder6.ToString();
						}
						else
						{
							ULS.SendTraceTag(2213720u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "PublishingHttpModule.PostAuthorizeRequestHandler(): Unable to set PublishingBaseUrl because context URL is invalid: {0}", SPAlternateUrl.ContextUri.ToString());
							sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24957775u), "PublishingHttpModule.PostAuthorizeRequestHandler(): Unable to set PublishingBaseUrl because context URL is invalid");
						}
					}
					sPReliabilityMonitor.Success();
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(132043u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "PublishingHttpModule.PostAuthorizeRequestHandler(): Unexpected exception while analyzing URL: " + ex2.ToString());
		}
	}

	internal static string EncodeAppRelativePath(HttpUrlBuilder targetUrl)
	{
		if (!SPKillSwitch.IsActivated(EncodeAppRelativePathKillSwitch, "5/5/2016", "FAST_EncodeAppRelativePath"))
		{
			ULS.SendTraceTag(18916312u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PublishingHttpModule.EncodeAppRelativePath(): Encoding Path using Lax scheme and Query using URI scheme.");
			string text = targetUrl.ToString(HttpUrlEncoding.Lax);
			int num = text.IndexOf("?", StringComparison.OrdinalIgnoreCase);
			if (num > 0)
			{
				string text2 = targetUrl.Query.ToString(HttpUrlEncoding.Uri);
				text = text.Remove(num);
				text += text2;
			}
			return text;
		}
		if (HttpContext.Current != null)
		{
			HttpContext current = HttpContext.Current;
			current.RewritePath("/a%20b", rebaseClientPath: false);
			if (!current.Request.Url.Equals("/a%20b"))
			{
				ULS.SendTraceTag(18916313u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Encoding path using Lax Scheme");
				return targetUrl.ToString(HttpUrlEncoding.Lax);
			}
		}
		ULS.SendTraceTag(18916314u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Encoding path using Uri Scheme");
		return targetUrl.ToString(HttpUrlEncoding.Uri);
	}

	private void AuthenticateRequestHandler(object sender, EventArgs ea)
	{
		BlobCache blobCache = BlobCache.CurrentBlobCache();
		if (blobCache != null)
		{
			blobCache.RewriteUrl(sender, ea, preAuthenticate: true);
		}
		else
		{
			ULS.SendTraceTag(18104351u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.VerboseEx, "Blob Cache unable to rewrite URL because it is null.");
		}
		if (!CacheManagerFactory.ObjectCachePerRequestEnabled())
		{
			CachedObjectFactory.EnsureCacheResyncThread();
		}
	}

	private void PostLogRequestHandler(object sender, EventArgs ea)
	{
		OverrideUsageAnalyticsData();
	}

	private static void OverrideUsageAnalyticsData()
	{
		HttpContext current = HttpContext.Current;
		string friendlyUrlCacheKeyFromContext = CatalogUrlCache.GetFriendlyUrlCacheKeyFromContext();
		if (!string.IsNullOrEmpty(friendlyUrlCacheKeyFromContext))
		{
			UsageAnalyticsInfo usageAnalyticsInfo = CatalogUrlCache.TryGetCachedAnalyticsInfo(friendlyUrlCacheKeyFromContext);
			if (usageAnalyticsInfo != null)
			{
				current.Items[CommonUtilities.UsageEventUrlHttpContextKey] = usageAnalyticsInfo.OriginalUrl;
				current.Items[CommonUtilities.UsageEventSiteHttpContextKey] = usageAnalyticsInfo.SiteId;
				current.Items[CommonUtilities.UsageEventWebHttpContextKey] = usageAnalyticsInfo.WebId;
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Dispose()
	{
	}

	private static void SetWssCacheHeadersIfNecessary(HttpContext context)
	{
		if (context.Items["DontSetCacheHeaders"] == null)
		{
			HttpCachePolicy cache = context.Response.Cache;
			cache.SetCacheability(HttpCacheability.ServerAndPrivate);
			cache.SetLastModified(context.Timestamp);
			cache.SetExpires(context.Timestamp.AddDays(-15.0));
			cache.SetMaxAge(SPUtility.IsInitialContentForStartPage(HttpContext.Current, true) ? TimeSpan.FromSeconds(30.0) : TimeSpan.Zero);
			cache.SetOmitVaryStar(omit: true);
		}
	}

	internal static void DisableWSSCacheHeaders()
	{
		SPContext.Current.UseDefaultCachePolicy = false;
	}

	private static void EnableWSSCacheHeaders()
	{
		SPContext.Current.UseDefaultCachePolicy = true;
	}

	public static void DontChangeCacheHeadersForRequest(HttpContext context)
	{
		context.Items["DontSetCacheHeaders"] = 1;
	}

	public static void DontEnableCachingForRequest(HttpContext context)
	{
		context.Items["DontMarkForCache"] = "true";
		EnableWSSCacheHeaders();
		InvalidateOutputCacheRequestItem(context);
	}

	private static void InvalidateOutputCacheRequestItem(HttpContext context)
	{
		if (context.Items.Contains("CacheDetails"))
		{
			context.Items.Remove("CacheDetails");
		}
	}

	private void AppErrorHandler(object sender, EventArgs ea)
	{
		CleanUpSPRequests();
	}

	private void EndRequestHandler(object sender, EventArgs ea)
	{
		PreSendRequestHeaders(sender, ea);
		if (HttpContext.Current.Items["DefaultSPContext"] != null && CommonUtilities.CurrentUri.AbsolutePath.EndsWith(".aspx", StringComparison.OrdinalIgnoreCase) && SPContext.Current != null)
		{
			SPSite site = SPContext.Current.Site;
			if (site.GetFeaturesIfLoaded() != null)
			{
				if (site.Features[FeatureIds.OfficePublishingSite] != null)
				{
					publishingSiteActiveMap[site.ID] = true;
				}
				else
				{
					publishingSiteActiveMap[site.ID] = false;
				}
				if (site.Features[FeatureIds.SmallBusinessWebsite] != null)
				{
					sbwSiteActiveMap[site.ID] = true;
				}
				else
				{
					sbwSiteActiveMap[site.ID] = false;
				}
			}
		}
		CleanUpSPRequests();
		ULS.TraceLevelOverrideStop();
		TaxonomyCacheStatistics.LogCollectedData();
	}

	private static void TryRedirectToVideoSetUrl()
	{
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Expected O, but got Unknown
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Expected O, but got Unknown
		HttpRequest request = HttpContext.Current.Request;
		HttpResponse response = HttpContext.Current.Response;
		if (response.StatusCode != 404 || !(request.RequestType == "GET"))
		{
			return;
		}
		GetCurrentRequestPathParts(out var directoryPath, out var fileName, out var fileExtension);
		if (string.IsNullOrEmpty(fileExtension) || !mediaFileExtensions.Contains(fileExtension))
		{
			return;
		}
		string text = SPUrlUtility.CombineUrl(SPUrlUtility.CombineUrl(directoryPath, Path.GetFileNameWithoutExtension(fileName)), fileName);
		if (SPContext.Current == null || SPContext.Current.Web == null)
		{
			return;
		}
		try
		{
			SPFile val = null;
			bool flag = false;
			SPMonitoredScope val2 = new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "PublishingHttpModule:TryRedirectToVideoSetUrl - Checking for file at {0}", new object[1] { text }), 10u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter(2) });
			try
			{
				val = CommonUtilities.GetFileFromUrl(text, SPContext.Current.Web);
				flag = val != null && val.Exists;
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			if (flag)
			{
				SPUtility.Redirect(text, (SPRedirectFlags)64, HttpContext.Current);
			}
		}
		catch (ThreadAbortException)
		{
		}
		catch (Exception ex2)
		{
			if (CommonUtilities.IsFatalException(ex2))
			{
				throw;
			}
			ULS.SendTraceTag(2376920u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Unable to retreive the expected videoset file path at {0} due to {1}", text, ex2.ToString());
		}
	}

	private static void GetCurrentRequestPathParts(out string directoryPath, out string fileName, out string fileExtension)
	{
		try
		{
			string leftPart = CommonUtilities.CurrentUri.GetLeftPart(UriPartial.Path);
			fileName = Path.GetFileName(leftPart);
			directoryPath = leftPart.Substring(0, leftPart.LastIndexOf(fileName, StringComparison.OrdinalIgnoreCase));
			fileExtension = Path.GetExtension(fileName).Substring(1);
		}
		catch (ArgumentException)
		{
			directoryPath = (fileExtension = (fileName = null));
		}
	}

	private void PostReleaseRequestStateHandler(object source, EventArgs e)
	{
		try
		{
			PreSendRequestHeaders(source, e);
		}
		finally
		{
			CleanUpSPRequests();
		}
	}

	private void PreSendRequestHeaders(object source, EventArgs e)
	{
		HttpContext current = HttpContext.Current;
		if (current != null && !current.Items.Contains("PublishingCachingHeadersAdded"))
		{
			current.Items["PublishingCachingHeadersAdded"] = true;
			EnableCachingIfAppropriate(current);
			RewriteRedirectToFriendly(current);
			TryRedirectToVideoSetUrl();
		}
	}

	private static void RewriteRedirectToFriendly(HttpContext context)
	{
		if (HttpContext.Current.Items["DefaultSPContext"] == null)
		{
			return;
		}
		HttpResponse response = context.Response;
		if (response.StatusCode != 301 && response.StatusCode != 302)
		{
			return;
		}
		string redirectLocation = response.RedirectLocation;
		if (string.IsNullOrEmpty(redirectLocation) || !(context.Handler is Page))
		{
			return;
		}
		try
		{
			if (!Uri.TryCreate(redirectLocation, UriKind.RelativeOrAbsolute, out var result))
			{
				return;
			}
			SPContext current = SPContext.Current;
			if (current == null || current.Web == null || (result.IsAbsoluteUri && !redirectLocation.StartsWith(current.Web.Url, StringComparison.OrdinalIgnoreCase)))
			{
				return;
			}
			ULS.SendTraceTag(2099022u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Trying to rewrite url {0} into a friendly url...", redirectLocation);
			string friendlyUrlForResolvedTargetUrl = TaxonomyNavigation.GetFriendlyUrlForResolvedTargetUrl(current.Web, result.IsAbsoluteUri ? result.PathAndQuery : result.ToString());
			if (string.IsNullOrEmpty(friendlyUrlForResolvedTargetUrl))
			{
				ULS.SendTraceTag(2099023u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "No rewrite found... Moving on with the original url", redirectLocation);
				return;
			}
			HttpUrlBuilder httpUrlBuilder = new HttpUrlBuilder(friendlyUrlForResolvedTargetUrl);
			friendlyUrlForResolvedTargetUrl = httpUrlBuilder.ToString(HttpUrlEncoding.Uri);
			if (result.IsAbsoluteUri)
			{
				int num = redirectLocation.IndexOf(':');
				if (num > 0)
				{
					int num2 = redirectLocation.IndexOf('/', checked(num + 3));
					if (num2 > 0)
					{
						friendlyUrlForResolvedTargetUrl = redirectLocation.Substring(0, num2) + friendlyUrlForResolvedTargetUrl;
					}
				}
			}
			ULS.SendTraceTag(2099024u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "We were able to rewrite url {0} into {1}.. Changing the response out.", redirectLocation, friendlyUrlForResolvedTargetUrl);
			response.RedirectLocation = friendlyUrlForResolvedTargetUrl;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(2099025u, ULSCat.msoulscat_CMS_Publishing, ex);
		}
	}

	private static bool IsRequestValidForOutputCache(HttpContext context)
	{
		if (context.Request.RequestType == "POST")
		{
			return false;
		}
		if (string.IsNullOrEmpty(context.Items["MarkForCache"] as string))
		{
			return false;
		}
		if (CommonUtilities.IsLayoutsUrl(CommonUtilities.CurrentUri.AbsolutePath))
		{
			return false;
		}
		if (!SPKillSwitch.IsActivated(new Guid("D4942FD2-25E9-4C7F-8E87-FA3FA78F8AB6"), "3/30/2017", "OutputCacheSkip") && SPFarm.IsSPO)
		{
			return false;
		}
		return true;
	}

	internal static bool IsContextPageForOutputCache()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("PublishingHttpModule.IsContextPageForOutputCache", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			HttpContext current = HttpContext.Current;
			if (current != null)
			{
				return GetOutputCacheDetails(current).CanCache;
			}
			return false;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static OutputCacheDetails GetOutputCacheDetails(HttpContext context)
	{
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Invalid comparison between Unknown and I4
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Invalid comparison between Unknown and I8
		if (context.Items["CacheDetails"] is OutputCacheDetails result)
		{
			return result;
		}
		OutputCacheDetails outputCacheDetails = new OutputCacheDetails();
		context.Items["CacheDetails"] = outputCacheDetails;
		if (!IsRequestValidForOutputCache(context))
		{
			return outputCacheDetails;
		}
		SPContext current = SPContext.Current;
		SPSite site = current.Site;
		SiteCacheSettings siteCacheSettings = SiteCacheSettings.GetSiteCacheSettings(site);
		if (!siteCacheSettings.EnableCache)
		{
			CmsVaryByCustomHandler.SetCacheDisabled(site.ID);
			return outputCacheDetails;
		}
		CmsVaryByCustomHandler.SetCacheEnabled(site.ID);
		bool flag = true;
		string reason = "";
		ICacheProfile cacheProfile = null;
		ICacheProfile otherCacheProfile = null;
		int reasonNumber = 0;
		if (context.Items["DontMarkForCache"] != null)
		{
			flag = false;
			reason = Microsoft.SharePoint.Publishing.Internal.Resources.GetString("NoCacheDontCache");
			reasonNumber = 1;
		}
		if (ConsoleVisibleUtilities.GetConsoleVisibleCookieValue())
		{
			flag = false;
			reason = Microsoft.SharePoint.Publishing.Internal.Resources.GetString("NoCacheConsoleVisible");
			reasonNumber = 2;
		}
		ICachedPage cachedPage = null;
		ICacheManager cacheManager = null;
		if (flag)
		{
			cacheManager = CacheManagerFactory.GetManager(site, useContextSite: false, allowContextSiteOptimization: false);
			cachedPage = cacheManager.ObjectFactory.GetPageForCurrentItem();
			if (cachedPage == null)
			{
				flag = false;
				reason = Microsoft.SharePoint.Publishing.Internal.Resources.GetString("NoCacheNoPage");
				reasonNumber = 3;
			}
		}
		if (flag)
		{
			string text = null;
			int num = -1;
			if (!context.Request.IsAuthenticated)
			{
				num = cachedPage.EffectiveAnonymousPageCacheProfileId;
				cacheProfile = CacheProfileFactory.GetCacheProfile(current.Site, num);
				otherCacheProfile = CacheProfileFactory.GetCacheProfile(current.Site, cachedPage.EffectiveAuthenticatedPageCacheProfileId);
				text = Microsoft.SharePoint.Publishing.Internal.Resources.GetString("NoCacheAnonymous");
			}
			else
			{
				num = cachedPage.EffectiveAuthenticatedPageCacheProfileId;
				cacheProfile = CacheProfileFactory.GetCacheProfile(current.Site, num);
				otherCacheProfile = CacheProfileFactory.GetCacheProfile(current.Site, cachedPage.EffectiveAnonymousPageCacheProfileId);
				text = Microsoft.SharePoint.Publishing.Internal.Resources.GetString("NoCacheAuthenticated");
			}
			if (cacheProfile == null)
			{
				flag = false;
				reason = Microsoft.SharePoint.Publishing.Internal.Resources.GetFormattedString("NoCacheNoProfile", num.ToString(CultureInfo.InvariantCulture));
				reasonNumber = 4;
			}
			if (cacheProfile != null && !cacheProfile.EnableCache)
			{
				flag = false;
				reason = Microsoft.SharePoint.Publishing.Internal.Resources.GetFormattedString("NoCacheProfileDisables", cacheProfile.Title, text);
				reasonNumber = 5;
			}
			if (flag && (int)SPContext.Current.FileLevel != 1 && cachedPage.UserHasRights(current.Web, (SPBasePermissions)4))
			{
				flag = false;
				reason = Microsoft.SharePoint.Publishing.Internal.Resources.GetString("NoCacheUserCanEdit");
				reasonNumber = 6;
			}
			if (flag && context.Handler is Page page)
			{
				WebPartManager currentWebPartManager = WebPartManager.GetCurrentWebPartManager(page);
				SPWebPartManager val = (SPWebPartManager)(object)((currentWebPartManager is SPWebPartManager) ? currentWebPartManager : null);
				if (val != null && val.HasPersonalizedParts)
				{
					flag = false;
					reason = Microsoft.SharePoint.Publishing.Internal.Resources.GetString("NoCachePersonalized");
					reasonNumber = 7;
				}
			}
			if (flag && context.Request.IsAuthenticated && (!cacheProfile.CacheForEditRights || cacheProfile.VaryByRights))
			{
				IAclCache aclCache = cacheManager.AclCache;
				if (aclCache != null)
				{
					if (!aclCache.ContainsAllAcls)
					{
						aclCache.LoadAllAcls(cacheManager.ObjectFactory.SuperReaderSite);
					}
					if (aclCache.TooManyAcls)
					{
						flag = false;
						reasonNumber = 9;
						reason = Microsoft.SharePoint.Publishing.Internal.Resources.GetString("NoCacheTooManyAcls");
					}
					if (flag && !cacheProfile.CacheForEditRights)
					{
						Dictionary<Guid, SPBasePermissions> effectiveRightsForAllAcls = aclCache.GetEffectiveRightsForAllAcls(site, SPContext.Current.Web);
						foreach (KeyValuePair<Guid, SPBasePermissions> item in effectiveRightsForAllAcls)
						{
							if ((long)(item.Value & 4) == 4)
							{
								flag = false;
								reason = Microsoft.SharePoint.Publishing.Internal.Resources.GetString("NoCacheUserCanSeeUnpublished");
								reasonNumber = 8;
								break;
							}
						}
					}
				}
			}
		}
		outputCacheDetails.CanCache = flag;
		outputCacheDetails.Reason = reason;
		outputCacheDetails.ReasonNumber = reasonNumber;
		outputCacheDetails.CacheProfile = cacheProfile;
		outputCacheDetails.OtherCacheProfile = otherCacheProfile;
		outputCacheDetails.EnableDebuggingOutput = siteCacheSettings.EnableDebuggingOutput;
		return outputCacheDetails;
	}

	private static void EnableCachingIfAppropriate(HttpContext context)
	{
		if (IsRequestValidForOutputCache(context))
		{
			OutputCacheDetails outputCacheDetails = GetOutputCacheDetails(context);
			if (outputCacheDetails.CanCache)
			{
				EnableCacheProfile(context.Response, context.Request.IsAuthenticated, outputCacheDetails.CacheProfile, outputCacheDetails.OtherCacheProfile);
			}
			else
			{
				SetWssCacheHeadersIfNecessary(context);
				ULS.SendTraceTag(896229751u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Output cache not used due to {0}", outputCacheDetails.Reason);
			}
			if (outputCacheDetails.EnableDebuggingOutput)
			{
				context.Response.Write(outputCacheDetails.DebugStringMessage);
			}
		}
	}

	private static void CleanUpSPRequests()
	{
		HttpContext current = HttpContext.Current;
		if (current == null || current.Items.Contains("cleanedUpSPRequests"))
		{
			return;
		}
		VariationSettingsFactory.CleanupCachedVariationSettings();
		if (CacheManagerFactory.ObjectCachePerRequestEnabled())
		{
			if (!SPKillSwitch.IsActivated(DoNotCreateCacheManagerIfNoneExistKillSwitch, "6/8/2017", "DoNotCreateCacheManagerIfNoneExistKillSwitch"))
			{
				if (SPContext.IsCurrentContextInitialized && SPContext.Current != null && SPContext.Current.Site != null && CacheManagerByRequest.GetManager(SPContext.Current.Site, createIfNoneExist: false) is CacheManagerByRequest cacheManagerByRequest)
				{
					cacheManagerByRequest.Dispose();
				}
			}
			else if (SPContext.Current != null && SPContext.Current.Site != null && CacheManagerByRequest.GetManager(SPContext.Current.Site) is CacheManagerByRequest cacheManagerByRequest2)
			{
				cacheManagerByRequest2.Dispose();
			}
		}
		else
		{
			Hashtable superUserSiteWebHashtableForRequest = CachedObjectFactory.SuperUserSiteWebHashtableForRequest;
			if (superUserSiteWebHashtableForRequest != null)
			{
				foreach (object value in superUserSiteWebHashtableForRequest.Values)
				{
					SPWeb val = (SPWeb)((value is SPWeb) ? value : null);
					if (val != null)
					{
						val.Close();
					}
				}
			}
			superUserSiteWebHashtableForRequest = CachedObjectFactory.SuperReaderSiteWebHashtableForRequest;
			if (superUserSiteWebHashtableForRequest != null)
			{
				foreach (object value2 in superUserSiteWebHashtableForRequest.Values)
				{
					SPWeb val2 = (SPWeb)((value2 is SPWeb) ? value2 : null);
					if (val2 != null)
					{
						val2.Close();
					}
				}
			}
			if (current != null)
			{
				SuperSites.DisposeAll(current, "SuperUserSite");
				SuperSites.DisposeAll(current, "SuperReaderSite");
				if (current.Items["cacheSite"] != null)
				{
					object obj = current.Items["cacheSite"];
					SPSite val3 = (SPSite)((obj is SPSite) ? obj : null);
					if (val3 != null)
					{
						val3.Close();
					}
				}
				if (current.Items["KpiWebsToClose"] is Dictionary<Guid, SPWeb> dictionary)
				{
					foreach (SPWeb value3 in dictionary.Values)
					{
						value3.Close();
					}
				}
			}
		}
		current.Items["cleanedUpSPRequests"] = true;
	}

	private static string GetAudienceVaryByCustom()
	{
		SortedDictionary<Guid, bool> audiences = new SortedDictionary<Guid, bool>();
		SortedDictionary<string, bool> distributionLists = new SortedDictionary<string, bool>();
		SortedDictionary<string, bool> siteGroups = new SortedDictionary<string, bool>();
		AudienceLoader.GetAudiencesFetchedDuringPageRequest(out audiences, out distributionLists, out siteGroups);
		StringBuilder stringBuilder = new StringBuilder();
		if (audiences.Count > 0)
		{
			stringBuilder.Append(";");
			stringBuilder.Append("audiencetargeting");
			foreach (Guid key in audiences.Keys)
			{
				stringBuilder.Append("A" + key.ToString());
				stringBuilder.Append("|");
			}
		}
		if (distributionLists.Count > 0)
		{
			if (stringBuilder.Length == 0)
			{
				stringBuilder.Append(";");
				stringBuilder.Append("audiencetargeting");
			}
			foreach (string key2 in distributionLists.Keys)
			{
				stringBuilder.Append("D" + key2);
				stringBuilder.Append("|");
			}
		}
		if (siteGroups.Count > 0)
		{
			if (stringBuilder.Length == 0)
			{
				stringBuilder.Append(";");
				stringBuilder.Append("audiencetargeting");
			}
			foreach (string key3 in siteGroups.Keys)
			{
				stringBuilder.Append("G" + key3);
				stringBuilder.Append("|");
			}
		}
		return stringBuilder.ToString();
	}

	private static void EnableCacheProfile(HttpResponse response, bool isAuthenticated, ICacheProfile profile, ICacheProfile otherProfile)
	{
		ULS.SendTraceTag(896229936u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Enabling specified cache profile: {0}", profile.Title);
		ULS.SendTraceTag(896229937u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "EnableCache: {0}  Duration: {1}  VaryByParam: {2}  CheckForUpdates: {3}  CheckForRights: {4}", profile.EnableCache.ToString(), profile.Duration, profile.VaryByParam, profile.CheckForUpdates.ToString(), profile.CheckForRights.ToString());
		if (!profile.EnableCache)
		{
			return;
		}
		response.Cache.SetCacheability(profile.Cacheability);
		response.Cache.SetExpires(DateTime.Now.AddSeconds(profile.Duration));
		response.Cache.SetValidUntilExpires(validUntilExpires: true);
		string text = "";
		if (!CacheProfileFactory.UseCacheProfileOverrides)
		{
			text = GetAudienceVaryByCustom();
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("cachingenabled;HostName;wpcustomized;authenticated;console" + text + ";");
		if (!string.IsNullOrEmpty(profile.VaryByHeader) && profile.VaryByHeader.Contains("Browser"))
		{
			stringBuilder.Append("Browser;");
		}
		ICacheProfile cacheProfile = ((!isAuthenticated) ? profile : otherProfile);
		if (profile != null)
		{
			stringBuilder.Append("ANON:" + (cacheProfile.VaryByRights ? "rights;" : string.Empty) + (cacheProfile.CacheForEditRights ? "filelevel" : "editing") + ";" + (string.IsNullOrEmpty(cacheProfile.VaryByCustom) ? string.Empty : cacheProfile.VaryByCustom));
		}
		ICacheProfile cacheProfile2 = (isAuthenticated ? profile : otherProfile);
		if (profile != null)
		{
			stringBuilder.Append("AUTH:" + (cacheProfile2.VaryByRights ? "rights;" : string.Empty) + (cacheProfile2.CacheForEditRights ? "filelevel" : "editing") + ";" + (string.IsNullOrEmpty(cacheProfile2.VaryByCustom) ? string.Empty : cacheProfile2.VaryByCustom));
		}
		response.Cache.SetVaryByCustom(stringBuilder.ToString());
		if (profile.VaryByParam != null)
		{
			string[] array = profile.VaryByParam.Split(',');
			string[] array2 = array;
			foreach (string header in array2)
			{
				response.Cache.VaryByParams[header] = true;
			}
		}
		if (otherProfile.VaryByParam != null)
		{
			string[] array3 = otherProfile.VaryByParam.Split(',');
			string[] array4 = array3;
			foreach (string header2 in array4)
			{
				response.Cache.VaryByParams[header2] = true;
			}
		}
		if (response.Cache.VaryByParams != null && !response.Cache.VaryByParams["*"])
		{
			foreach (string friendlyUrlQueryParam in TaxonomyNavigationContext.FriendlyUrlQueryParams)
			{
				response.Cache.VaryByParams[friendlyUrlQueryParam] = true;
			}
		}
		if (profile.VaryByHeader != null)
		{
			string[] array5 = profile.VaryByHeader.Split(',');
			string[] array6 = array5;
			foreach (string header3 in array6)
			{
				response.Cache.VaryByHeaders[header3] = true;
			}
		}
		if (otherProfile.VaryByHeader != null)
		{
			string[] array7 = otherProfile.VaryByHeader.Split(',');
			string[] array8 = array7;
			foreach (string header4 in array8)
			{
				response.Cache.VaryByHeaders[header4] = true;
			}
		}
		if (profile.CheckForUpdates || profile.CheckForRights)
		{
			ChangeSettings changeSettings = new ChangeSettings(profile.CheckForUpdates, profile.CheckForRights);
			response.Cache.AddValidationCallback(ValidateCache, changeSettings);
		}
		HttpContext.Current.Items["useContext"] = true;
	}

	public static void ValidateCache(HttpContext context, object data, ref HttpValidationStatus status)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull(context, "context");
		CommonUtilities.ConfirmNotNull(context.Items, "context.Items");
		CommonUtilities.ConfirmNotNull(CommonUtilities.CurrentUri, "CommonUtilities.RealCurrentUri");
		ChangeSettings changeSettings = (ChangeSettings)data;
		SPSite val = null;
		bool flag = false;
		if (context.Items["cacheSite"] != null)
		{
			object obj = context.Items["cacheSite"];
			val = (SPSite)((obj is SPSite) ? obj : null);
		}
		if (val == null)
		{
			val = new SPSite(CommonUtilities.CurrentUri.ToString());
			flag = true;
		}
		DateTime lastContentModifiedDate = val.LastContentModifiedDate;
		if (flag)
		{
			val.Close();
		}
		if (changeSettings.checkForUpdates && changeSettings.lastSiteChangeTime != lastContentModifiedDate)
		{
			changeSettings.lastSiteChangeTime = lastContentModifiedDate;
			status = HttpValidationStatus.Invalid;
			ULS.SendTraceTag(959590756u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Invalidating URL {0} from the cache due to site change", CommonUtilities.CurrentUri.AbsoluteUri);
		}
		else
		{
			status = HttpValidationStatus.Valid;
		}
	}
}
