using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Marketplace.OfficeProxy;
using Microsoft.SharePoint.Packaging;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[ClientCallableType(Name = "AppInstance", ServerTypeId = "{211A55DF-058B-4917-AC93-2B5E08B1A9FD}", FactoryType = typeof(SPObjectFactory), ObjectIdentityPropertyName = "CanonicalId", ScriptClientNamespace = "SP", ManagedClientNamespace = "Microsoft.SharePoint.Client")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPAppInstance
{
	private string title;

	private Guid id;

	private Uri launchUrl;

	private Guid siteId;

	private Guid webId;

	private SPAppInstanceStatus status;

	private SPApp app;

	private SPApp asyncDownloadApp;

	private Uri remoteAppUrl;

	private Uri appWebUrl;

	private Uri appWebFullUrl;

	private bool inError;

	private string oauthAppId;

	private DateTime creationTimeUtc;

	private SPAppJobOperation lastJobOperation;

	private bool wasLastJobCancelled;

	private bool wasLastJobManuallyCancelled;

	private bool isIconHosted;

	private Guid previousSourceInfoId;

	private int creatorId;

	private Uri settingsPageUrl;

	private SPAppInstallationLocaleSettings installationLocaleSettings;

	private SPAppMetadataDetail appMetaDetail;

	private SqlSession cachedSqlSession;

	internal int CreatorId => creatorId;

	internal SPAppInstallationLocaleSettings InstallationLocaleSettings => installationLocaleSettings;

	[ClientCallableProperty]
	public Uri ImageUrl
	{
		get
		{
			if (!string.IsNullOrEmpty(IconUrlRelative))
			{
				return new Uri(IconUrlRelative, UriKind.Relative);
			}
			return null;
		}
	}

	[ClientCallableProperty]
	public Uri ImageFallbackUrl
	{
		get
		{
			if (app != null && app.IconFallbackUrlAbsolute != null)
			{
				return new Uri(app.IconFallbackUrlAbsolute, UriKind.RelativeOrAbsolute);
			}
			return null;
		}
	}

	[ClientCallableProperty]
	public byte[] PackageFingerprint
	{
		get
		{
			if (app != null)
			{
				return app.GetFingerprint();
			}
			return null;
		}
	}

	[ClientCallableProperty]
	public Guid ProductId => App.ProductId;

	internal string IconUrlRelative
	{
		get
		{
			if (isIconHosted)
			{
				return GenerateRelativeIconUrl(Id, App.GetFingerprint());
			}
			return null;
		}
	}

	internal DateTime UtcCreationTime => creationTimeUtc;

	internal SPAppJobOperation LastJobOperation => lastJobOperation;

	internal bool WasLastJobCancelled => wasLastJobCancelled;

	internal bool WasLastJobManuallyCancelled => wasLastJobManuallyCancelled;

	[ClientCallableProperty]
	public string AppPrincipalId => oauthAppId;

	[ClientCallableProperty]
	public bool InError => inError;

	public SPApp App => app;

	internal SPApp AsyncDownloadApp => asyncDownloadApp;

	[ClientCallableProperty]
	public Guid SiteId => siteId;

	[ClientCallableProperty]
	public Guid WebId => webId;

	[ClientCallableProperty]
	public string Title => title;

	[ClientCallableProperty]
	public Guid Id => id;

	internal string CanonicalId => SPObjectFactory.GetAppInstanceCanonicalId(Id, webId, siteId);

	[ClientCallableProperty(Name = "StartPage", SetProperty = false)]
	public Uri LaunchUrl => launchUrl;

	[ClientCallableProperty]
	public SPAppInstanceStatus Status => status;

	[ClientCallableProperty]
	public Uri RemoteAppUrl => remoteAppUrl;

	[ClientCallableProperty]
	public Uri AppWebFullUrl
	{
		get
		{
			if (appWebFullUrl == null && appWebUrl != null)
			{
				SPSite sPSite = ((SPContext.Current == null || SPContext.Current.Site == null) ? new SPSite(SiteId) : new SPSite(siteId, SPContext.Current.Site.Zone));
				using (sPSite)
				{
					using SPWeb sPWeb = sPSite.OpenWeb(appWebUrl.ToString());
					if (sPWeb.Exists)
					{
						appWebFullUrl = new Uri(sPWeb.Url);
					}
					else
					{
						ULS.SendTraceTag(2376717u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPAppInstance: The Url '{0}' cannot be resolved to a web. The web may be temporarily unavailable.", appWebUrl);
						appWebFullUrl = null;
					}
				}
			}
			return appWebFullUrl;
		}
	}

	[ClientCallableProperty]
	public Uri SettingsPageUrl => settingsPageUrl;

	internal Uri AppWebRelativeUrl => appWebUrl;

	internal SqlSession SqlSession
	{
		get
		{
			if (cachedSqlSession == null)
			{
				using SPSite sPSite = new SPSite(siteId);
				cachedSqlSession = sPSite.SqlSession;
			}
			return cachedSqlSession;
		}
	}

	internal SPAppInstance(string title, Guid id, Uri launchUrl, Guid siteId, Guid webId, SPAppInstanceStatus status, Uri remoteAppUrl, Uri appWebUrl, bool inError, string oauthAppId, DateTime creationTimeUtc, SPApp app, SPApp asyncDownloadApp, SPAppJobOperation lastJobOperation, bool wasLastJobCancelled, bool wasLastJobManuallyCancelled, bool isIconHosted, Guid previousSourceInfoId, int creatorId, Uri settingsPageUrl, int installationLCID)
	{
		this.title = title;
		this.id = id;
		this.launchUrl = launchUrl;
		this.siteId = siteId;
		this.webId = webId;
		this.status = status;
		this.remoteAppUrl = remoteAppUrl;
		this.appWebUrl = appWebUrl;
		this.inError = inError;
		this.oauthAppId = oauthAppId;
		this.creationTimeUtc = creationTimeUtc;
		this.app = app;
		this.asyncDownloadApp = asyncDownloadApp;
		this.lastJobOperation = lastJobOperation;
		this.wasLastJobCancelled = wasLastJobCancelled;
		this.wasLastJobManuallyCancelled = wasLastJobManuallyCancelled;
		this.isIconHosted = isIconHosted;
		this.previousSourceInfoId = previousSourceInfoId;
		this.creatorId = creatorId;
		this.settingsPageUrl = settingsPageUrl;
		installationLocaleSettings = new SPAppInstallationLocaleSettings(installationLCID);
	}

	internal static SPAppInstance GetById(Guid siteId, Guid webId, Guid instanceId)
	{
		using SPSite sPSite = new SPSite(siteId);
		return SprocWrappers.GetAppInstanceById(sPSite.SqlSession, siteId, webId, instanceId, Thread.CurrentThread.CurrentUICulture.LCID);
	}

	internal static string GenerateRelativeIconUrl(Guid instanceId, byte[] fingerprint)
	{
		string valueToEncode = Convert.ToBase64String(fingerprint);
		string text = SPHttpUtility.UrlKeyValueEncode("InstanceId", instanceId.ToString());
		string text2 = SPHttpUtility.UrlKeyValueEncode("Fingerprint", valueToEncode);
		return string.Format(CultureInfo.InvariantCulture, "appicons.ashx?{0}&{1}", new object[2] { text, text2 });
	}

	[ClientCallableMethod]
	public IList<SPAppInstanceErrorDetails> GetErrorDetails()
	{
		IList<SPAppInstanceErrorDetails> list = new List<SPAppInstanceErrorDetails>();
		foreach (string item in SprocWrappers.GetAppInstanceErrorsById(SqlSession, siteId, id))
		{
			list.Add(SPAppInstanceErrorDetails.FromXml(item));
		}
		return list;
	}

	internal static void ClearAppWebById(Guid siteId, Guid appInstanceId)
	{
		using SPSite sPSite = new SPSite(siteId);
		SprocWrappers.UpdateAppInstanceAppWebById(sPSite.SqlSession, null, siteId, appInstanceId);
	}

	internal static void SetAppWebById(Guid webId, Guid siteId, Guid appInstanceId)
	{
		using SPSite sPSite = new SPSite(siteId);
		SprocWrappers.UpdateAppInstanceAppWebById(sPSite.SqlSession, webId, siteId, appInstanceId);
	}

	internal static void SetRemoteAppUrlById(Uri remoteAppUrl, Guid siteId, Guid appInstanceId)
	{
		using SPSite sPSite = new SPSite(siteId);
		SetRemoteAppUrlById(sPSite.SqlSession, remoteAppUrl, siteId, appInstanceId);
	}

	internal static void SetRemoteAppUrlById(SqlSession sqlSession, Uri remoteAppUrl, Guid siteId, Guid appInstanceId)
	{
		SprocWrappers.UpdateAppInstanceRemoteAppUrlById(sqlSession, remoteAppUrl, siteId, appInstanceId);
	}

	internal static void SetLaunchUrlById(Uri launchUrl, Guid siteId, Guid appInstanceId)
	{
		using SPSite sPSite = new SPSite(siteId);
		SprocWrappers.UpdateAppInstanceLaunchUrlById(sPSite.SqlSession, launchUrl, siteId, appInstanceId);
	}

	internal static void SetSettingsPageUrlById(Uri settingPageUrl, Guid siteId, Guid appInstanceId)
	{
		using SPSite sPSite = new SPSite(siteId);
		SprocWrappers.UpdateAppInstanceSettingsPageUrlById(sPSite.SqlSession, settingPageUrl, siteId, appInstanceId);
	}

	[ClientCallable]
	public Guid Uninstall()
	{
		return Uninstall(adminOperationMode: false);
	}

	internal Guid Uninstall(bool adminOperationMode)
	{
		if (Status == SPAppInstanceStatus.Initialized)
		{
			Delete();
			return Guid.Empty;
		}
		return UninstallInternal(adminOperationMode);
	}

	internal Guid UninstallInternal(bool adminOperationMode)
	{
		using SPSite sPSite = new SPSite(siteId);
		sPSite.AdministratorOperationMode = adminOperationMode;
		using SPWeb web = sPSite.OpenWeb(webId);
		if (InError && DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.AppInErrorUnInstall))
		{
			IList<SPAppJob> jobs = GetJobs();
			if (jobs.Count > 0)
			{
				SprocWrappers.FinishJob(SqlSession, jobs[0].Id, jobs[0].InstallationId, jobs[0].SiteId, Status);
			}
		}
		Guid guid = ((sPSite.SiteSubscription == null) ? Guid.Empty : sPSite.SiteSubscription.Id.Id);
		SPUserEngagement.WriteLog("AppLifeCycleUninstallAppInstance");
		ULS.SendTraceTag(2884422u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppInstance: Queuing uninstall for app instance {0} on sitesubscription {1} site {2} web {3}", Id, guid, SiteId, WebId);
		SPApp sPApp = App;
		Guid result = sPApp.Uninstall(this, web);
		SPAppAnalyticsUtility.LogAppEvent(sPSite, AppAnalyticsEventId.AppUninstall, App.ProductId);
		return result;
	}

	internal SPAppMetadataDetail GetAppDetails(SPWeb web)
	{
		if (web.ID != WebId)
		{
			ULS.SendTraceTag(6411593u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "web id for web paramater doesn't match web associated with the appinstance.");
			throw new ArgumentException(null, "web");
		}
		if (appMetaDetail == null)
		{
			SPAppMetadataDetail appDetails = null;
			SPAppSource source = App.Source;
			if (source == SPAppSource.Marketplace)
			{
				OfficeProxy.GetAppDetails(null, App.ContentMarket, app.AssetId, out appDetails);
			}
			else if (source == SPAppSource.CorporateCatalog || (!SPKillSwitch.IsActivated(SPCorporateCatalogAccessorBase.SiteCollectionCatalogKillSwitch, "10/31/2016", "Enable site collection app catalog") && source == SPAppSource.SiteCollectionCorporateCatalog))
			{
				ISPCorporateCatalogAccessor iSPCorporateCatalogAccessor = null;
				try
				{
					switch (source)
					{
					case SPAppSource.CorporateCatalog:
						iSPCorporateCatalogAccessor = new SPTenantCorporateCatalogAccessor(web);
						break;
					case SPAppSource.SiteCollectionCorporateCatalog:
						iSPCorporateCatalogAccessor = new SPSiteCollectionCorporateCatalogAccessor(web);
						break;
					}
					Guid productId = App.ProductId;
					if (iSPCorporateCatalogAccessor != null && productId != Guid.Empty)
					{
						appDetails = iSPCorporateCatalogAccessor.GetAppDetailsByProductID(productId);
					}
				}
				finally
				{
					iSPCorporateCatalogAccessor?.Dispose();
				}
			}
			appMetaDetail = appDetails;
		}
		return appMetaDetail;
	}

	[ClientCallable]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public void Upgrade(Stream appPackageStream)
	{
		using SPSite sPSite = new SPSite(siteId);
		using SPWeb web = sPSite.OpenWeb(WebId);
		Guid guid = ((sPSite.SiteSubscription == null) ? Guid.Empty : sPSite.SiteSubscription.Id.Id);
		SPUserEngagement.WriteLog("AppLifeCycleUpgradeAppInstance");
		ULS.SendTraceTag(2884423u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppInstance: Queuing upgrade for app instance {0} on sitesubscription {1} site {2} web {3}", Id, guid, SiteId, WebId);
		SPApp appToUpgradeTo = SPApp.LoadAppWithRemoteChecks(web, appPackageStream);
		Upgrade(appToUpgradeTo);
	}

	internal IList<SPAppJob> GetJobs()
	{
		IList<SPAppJob> allJobsForInstance = SprocWrappers.GetAllJobsForInstance(SqlSession, Id, siteId);
		_ = allJobsForInstance.Count;
		return allJobsForInstance;
	}

	internal SPAppJob GetJobById(Guid jobId)
	{
		return SprocWrappers.GetJobById(SqlSession, Id, jobId, siteId);
	}

	[ClientCallable]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public bool CancelAllJobs()
	{
		bool result = false;
		IList<SPAppJob> jobs = GetJobs();
		foreach (SPAppJob item in jobs)
		{
			item.Cancel();
			result = true;
		}
		return result;
	}

	[ClientCallableMethod(OperationType = OperationType.Read, IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal string GetAppDatabaseConnectionString()
	{
		bool flag = SPTenantAdmin.IsCurrentUserTenantAdministrator() || SPTenantAdmin.IsCurrentUserMemberOfTenantAdminsGroup();
		SPContext current = SPContext.Current;
		if (current == null || current.Site == null || !flag)
		{
			ULS.SendTraceTag(6346586u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Unauthorized call to AppDatabaseConnectionString, SPContext == null: {0}, SpContext.Site == null: {1}, isTenantAdmin: {2}", current == null, current == null || current.Site == null, flag);
			throw new UnauthorizedAccessException();
		}
		if (AppWebRelativeUrl != null)
		{
			using SPWeb sPWeb = current.Site.OpenWeb(AppWebRelativeUrl.ToString());
			if (sPWeb.Exists && sPWeb.WebTemplateId == 2757)
			{
				ULS.SendTraceTag(6346587u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Unauthorized call to AppDatabaseConnectionString, call is not allowed for Access databases.");
				throw new UnauthorizedAccessException();
			}
		}
		IList<Tuple<string, Guid, string>> results = new List<Tuple<string, Guid, string>>(1);
		SqlSession sqlSession = SqlSession;
		using (SPSqlCommand sPSqlCommand = new SPSqlCommand())
		{
			sPSqlCommand.AppendQuery("SELECT DatabaseName, ReferenceId, TargetAppId FROM TVF_AppDatabaseMetadata_AppInstallationId(@SiteId, @AppInstallationId)");
			sPSqlCommand.Parameters.AddWithValue("@SiteId", SiteId);
			sPSqlCommand.Parameters.AddWithValue("@AppInstallationId", Id);
			using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sPSqlCommand);
			while (sqlDataReader.Read())
			{
				results.Add(new Tuple<string, Guid, string>((string)sqlDataReader["DatabaseName"], (Guid)sqlDataReader["ReferenceId"], (string)sqlDataReader["TargetAppId"]));
			}
		}
		string connectionString = null;
		if (results.Count != 0)
		{
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				connectionString = SPDatabaseDeploymentGroup.GetConnectionStringForApp(results[0].Item3, SiteId, results[0].Item1, results[0].Item2);
			});
		}
		return connectionString;
	}

	internal void SetOAuthAppId(SPWeb web, string appId)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (string.IsNullOrEmpty(appId))
		{
			throw new ArgumentNullException("appId");
		}
		SPServiceContext context = SPServiceContext.GetContext(web.Site);
		appId = SPAppPrincipalInfo.NormalizeAppIdentifier(context, appId);
		oauthAppId = appId;
		SprocWrappers.SetOAuthAppIdOnAppInstance(web.Site.SqlSession, siteId, Id, oauthAppId);
	}

	internal void EnsureOAuthAppId(SPWeb web)
	{
		if (string.IsNullOrEmpty(AppPrincipalId))
		{
			string orCreateAppPrincipal = GetOrCreateAppPrincipal(web);
			SetOAuthAppId(web, orCreateAppPrincipal);
		}
	}

	private string GetOrCreateAppPrincipal(SPWeb web)
	{
		SPAppManifest appManifest = app.GetAppManifest(web);
		string appTitle = Title;
		return SPAppPrincipalPermissionsManager.GetOrCreateAppPrincipal(web, appManifest.AppPermissionRequests, appManifest.AppPrincipal, appTitle);
	}

	[ClientCallable]
	public Guid Install()
	{
		return Install(administratorOperationMode: false);
	}

	internal Guid Install(bool administratorOperationMode)
	{
		using SPSite sPSite = new SPSite(siteId);
		sPSite.AdministratorOperationMode = administratorOperationMode;
		using SPWeb web = sPSite.OpenWeb(WebId);
		return InstallCore(web);
	}

	internal Guid InstallCore(SPWeb web)
	{
		EnsureOAuthAppId(web);
		Guid guid = ((web.Site.SiteSubscription == null) ? Guid.Empty : web.Site.SiteSubscription.Id.Id);
		SPUserEngagement.WriteLog("AppLifeCycleInstallAppInstance");
		ULS.SendTraceTag(2884424u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppInstance: Queuing install for app instance {0} on sitesubscription {1} site {2} web {3}", Id, guid, SiteId, WebId);
		Guid result = App.Install(this, web, AppPrincipalId, alwaysOverwrite: false);
		SPAppAnalyticsUtility.LogAppEvent(web.Site, AppAnalyticsEventId.AppInstall, App.ProductId);
		return result;
	}

	internal void SetAsyncDownloadApp(SPSite site, SPApp asyncApp)
	{
		SprocWrappers.SetAsyncDownloadAppForAppInstance(site.SqlSession, Id, site.ID, asyncApp.SourceInfoId);
	}

	internal Guid UpgradeToAsyncDownloadApp()
	{
		return Upgrade(AsyncDownloadApp);
	}

	internal Guid Upgrade(SPApp appToUpgradeTo)
	{
		return Upgrade(appToUpgradeTo, adminOperationMode: false);
	}

	internal Guid Upgrade(SPApp appToUpgradeTo, bool adminOperationMode)
	{
		return App.Upgrade(this, appToUpgradeTo, adminOperationMode);
	}

	public Guid Disable()
	{
		return Disable(SPAppDisableAuthority.Local);
	}

	private Guid Disable(SPAppDisableAuthority authority)
	{
		using SPSite sPSite = new SPSite(siteId);
		using SPWeb sPWeb = sPSite.OpenWeb(WebId);
		Guid guid = ((sPSite.SiteSubscription == null) ? Guid.Empty : sPSite.SiteSubscription.Id.Id);
		ULS.SendTraceTag(2884425u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppInstance: Queuing disable for app instance {0} on sitesubscription {1} site {2} web {3}", Id, guid, SiteId, WebId);
		return Disable(authority, sPWeb.CurrentUser, sPWeb);
	}

	private Guid Disable(SPAppDisableAuthority authority, SPUser user, SPWeb web)
	{
		SPAppAdministrationSecurityContext.DemandInstallRights(web);
		SprocWrappers.SetDisableAuthority(web.Site.SqlSession, authority, siteId, Id);
		if (Status == SPAppInstanceStatus.Disabled)
		{
			ULS.SendTraceTag(2376093u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppInstance: This app instance is already disabled, but the disable authority will still be updated.");
			return Guid.Empty;
		}
		return App.Restore(this, web, isDisable: true, user);
	}

	internal Guid SuperuserDisable(SPAppDisableAuthority authority, SPContentDatabase contentDatabase)
	{
		SPAppAdministrationSecurityContext.DemandFarmAdminRights();
		SprocWrappers.SetDisableAuthority(contentDatabase.SqlSession, authority, siteId, Id);
		if (Status == SPAppInstanceStatus.Disabled)
		{
			ULS.SendTraceTag(2762135u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppInstance: This app instance is already disabled, but the disable authority will still be updated.");
			return Guid.Empty;
		}
		return App.SuperuserRestore(this, contentDatabase, isDisable: true);
	}

	[ClientCallable]
	public Guid Recycle()
	{
		using SPSite sPSite = new SPSite(siteId);
		if (!sPSite.ContentDatabase.SupportsAppRecycleBin)
		{
			throw new NotImplementedException();
		}
		using SPWeb sPWeb = sPSite.OpenWeb(webId);
		if (!sPWeb.RecycleBinEnabled)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "CannotRecycleAppRecycleBinDisabled"));
		}
		Guid guid = ((sPSite.SiteSubscription == null) ? Guid.Empty : sPSite.SiteSubscription.Id.Id);
		ULS.SendTraceTag(4215965u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppInstance: Queuing recycle for app instance {0} on sitesubscription {1} site {2} web {3}", Id, guid, SiteId, WebId);
		SPApp sPApp = App;
		Guid result = sPApp.Recycle(this, sPWeb);
		SPAppAnalyticsUtility.LogAppEvent(sPSite, AppAnalyticsEventId.AppRecycle, App.ProductId);
		return result;
	}

	[ClientCallable]
	public Guid Restore()
	{
		using SPSite sPSite = new SPSite(siteId);
		if (!sPSite.ContentDatabase.SupportsAppRecycleBin)
		{
			throw new NotImplementedException();
		}
		try
		{
			using SPWeb sPWeb = sPSite.OpenWeb(webId);
			if (!sPWeb.RecycleBinEnabled)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "CannotRestoreAppRecycleBinDisabled"));
			}
			Guid guid = ((sPSite.SiteSubscription == null) ? Guid.Empty : sPSite.SiteSubscription.Id.Id);
			ULS.SendTraceTag(4215966u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppInstance: Queuing restore for app instance {0} on sitesubscription {1} site {2} web {3}", Id, guid, SiteId, WebId);
			SPApp sPApp = App;
			Guid result = sPApp.RestoreFromRecycleBin(this, sPWeb);
			SPAppAnalyticsUtility.LogAppEvent(sPSite, AppAnalyticsEventId.AppRestore, App.ProductId);
			return result;
		}
		catch (FileNotFoundException)
		{
			ULS.SendTraceTag(4215967u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPAppInstance: Restoring app instance {0} failed because the parent web with id {1} was deleted.", Id, webId);
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "CannotRestoreApp_WebDeleted"));
		}
	}

	internal Uri ResolveUrl(Uri url)
	{
		if (url == null)
		{
			return null;
		}
		if (url.IsAbsoluteUri)
		{
			ULS.SendTraceTag(1111318u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppInstance: The Url '{0}' is absolute, no Url fixup is being done.", url);
			return url;
		}
		Dictionary<string, string> tokenMap = BuildTokenMap();
		TokenReplacer tokenReplacer = new TokenReplacer(tokenMap);
		string combinedUrl = tokenReplacer.ReplaceStart(url.OriginalString);
		return CreateUriFromString(combinedUrl);
	}

	private Dictionary<string, string> BuildTokenMap()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(2);
		Uri uri = AppWebFullUrl;
		if (uri != null)
		{
			dictionary.Add("~appWebUrl", uri.AbsoluteUri.TrimEnd('/'));
		}
		Uri uri2 = RemoteAppUrl;
		if (uri2 != null)
		{
			dictionary.Add("~remoteAppUrl", uri2.AbsoluteUri.TrimEnd('/'));
		}
		return dictionary;
	}

	private static Uri CreateUriFromString(string combinedUrl)
	{
		if (Uri.TryCreate(combinedUrl, UriKind.Absolute, out var result))
		{
			ULS.SendTraceTag(1111320u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppInstance: Successfuly created absolute url '{0}' ", result);
			return result;
		}
		ULS.SendTraceTag(1111321u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppInstance: Failed to create absolute url from '{0}'", combinedUrl);
		throw new InvalidDataException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppPackageMalformedUrl", combinedUrl));
	}

	internal void Delete()
	{
		using SPSite sPSite = new SPSite(siteId);
		using SPWeb web = sPSite.OpenWeb(WebId);
		SPAppAdministrationSecurityContext.DemandInstallRights(web);
		using (new SPServiceContextScope(SPServiceContext.GetContext(sPSite)))
		{
			SPAppPrincipalPermissionsManager.CleanupAppPrincipalPermissionsOnAppUninstall(sPSite.SqlSession, SiteId, WebId, Id, AppPrincipalId, deleteAutoDeployedAppPrincipal: true);
		}
		Guid siteSubscriptionId = ((sPSite.SiteSubscription == null) ? Guid.Empty : sPSite.SiteSubscription.Id.Id);
		SprocWrappers.DeleteAppInstance(SqlSession, Id, SiteId, WebId, siteSubscriptionId);
		SPAppAnalyticsUtility.LogAppEvent(sPSite, AppAnalyticsEventId.AppUninstall, App.ProductId);
	}

	internal void SuperuserDelete(SqlSession sqlSession)
	{
		SPAppAdministrationSecurityContext.DemandFarmAdminRights();
		SprocWrappers.DeleteAppInstance(sqlSession, Id, SiteId, WebId, Guid.Empty);
	}

	[ClientCallable]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPApp GetPreviousAppVersion()
	{
		if (previousSourceInfoId == Guid.Empty)
		{
			return null;
		}
		return SprocWrappers.GetAppBySourceInfoId(SqlSession, SiteId, previousSourceInfoId);
	}

	[ClientCallable]
	public void RetryAllJobs()
	{
		using SPSite sPSite = new SPSite(SiteId);
		using SPWeb web = sPSite.OpenWeb(WebId);
		SPAppAdministrationSecurityContext.DemandInstallRights(web);
		Guid guid = ((sPSite.SiteSubscription == null) ? Guid.Empty : sPSite.SiteSubscription.Id.Id);
		IList<SPAppJob> jobs = GetJobs();
		foreach (SPAppJob item in jobs)
		{
			SPUserEngagement.WriteLog("AppLifeCycleRetryJob", new Dictionary<string, object> { { "ProductId", App.ProductId } });
			ULS.SendTraceTag(2884426u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppInstance: Retrying jobs for app instance '{0}' with productId '{1}' on sitesubscription '{2}' site '{3}' web '{4}' jobId '{5}' operation '{6}'", Id, App.ProductId, guid, SiteId, WebId, item.Id, item.Operation.ToString());
			IEnumerable<SPAppTask> tasks = item.GetTasks();
			foreach (SPAppTask item2 in tasks)
			{
				item2.Retry();
			}
		}
		SPApp.ScheduleTimerJob(sPSite.ContentDatabase.Id);
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonJavaScript)]
	public static string RetrieveAppDatabaseConnectionString()
	{
		SPAppRequestContext current = SPAppRequestContext.Current;
		SPContext spContext = SPContext.Current;
		if (current == null || string.IsNullOrWhiteSpace(current.AppIdentifier) || spContext == null || spContext.Site == null)
		{
			ULS.SendTraceTag(2488204u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Unauthorized call to RetrieveAppDatabaseConnectionString. AppContext == null: {0}, SPContext == null: {1}, AppContext.Identifier == null: {2}, SpContext.Site == null: {3}", current == null, spContext == null, current == null || string.IsNullOrWhiteSpace(current.AppIdentifier), spContext == null || spContext.Site == null);
			throw new UnauthorizedAccessException();
		}
		IList<Tuple<Guid, string, Guid, string>> entries = SprocWrappers.GetAppDatabaseMetadata(spContext.Site.SqlSession, current.AppIdentifier, spContext.Site.ID, 0);
		string connectionString = null;
		if (entries.Count != 0)
		{
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				connectionString = SPDatabaseDeploymentGroup.GetConnectionStringForApp(entries[0].Item4, spContext.Site.ID, entries[0].Item2, entries[0].Item3);
			});
		}
		return connectionString;
	}

	[ClientCallable]
	internal static SPAppIcon GetAppIcon(SPWeb hostWeb, Guid appinstanceId, byte[] packageFingerprint)
	{
		bool isTenantApp = false;
		return SPAppCatalog.GetAppInstanceIcon(hostWeb, appinstanceId, isTenantApp, packageFingerprint);
	}

	public void UpdateAppDatabaseMetadata(Guid databaseServerId, string databaseName, string secureStoreId)
	{
		using SPSite sPSite = new SPSite(siteId);
		using SPWeb sPWeb = sPSite.OpenWeb(WebId);
		if (sPWeb.Exists)
		{
			ULS.SendTraceTag(8397517u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Updating Application Metadata. New Server Id:{0}, new database name:{1}, new secureStoreId:{2}", databaseServerId, databaseName, secureStoreId);
			App.RegisterAppDatabaseMetadata(this, sPWeb, databaseServerId, databaseName, secureStoreId, siteId);
		}
	}
}
