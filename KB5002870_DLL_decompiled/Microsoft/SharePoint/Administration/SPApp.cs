using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Administration.AppDeployment;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Packaging;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[ClientCallableType(Name = "App", ServerTypeId = "{7b3e0c67-45c1-423c-af60-240bd774adc0}", FactoryType = typeof(SPObjectFactory), ObjectIdentityPropertyName = "CanonicalId", ScriptClientNamespace = "SP", ManagedClientNamespace = "Microsoft.SharePoint.Client")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPApp
{
	private delegate SPApp GetRelevantAppFromAppInstance(SPAppInstance instance);

	private delegate bool HasOperationAlreadyBegun(SPAppInstance instance);

	private delegate void OnDownloadCompletion(SPAppInstance instance, SPApp app);

	private class DownloadCompletionCallbackState
	{
		public Guid InstanceId { get; private set; }

		public Guid SiteId { get; private set; }

		public GetRelevantAppFromAppInstance GetRelevantAppFromAppInstance { get; private set; }

		public HasOperationAlreadyBegun HasOperationAlreadyBegun { get; private set; }

		public OnDownloadCompletion OnDownloadCompletion { get; private set; }

		public SPDiagnosticsState CurrentState { get; private set; }

		public DownloadCompletionCallbackState(Guid instanceId, Guid siteId, GetRelevantAppFromAppInstance getRelevantAppFromAppInstance, HasOperationAlreadyBegun hasOperationAlreadyBegun, OnDownloadCompletion onDownloadCompletion, SPDiagnosticsState currentState)
		{
			InstanceId = instanceId;
			SiteId = siteId;
			GetRelevantAppFromAppInstance = getRelevantAppFromAppInstance;
			HasOperationAlreadyBegun = hasOperationAlreadyBegun;
			OnDownloadCompletion = onDownloadCompletion;
			CurrentState = currentState;
		}
	}

	private class AppPackageInfo
	{
		private Version version;

		private string title;

		private string titleToken;

		private Guid productId;

		private IEnumerable<AppResourceEntry> resourceEntries;

		internal Version Version => version;

		internal string Title => title;

		internal string TitleToken => titleToken;

		internal Guid ProductId => productId;

		internal IEnumerable<AppResourceEntry> ResourceEntries => resourceEntries;

		public AppPackageInfo(Version version, string title, string titleToken, Guid productId, IEnumerable<AppResourceEntry> resourceEntries)
		{
			this.version = version;
			this.title = title;
			this.titleToken = titleToken;
			this.productId = productId;
			this.resourceEntries = resourceEntries;
		}
	}

	private class AppDownloadContext
	{
		private Stream downloadStream;

		private SPAppInstance appInstance;

		private long expectedSize;

		private SPApp app;

		private SPDiagnosticsState currentState;

		internal Stream DownloadStream => downloadStream;

		internal SPAppInstance AppInstance => appInstance;

		internal long ExpectedSize => expectedSize;

		internal SPApp App => app;

		internal SPDiagnosticsState CurrentState => currentState;

		public AppDownloadContext(Stream downloadStream, SPAppInstance appInstance, long expectedSize, SPApp app, SPDiagnosticsState currentState)
		{
			this.downloadStream = downloadStream;
			this.appInstance = appInstance;
			this.expectedSize = expectedSize;
			this.app = app;
			this.currentState = currentState;
		}
	}

	private delegate Stream ReadPackage();

	internal const int FingerprintLength = 64;

	internal const string AppFileName = "app.spapp";

	internal const string SignedAppFileName = "app.cab";

	private byte[] fingerprint;

	private Guid siteId;

	private Guid productId;

	private Version version;

	private string assetId;

	private string contentMarket;

	private bool updateAvailable;

	private SPAppSourceState sourceState;

	private bool downloadInvalidated;

	private bool downloadComplete;

	private double downloadProgress;

	private Guid sourceInfoId;

	private string tempIconUrl;

	private SPAppSource source;

	private DateTime lastDownloadProgressUpdateUtc;

	internal static TimeSpan DownloadCompletionCallbackTimeout = new TimeSpan(0, 5, 0);

	internal static int DownloadCompletionSleepTime = 5000;

	internal Guid SiteId => siteId;

	internal Guid SourceInfoId => sourceInfoId;

	internal bool IsDownloadInvalidated => downloadInvalidated;

	internal bool IsDownloadComplete => downloadComplete;

	internal double DownloadProgress => downloadProgress;

	[ClientCallableProperty]
	public string AssetId => assetId;

	[ClientCallableProperty]
	public string ContentMarket => contentMarket;

	[ClientCallableProperty]
	public string VersionString => version.ToString();

	internal Version Version => version;

	internal bool IsUpdateAvailable => updateAvailable;

	public SPAppSourceState SourceState => sourceState;

	public Guid ProductId => productId;

	internal string CanonicalId => SPObjectFactory.GetAppCanonicalId(SourceInfoId, SiteId);

	public Uri DefaultImageUrl
	{
		get
		{
			if (!string.IsNullOrEmpty(IconFallbackUrlAbsolute))
			{
				return new Uri(IconFallbackUrlAbsolute, UriKind.RelativeOrAbsolute);
			}
			return null;
		}
	}

	internal string IconFallbackUrlAbsolute
	{
		get
		{
			if (tempIconUrl != null)
			{
				return tempIconUrl;
			}
			return null;
		}
	}

	public SPAppSource Source => source;

	internal DateTime LastDownloadProgressUpdateUtc => lastDownloadProgressUpdateUtc;

	internal SPApp(byte[] fingerprint, Guid siteId, Guid productId, Version version, string assetId, string contentMarket, bool updateAvailable, SPAppSourceState sourceState, bool downloadInvalidated, bool downloadComplete, double downloadProgress, Guid sourceInfoId, string tempIconUrl, SPAppSource source, DateTime lastDownloadProgressUpdateUtc)
	{
		this.fingerprint = fingerprint;
		this.siteId = siteId;
		this.productId = productId;
		this.version = version;
		this.assetId = assetId;
		this.contentMarket = contentMarket;
		this.updateAvailable = updateAvailable;
		this.sourceState = sourceState;
		this.downloadInvalidated = downloadInvalidated;
		this.downloadComplete = downloadComplete;
		this.downloadProgress = downloadProgress;
		this.sourceInfoId = sourceInfoId;
		this.tempIconUrl = tempIconUrl;
		this.source = source;
		this.lastDownloadProgressUpdateUtc = lastDownloadProgressUpdateUtc;
	}

	private static void DemandSiteIsAppEnabled(SPSite site)
	{
		if (site.CompatibilityLevel < 15)
		{
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_NoAppsInPreFifteenSites"));
		}
	}

	internal static SPApp CreateAppUsingPackageMetadata(Stream appStream, SPWeb web, SPAppSource source, bool isCabStream, string assetId, string contentMarket)
	{
		return CreateAppUsingPackageMetadata(appStream, web, source, isCabStream, assetId, contentMarket, throwIfClientSolution: false);
	}

	internal static SPApp CreateAppUsingPackageMetadata(Stream appStream, SPWeb web, SPAppSource source, bool isCabStream, string assetId, string contentMarket, bool throwIfClientSolution)
	{
		SPAppAdministrationSecurityContext.DemandInstallRights(web);
		SPSite site = web.Site;
		DemandSiteIsAppEnabled(site);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPApp: CreateAppUsingPackageMetadata")))
		{
			try
			{
				SqlSession sqlSession = site.SqlSession;
				TemporaryDirectory temporaryDirectory = SPAppFileSystemUtility.ElevateToCreateAndEnsureTemporaryDirectory();
				try
				{
					string text = null;
					string text2 = null;
					byte[] array2;
					if (isCabStream)
					{
						text = Path.Combine(temporaryDirectory.FullPath, "app.cab");
						ULS.SendTraceTag(1712349u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPApp: CreateAppUsingPackageMetadata: isCabStream is true. Treating the stream as a CAB.");
						MonitoredStreamToDisk(appStream, text, 104857600L);
						appStream = null;
						ULS.SendTraceTag(1712350u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPApp: CreateAppUsingPackageMetadata: Finished streaming package to disk at location '{0}'.", text);
						string text3 = Path.Combine(temporaryDirectory.FullPath, "cab");
						SPAppFileSystemUtility.ElevateToExtractCab(text, text3);
						string[] array = SPAppFileSystemUtility.ElevateToGetFilesInDirectory(text3);
						if (array.Count() != 1)
						{
							ULS.SendTraceTag(1712351u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "SPApp: CreateAppUsingPackageMetadata: The package '{0}' contained more than one file.", text);
							throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_SignedPackageWrongNumberOfFiles", 1, array.Count()), "appStream");
						}
						text2 = array.First();
						array2 = GetFingerprint(text2);
					}
					else
					{
						ULS.SendTraceTag(1712352u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPApp: CreateAppUsingPackageMetadata: isCabStream is false. Treating the stream as a ZIP.");
						text = Path.Combine(temporaryDirectory.FullPath, "app.spapp");
						text2 = text;
						array2 = MonitoredStreamToDiskAndFingerprint(appStream, text2);
					}
					DeleteAppIfExistsAndIsInvalidated(array2, site);
					if (!SprocWrappers.AppWithFingerprintExists(sqlSession, array2, site.ID))
					{
						return CreateAppAndCommitPackage(sqlSession, array2, text2, site.ID, assetId, contentMarket, source, throwIfClientSolution);
					}
					string text4 = null;
					return SprocWrappers.GetAppAndEnsureSource(sqlSession, site.ID, array2, source, assetId, contentMarket, text4);
				}
				finally
				{
					SPAppFileSystemUtility.ElevateToDisposeTempDir(temporaryDirectory);
				}
			}
			finally
			{
				appStream?.Dispose();
			}
		}
	}

	private static AppPackageInfo GetAppPackageInfo(SPAppPackage appPackage)
	{
		SPAppManifest appManifest = appPackage.AppManifest;
		return new AppPackageInfo(appManifest.Version, appManifest.Title, appManifest.TitleToken, appManifest.ProductID, appManifest.GetResourceEntries());
	}

	private static void DeleteAppIfExistsAndIsInvalidated(byte[] fingerprint, SPSite site)
	{
		SprocWrappers.DeleteAppIfExistsAndIsInvalidated(site.SqlSession, fingerprint, site.ID);
	}

	internal static SPAppInstance AsyncLoadAndInstall(byte[] fingerprint, Stream appStream, SPWeb web, Guid productId, Version version, string title, long expectedSize, SPAppSource source, string contentMarket, string marketAssetId, string tempIconUrl, string oauthAppId, CultureInfo installationCulture)
	{
		using (new SPMonitoredScope("SPApp: AsyncLoadAndInstall"))
		{
			ValidateParametersAndConfigureAppStub(fingerprint, appStream, web, productId, version, title, source, contentMarket, marketAssetId, tempIconUrl, oauthAppId, out var app, out var appNeedsDownload);
			Guid appInstanceId = app.CreateAppInstance(web, installationCulture);
			SPAppInstance appInstance = SPAppCatalog.GetAppInstance(web, appInstanceId);
			appInstance.SetOAuthAppId(web, oauthAppId);
			if (appNeedsDownload)
			{
				ULS.SendTraceTag(2173059u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPApp: AsyncLoadAndInstall: Queuing async download and install for app instance '{0}'.", appInstance.Id);
				AppDownloadContext state = new AppDownloadContext(appStream, appInstance, expectedSize, app, SPDiagnosticsState.Current);
				SPThreadPool.QueueUserWorkItemWithCurrentContext(LoadAndInstallCallback, state, web.CurrentUser.UserToken);
			}
			else
			{
				ULS.SendTraceTag(2173061u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPApp: AsyncLoadAndInstall: Not queuing async download and install for app instance '{0}'.", appInstance.Id);
				using (appStream)
				{
				}
				if (app.IsDownloadComplete)
				{
					ULS.SendTraceTag(2449442u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Download is complete; beginning install");
					appInstance.Install();
				}
				else
				{
					ULS.SendTraceTag(2449443u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Waiting for another client's download to finish before beginning install");
					DownloadCompletionCallbackState state2 = new DownloadCompletionCallbackState(appInstance.Id, web.Site.ID, GetRelevantAppFromAppInstanceForInstall, HasInstallOperationAlreadyBegun, OnDownloadCompletionInstall, SPDiagnosticsState.Current);
					SPThreadPool.QueueUserWorkItemWithImpersonation(DownloadCompletionCallback, state2);
				}
			}
			return appInstance;
		}
	}

	private static SPApp GetRelevantAppFromAppInstanceForInstall(SPAppInstance instance)
	{
		ULS.SendTraceTag(2449473u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "GetRelevantAppFromAppInstanceForInstall");
		return instance.App;
	}

	private static SPApp GetRelevantAppFromAppInstanceForUpgrade(SPAppInstance instance)
	{
		ULS.SendTraceTag(2449475u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "GetRelevantAppFromAppInstanceForUpgrade");
		return instance.AsyncDownloadApp;
	}

	private static bool HasInstallOperationAlreadyBegun(SPAppInstance instance)
	{
		ULS.SendTraceTag(2449477u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "HasInstallOperationAlreadyBegun");
		if (instance.LastJobOperation == SPAppJobOperation.InvalidOperation)
		{
			return false;
		}
		return true;
	}

	private static bool HasUpgradeOperationAlreadyBegun(SPAppInstance instance)
	{
		ULS.SendTraceTag(2449479u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "HasUpgradeOperationAlreadyBegun");
		if (instance.Status == SPAppInstanceStatus.Installed)
		{
			return false;
		}
		return true;
	}

	private static void OnDownloadCompletionInstall(SPAppInstance instance, SPApp app)
	{
		ULS.SendTraceTag(2449482u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "OnDownloadCompletionInstall");
		instance.Install();
	}

	private static void OnDownloadCompletionUpgrade(SPAppInstance instance, SPApp app)
	{
		ULS.SendTraceTag(2449485u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "OnDownloadCompletionUpgrade");
		instance.Upgrade(app);
	}

	private static void DownloadCompletionCallback(object state)
	{
		ULS.SendTraceTag(2449493u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "DownloadCompletionCallback");
		DownloadCompletionCallbackState downloadCompletionCallbackState = (DownloadCompletionCallbackState)state;
		Guid instanceId = downloadCompletionCallbackState.InstanceId;
		Guid guid = downloadCompletionCallbackState.SiteId;
		GetRelevantAppFromAppInstance getRelevantAppFromAppInstance = downloadCompletionCallbackState.GetRelevantAppFromAppInstance;
		HasOperationAlreadyBegun hasOperationAlreadyBegun = downloadCompletionCallbackState.HasOperationAlreadyBegun;
		OnDownloadCompletion onDownloadCompletion = downloadCompletionCallbackState.OnDownloadCompletion;
		using (new SPAsyncThreadDiagnosticsContext(downloadCompletionCallbackState.CurrentState))
		{
			try
			{
				OperateOnCompletedDownload(guid, instanceId, waitForDownloadCompletion: true, hasOperationAlreadyBegun, getRelevantAppFromAppInstance, onDownloadCompletion);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2449494u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPApp: DownloadCompletionCallback: Catching exception to prevent process crash for instanceId {0} on siteId {1}: '{2}'.", instanceId, guid, ex.ToString());
			}
			finally
			{
				ULS.SendTraceTag(2449495u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "DownloadCompletionCallback: exiting callback");
			}
		}
	}

	private static void OperateOnCompletedDownload(Guid siteId, Guid instanceId, bool waitForDownloadCompletion, HasOperationAlreadyBegun hasOperationAlreadyBegun, GetRelevantAppFromAppInstance getRelevantAppFromAppInstance, OnDownloadCompletion onDownloadCompletion)
	{
		DateTime utcNow = DateTime.UtcNow;
		using SPSite sPSite = new SPSite(siteId);
		SPAppInstance instance;
		SPApp sPApp;
		do
		{
			if (waitForDownloadCompletion)
			{
				ULS.SendTraceTag(2449496u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "DownloadCompletionCallback beginning sleep");
				Thread.Sleep(DownloadCompletionSleepTime);
				ULS.SendTraceTag(2449497u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "DownloadCompletionCallback sleep over");
				if (DateTime.UtcNow.Subtract(utcNow) > DownloadCompletionCallbackTimeout)
				{
					ULS.SendTraceTag(2449498u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "DownloadCompletionCallback expired due to timeout");
					return;
				}
			}
			if (!SprocWrappers.TryGetAppInstanceBySiteAndAppInstanceId(sPSite.SqlSession, siteId, instanceId, 0, out instance))
			{
				ULS.SendTraceTag(2449499u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "DownloadCompletionCallback: the instance no longer exists");
				return;
			}
			if (hasOperationAlreadyBegun(instance))
			{
				ULS.SendTraceTag(2449500u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "DownloadCompletionCallback: an operation has already begun");
				return;
			}
			sPApp = getRelevantAppFromAppInstance(instance);
			if (sPApp.IsDownloadInvalidated)
			{
				ULS.SendTraceTag(2449501u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "DownloadCompletionCallback: the app is invalidated");
				return;
			}
		}
		while (waitForDownloadCompletion && !sPApp.IsDownloadComplete);
		ULS.SendTraceTag(2449503u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "DownloadCompletionCallback: the download is complete");
		onDownloadCompletion(instance, sPApp);
		ULS.SendTraceTag(2449504u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "DownloadCompletionCallback: finished the on-completion action");
	}

	private static void ValidateParametersAndConfigureAppStub(byte[] fingerprint, Stream appStream, SPWeb web, Guid productId, Version version, string title, SPAppSource source, string contentMarket, string marketAssetId, string tempIconUrl, string oauthAppId, out SPApp app, out bool appNeedsDownload)
	{
		SPAppAdministrationSecurityContext.DemandInstallRights(web);
		SPSite site = web.Site;
		DemandSiteIsAppEnabled(site);
		DeleteAppIfExistsAndIsInvalidated(fingerprint, site);
		SqlSession sqlSession = site.SqlSession;
		appNeedsDownload = !SprocWrappers.AppWithFingerprintExists(sqlSession, fingerprint, site.ID);
		if (appNeedsDownload)
		{
			app = SprocWrappers.CreateApp(sqlSession, fingerprint, site.ID, productId, version, title, contentMarket, marketAssetId, source, tempIconUrl);
		}
		else
		{
			app = SprocWrappers.GetAppAndEnsureSource(sqlSession, site.ID, fingerprint, source, marketAssetId, contentMarket, tempIconUrl);
		}
	}

	internal static void AsyncLoadAndUpgrade(Guid appInstanceId, byte[] fingerprint, Stream appStream, SPWeb web, Guid productId, Version version, string title, long expectedSize, SPAppSource source, string contentMarket, string marketAssetId, string tempIconUrl, string oauthAppId)
	{
		using (new SPMonitoredScope("SPApp: AsyncLoadAndUpgrade"))
		{
			ValidateParametersAndConfigureAppStub(fingerprint, appStream, web, productId, version, title, source, contentMarket, marketAssetId, tempIconUrl, oauthAppId, out var app, out var appNeedsDownload);
			SPAppInstance appInstance = SPAppCatalog.GetAppInstance(web, appInstanceId);
			if (appNeedsDownload)
			{
				appInstance.SetAsyncDownloadApp(web.Site, app);
				ULS.SendTraceTag(2427043u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPApp: AsyncLoadAndUpgrade: Queuing async download and upgrade for app instance '{0}'.", appInstance.Id);
				AppDownloadContext state = new AppDownloadContext(appStream, appInstance, expectedSize, app, SPDiagnosticsState.Current);
				SPThreadPool.QueueUserWorkItemWithCurrentContext(LoadAndUpgradeCallback, state, web.CurrentUser.UserToken);
				return;
			}
			ULS.SendTraceTag(2427073u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPApp: AsyncLoadAndUpgrade: Not queuing async download and upgrade for app instance '{0}'.", appInstance.Id);
			using (appStream)
			{
			}
			if (app.IsDownloadComplete)
			{
				ULS.SendTraceTag(2449505u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "download is complete; beginning upgrade");
				appInstance.Upgrade(app);
				return;
			}
			appInstance.SetAsyncDownloadApp(web.Site, app);
			ULS.SendTraceTag(2449506u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Waiting for another client's download to finish before beginning upgrade");
			DownloadCompletionCallbackState state2 = new DownloadCompletionCallbackState(appInstance.Id, web.Site.ID, GetRelevantAppFromAppInstanceForUpgrade, HasUpgradeOperationAlreadyBegun, OnDownloadCompletionUpgrade, SPDiagnosticsState.Current);
			SPThreadPool.QueueUserWorkItemWithImpersonation(DownloadCompletionCallback, state2);
		}
	}

	private static byte[] MonitoredStreamToDiskAndFingerprint(Stream sourceStream, string filePath)
	{
		using FileStream destination = SPAppFileSystemUtility.ElevateToCreateFile(filePath);
		using HashAlgorithm hashAlgorithm = new SHA512Managed();
		ULS.SendTraceTag(787347u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Wrapping stream with maximum size of {0} bytes.", 104857600);
		Stream stream = new SPAppStreamMonitoringWrapper(sourceStream, 104857600L);
		using (CryptoStream cryptoStream = new CryptoStream(stream, hashAlgorithm, CryptoStreamMode.Read))
		{
			cryptoStream.CopyTo(destination);
		}
		return hashAlgorithm.Hash;
	}

	private static void MonitoredStreamToDiskWithReporting(Stream sourceStream, string filePath, long expectedSize, SPApp reportApp, SqlSession reportSession)
	{
		using FileStream destination = SPAppFileSystemUtility.ElevateToCreateFile(filePath);
		ULS.SendTraceTag(1410594u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPApp: MonitoredStreamToDiskWithReporting: Wrapping stream with maximum size of {0} bytes.", 104857600);
		using Stream stream = new SPAppStreamMonitoringWrapper(sourceStream, 104857600L, expectedSize, reportApp, reportSession);
		stream.CopyTo(destination);
	}

	private static void MonitoredStreamToDisk(Stream sourceStream, string filePath, long maxAllowedStreamLength)
	{
		using FileStream destination = SPAppFileSystemUtility.ElevateToCreateFile(filePath);
		ULS.SendTraceTag(1712353u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPApp: MonitoredStreamToDisk: Wrapping stream with maximum size of {0} bytes.", maxAllowedStreamLength);
		using Stream stream = new SPAppStreamMonitoringWrapper(sourceStream, maxAllowedStreamLength);
		stream.CopyTo(destination);
	}

	internal static byte[] GetFingerprint(string filePath)
	{
		using FileStream inputStream = SPAppFileSystemUtility.ElevateToReadStream(filePath);
		using HashAlgorithm hashAlgorithm = new SHA512Managed();
		return hashAlgorithm.ComputeHash(inputStream);
	}

	private static void LoadAndUpgradeCallback(object state)
	{
		AppDownloadContext appDownloadContext = (AppDownloadContext)state;
		using (new SPAsyncThreadDiagnosticsContext(appDownloadContext.CurrentState))
		{
			DownloadApp(appDownloadContext, HasUpgradeOperationAlreadyBegun, GetRelevantAppFromAppInstanceForUpgrade, OnDownloadCompletionUpgrade);
		}
	}

	private static void LoadAndInstallCallback(object state)
	{
		AppDownloadContext appDownloadContext = (AppDownloadContext)state;
		using (new SPAsyncThreadDiagnosticsContext(appDownloadContext.CurrentState))
		{
			DownloadApp(appDownloadContext, HasInstallOperationAlreadyBegun, GetRelevantAppFromAppInstanceForInstall, OnDownloadCompletionInstall);
		}
	}

	private static void DownloadApp(AppDownloadContext downloadInfo, HasOperationAlreadyBegun hasOperationAlreadyBegun, GetRelevantAppFromAppInstance getRelevantAppFromAppInstance, OnDownloadCompletion onDownloadCompletion)
	{
		SPAppInstance appInstance = downloadInfo.AppInstance;
		Stream stream = downloadInfo.DownloadStream;
		long expectedSize = downloadInfo.ExpectedSize;
		Guid webId = appInstance.WebId;
		SPApp app = downloadInfo.App;
		Guid guid = appInstance.SiteId;
		try
		{
			using SPSite sPSite = new SPSite(guid);
			try
			{
				using (sPSite.OpenWeb(webId))
				{
					using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPApp: LoadAndInstallCallback - SiteId '{0}'", new object[1] { guid })))
					{
						TemporaryDirectory temporaryDirectory = SPAppFileSystemUtility.ElevateToCreateAndEnsureTemporaryDirectory();
						try
						{
							ULS.SendTraceTag(1372376u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Ready to read app stream.");
							string text = Path.Combine(temporaryDirectory.FullPath, "app.spapp");
							ULS.SendTraceTag(2152328u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPApp: DownloadApp: Downloading the app cab to '{0}'.", text);
							MonitoredStreamToDiskWithReporting(stream, text, expectedSize, app, sPSite.SqlSession);
							stream = null;
							if (SPAppSignatureVerification.IsAppPackageSignatureVerificationEnabled())
							{
								ULS.SendTraceTag(1410595u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPApp: DownloadApp: Package signature verification is enabled. Checking the signature.");
								if (!SPAppSignatureVerification.IsAppPackageSignatureValid(text))
								{
									ULS.SendTraceTag(1410624u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "SPApp: DownloadApp: The package '{0}' failed signature validation.", text);
									throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_InvalidAppPackageSignature"));
								}
								ULS.SendTraceTag(1410625u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPApp: DownloadApp: The package '{0}' passed signature validation.", text);
							}
							else
							{
								ULS.SendTraceTag(2152329u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPApp: DownloadApp: Package signature verification is disabled. Skipping signature validation.");
							}
							string text2 = Path.Combine(temporaryDirectory.FullPath, "cab");
							SPAppFileSystemUtility.ElevateToExtractCab(text, text2);
							string[] array = SPAppFileSystemUtility.ElevateToGetFilesInDirectory(text2);
							if (array.Count() != 1)
							{
								ULS.SendTraceTag(1410626u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "SPApp: DownloadApp: The package '{0}' contained more than one file.", text);
								throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_SignedPackageWrongNumberOfFiles", 1, array.Count()));
							}
							string uncabbedAppFilePath = array.First();
							ValidateAndCommitPackage(sPSite, app, uncabbedAppFilePath);
						}
						finally
						{
							SPAppFileSystemUtility.ElevateToDisposeTempDir(temporaryDirectory);
						}
					}
				}
				OperateOnCompletedDownload(sPSite.ID, appInstance.Id, waitForDownloadCompletion: false, hasOperationAlreadyBegun, getRelevantAppFromAppInstance, onDownloadCompletion);
			}
			catch (Exception ex)
			{
				try
				{
					ULS.SendTraceTag(1372377u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Exception while downloading asynchronously: {0}", ex.ToString());
					SprocWrappers.InvalidatePackage(sPSite.SqlSession, app.GetFingerprint(), sPSite.ID);
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(1372378u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Exception while handling async download exception: {0}", ex2.ToString());
				}
			}
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(2427077u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Exception while opening site to download asynchronously: {0}", ex3.ToString());
		}
		finally
		{
			stream?.Dispose();
		}
	}

	private static void ValidateAndCommitPackage(SPSite site, SPApp app, string uncabbedAppFilePath)
	{
		byte[] array = app.GetFingerprint();
		byte[] array2 = GetFingerprint(uncabbedAppFilePath);
		for (int i = 0; i < 64; i++)
		{
			if (array2[i] != array[i])
			{
				ULS.SendTraceTag(4814082u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "ValidateAndCommitPackage: Calculated fingerprint does not match app fingerprint.  Expected fingerprint: {0}  Calculated fingerprint: {1}", Convert.ToBase64String(array), Convert.ToBase64String(array2));
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_BadFingerprint"));
			}
		}
		using Stream stream = SPAppFileSystemUtility.ElevateToReadStream(uncabbedAppFilePath);
		using SPAppPackage sPAppPackage = (SPAppPackage)SPPackageFactory.CreatePackage(stream);
		AppPackageInfo appPackageInfo = GetAppPackageInfo(sPAppPackage);
		if (!app.Version.Equals(appPackageInfo.Version))
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_BadVersion"));
		}
		if (!app.ProductId.Equals(appPackageInfo.ProductId))
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_BadProductId"));
		}
		using Stream appManifestStream = sPAppPackage.AppManifest.GetStream();
		using FileStream appData = SPAppFileSystemUtility.ElevateToReadStream(uncabbedAppFilePath);
		SprocWrappers.CommitAppResources(site.SqlSession, site.ID, array, appPackageInfo.ResourceEntries);
		SprocWrappers.CommitPackage(site.SqlSession, array, appData, site.ID, appPackageInfo.Title, appPackageInfo.TitleToken, appManifestStream);
	}

	private static SPApp CreateAppAndCommitPackage(SqlSession session, byte[] fingerprint, string path, Guid siteId, string assetId, string contentMarket, SPAppSource source, bool throwIfClientSolution)
	{
		using Stream stream = SPAppFileSystemUtility.ElevateToReadStream(path);
		using SPAppPackage sPAppPackage = (SPAppPackage)SPPackageFactory.CreatePackage(stream);
		if (throwIfClientSolution && sPAppPackage.AppManifest.IsClientSideSolution)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "ClientSideSolutionsCannotBeUsed"));
		}
		AppPackageInfo appPackageInfo = GetAppPackageInfo(sPAppPackage);
		using Stream appManifestStream = sPAppPackage.AppManifest.GetStream();
		using FileStream appData = SPAppFileSystemUtility.ElevateToReadStream(path);
		string text = null;
		SPApp sPApp = SprocWrappers.CreateApp(session, fingerprint, siteId, appPackageInfo.ProductId, appPackageInfo.Version, appPackageInfo.Title, contentMarket, assetId, source, text);
		SprocWrappers.CommitPackage(session, fingerprint, appData, siteId, appPackageInfo.Title, appPackageInfo.TitleToken, appManifestStream);
		SprocWrappers.CommitAppResources(session, siteId, fingerprint, appPackageInfo.ResourceEntries);
		return SprocWrappers.GetAppBySourceInfoId(session, siteId, sPApp.SourceInfoId);
	}

	internal byte[] GetFingerprint()
	{
		return (byte[])fingerprint.Clone();
	}

	internal Guid Install(SPAppInstance instance, SPWeb web, string oauthAppId, bool alwaysOverwrite)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		return Install(instance, web, oauthAppId, alwaysOverwrite, isUninstall: false);
	}

	public Guid CreateAppInstance(SPWeb web)
	{
		return CreateAppInstance(web, CultureInfo.InvariantCulture);
	}

	public Guid CreateAppInstance(SPWeb web, CultureInfo installationLocale)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (!web.Exists)
		{
			throw new ArgumentException("The specified web does not exist.");
		}
		if (installationLocale == null)
		{
			throw new ArgumentNullException("installationLocale");
		}
		SPSite site = web.Site;
		if (site.ID != siteId)
		{
			throw new ArgumentException("The specified URL is not in the same Site Collection as this App");
		}
		SPAppAdministrationSecurityContext.DemandInstallRights(web);
		if (web.IsAppWeb)
		{
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_NoAppsInsideApps"));
		}
		SPSiteSubscription siteSubscription = site.SiteSubscription;
		Guid siteSubscriptionId = Guid.Empty;
		if (siteSubscription != null)
		{
			siteSubscriptionId = siteSubscription.Id.Id;
		}
		SPUser currentUser = web.CurrentUser;
		if (currentUser == null)
		{
			Exception ex = new ArgumentException("web.CurrentUser is null.");
			ULS.SendExceptionTag(3213390u, ULSCat.msoulscat_WSS_AppDeployment, ex);
			throw ex;
		}
		SPAppAdministrationSecurityContext.ThrowIfSystemAccountIsNotAllowedAppOperations(currentUser);
		if (installationLocale.LCID != CultureInfo.InvariantCulture.LCID)
		{
			SPAppInstallationLocaleSettings sPAppInstallationLocaleSettings = new SPAppInstallationLocaleSettings(installationLocale.LCID);
			if (!sPAppInstallationLocaleSettings.IsInstalled(web))
			{
				throw new SPException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_NoLanguagePackSupportsAppInstallationLocale"), new object[1] { installationLocale.Name }));
			}
		}
		return SprocWrappers.CreateAppInstance(site.SqlSession, fingerprint, web.ID, site.ID, siteSubscriptionId, SourceInfoId, currentUser, installationLocale.LCID, productId, version);
	}

	internal Guid Uninstall(SPAppInstance instance, SPWeb web)
	{
		return Install(instance, web, null, alwaysOverwrite: false, isUninstall: true);
	}

	internal Guid Recycle(SPAppInstance instance, SPWeb web)
	{
		SPAppAdministrationSecurityContext.DemandInstallRights(web);
		SPGraph<SPAppDeploymentGroup> deploymentGroups = GetDeploymentGroups(web.Site.SqlSession, siteId, instance.Id);
		SPAppTaskTree sPAppTaskTree = new SPAppRecycleTaskTree(deploymentGroups);
		SPAppJobOperation operation = SPAppJobOperation.Recycle;
		Guid guid = RegisterTasksAndDependencies(web.Site.SqlSession, sPAppTaskTree.GetTasks(), sPAppTaskTree.GetDependencies(), siteId, instance.Id, operation, web.CurrentUser);
		CommitJob(web.Site.SqlSession, guid, siteId, web.Site.ContentDatabase.Id, SPAppJobOperation.Recycle, instance);
		return guid;
	}

	internal Guid RestoreFromRecycleBin(SPAppInstance instance, SPWeb web)
	{
		SPAppAdministrationSecurityContext.DemandInstallRights(web);
		IList<SPAppInstance> appInstancesByProductId = SPAppCatalog.GetAppInstancesByProductId(web, ProductId);
		foreach (SPAppInstance item in appInstancesByProductId)
		{
			if (item.Status != SPAppInstanceStatus.Recycled)
			{
				throw new SPException(SPResource.GetString("RecycleBinAppRestoreConflict", instance.Title), -2147024713);
			}
		}
		SPGraph<SPAppDeploymentGroup> deploymentGroups = GetDeploymentGroups(web.Site.SqlSession, siteId, instance.Id);
		SPAppTaskTree sPAppTaskTree = new SPAppRestoreFromRecycleBinTaskTree(deploymentGroups);
		SPAppJobOperation operation = SPAppJobOperation.RestoreFromRecycleBin;
		Guid guid = RegisterTasksAndDependencies(web.Site.SqlSession, sPAppTaskTree.GetTasks(), sPAppTaskTree.GetDependencies(), siteId, instance.Id, operation, web.CurrentUser);
		CommitJob(web.Site.SqlSession, guid, siteId, web.Site.ContentDatabase.Id, SPAppJobOperation.RestoreFromRecycleBin, instance);
		return guid;
	}

	private static SPGraph<SPAppDeploymentGroup> GetDeploymentGroups(ReadPackage readPackage)
	{
		Stream stream = null;
		try
		{
			stream = readPackage();
			using SPAppPackage sPAppPackage = (SPAppPackage)SPPackageFactory.CreatePackage(stream);
			stream = null;
			sPAppPackage.CalculateDeploymentGroupFingerprints();
			return GetDeploymentGroupsFromPackage(sPAppPackage);
		}
		finally
		{
			stream?.Dispose();
		}
	}

	private static SPGraph<SPAppDeploymentGroup> GetDeploymentGroups(SqlSession session, Guid siteId, byte[] fingerprint)
	{
		return GetDeploymentGroups(() => SprocWrappers.ReadPackage(session, fingerprint, siteId));
	}

	private static SPGraph<SPAppDeploymentGroup> GetDeploymentGroups(SqlSession session, Guid siteId, Guid appInstanceId)
	{
		return GetDeploymentGroups(() => SprocWrappers.ReadPackageForAppInstance(session, appInstanceId, siteId));
	}

	internal Stream GetPackage()
	{
		using SPSite sPSite = new SPSite(siteId);
		SPAppAdministrationSecurityContext.DemandPackageManagementRights();
		SqlSession sqlSession = sPSite.SqlSession;
		return SprocWrappers.ReadPackage(sqlSession, fingerprint, siteId);
	}

	internal SPAppManifest GetAppManifest(SPWeb web)
	{
		SPAppAdministrationSecurityContext.DemandReadRights(web);
		return SPAppManifest.Create(SprocWrappers.ReadManifest(web.Site.SqlSession, fingerprint, siteId));
	}

	internal List<Uri> GetRemoteEndpoints(SPWeb web)
	{
		SPAppManifest appManifest = GetAppManifest(web);
		return appManifest.RemoteEndpoints;
	}

	internal static SPApp SideLoadPackage(Stream packageStream, SPSite site, SPAppSource source, string assetId, string contentMarket)
	{
		SPAppAdministrationSecurityContext.DemandPackageManagementRights();
		return CreateAppUsingPackageMetadata(packageStream, site.RootWeb, source, isCabStream: false, assetId, contentMarket, throwIfClientSolution: true);
	}

	private Guid Install(SPAppInstance instance, SPWeb web, string oauthAppId, bool alwaysOverwrite, bool isUninstall)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPAppInstall", TaggingUtilities.ReserveTag(19018976u), TaggingUtilities.ReserveTag(19018977u), TaggingUtilities.ReserveTag(19018978u), SPLogType.Diagnostic);
		if (alwaysOverwrite)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19018979u), "AlwaysOverwrite is not yet implemented");
			throw new InvalidOperationException("AlwaysOverwrite is not yet implemented");
		}
		if (IsDownloadInvalidated || !IsDownloadComplete)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19019008u), "The App package has not been downloaded.");
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_NotYetSuccessfullyDownloaded"));
		}
		if (!web.Exists)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19019009u), "The specified web does not exist.");
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_WebDoesNotExist"));
		}
		if (!isUninstall)
		{
			if (DarkDeploymentUtility.IsFeatureEnabledEx(ExpFeatureId.SPPPLATRemoveAppsFromRecycleBinWhenInstalling))
			{
				RemoveFromFirstRecycleBin(web, instance.App.ProductId, sPReliabilityMonitor);
				RemoveFromSecondRecycleBin(web, instance.App.ProductId, sPReliabilityMonitor);
			}
			SPAppManifest appManifest = GetAppManifest(web);
			if (instance.InstallationLocaleSettings.LocaleId != CultureInfo.InvariantCulture.LCID)
			{
				ULS.SendTraceTag(2470618u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "App Installation locale {0} was set before Install.", instance.InstallationLocaleSettings.LocaleId);
				if (appManifest.SupportedLanguages.Count > 0 && !instance.InstallationLocaleSettings.IsSupportedByApp(appManifest.SupportedLanguages))
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19019010u), "App Installation locale not present in app manifest.", new Dictionary<string, object> { 
					{
						"LocaleId",
						instance.InstallationLocaleSettings.LocaleId
					} });
					ULS.SendTraceTag(2470619u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "App Installation locale {0} not present in app manifest.", instance.InstallationLocaleSettings.LocaleId);
					throw new SPException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_AppInstallationLocaleNotSupported"), new object[1] { instance.InstallationLocaleSettings.CultureNameInvariant }));
				}
			}
			else
			{
				int lcid = SPAppInstallationLocaleSettings.CalculateEffectiveAppInstallationLocaleLcid(web, appManifest.SupportedLanguages);
				using (SPSite sPSite = new SPSite(siteId))
				{
					SprocWrappers.UpdateAppInstanceInstallationLocaleId(sPSite.SqlSession, lcid, SiteId, instance.Id);
				}
				instance = SPAppCatalog.GetAppInstance(web, instance.Id);
			}
			SPUserEngagement.WriteLog("AppInstallRequest", new Dictionary<string, object>
			{
				{
					"ProductId",
					instance.App.ProductId
				},
				{
					"Source",
					instance.App.Source
				}
			});
		}
		try
		{
			SPAppAdministrationSecurityContext.DemandInstallRights(web);
		}
		catch (UnauthorizedAccessException ex)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19019011u), ex);
			throw;
		}
		SqlSession sqlSession = web.Site.SqlSession;
		if (!isUninstall && string.IsNullOrEmpty(oauthAppId))
		{
			instance.EnsureOAuthAppId(web);
		}
		Guid result = InstallNoPermissionCheck(instance, isUninstall, web.Site.ID, sqlSession, web.Site.ContentDatabase.Id, web.CurrentUser, web);
		sPReliabilityMonitor.Success();
		return result;
	}

	private void RemoveFromFirstRecycleBin(SPWeb web, Guid productId, SPReliabilityMonitor monitor)
	{
		using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.ViewPages))
		{
			RemoveAllInstancesFromRecycleBin(web, productId, SPRecycleBinItemState.FirstStageRecycleBin, (SPWeb w, SPRecycleBinQuery q) => w.GetRecycleBinItems(q), delegate(SPWeb w, List<Guid> l)
			{
				w.RecycleBin.Delete(l.ToArray());
			}, monitor);
		}
	}

	private void RemoveFromSecondRecycleBin(SPWeb web, Guid productId, SPReliabilityMonitor monitor)
	{
		using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.ViewPages | SPBasePermissions.ManageWeb | SPBasePermissions.UseRemoteAPIs | SPBasePermissions.EnumeratePermissions))
		{
			RemoveAllInstancesFromRecycleBin(web, productId, SPRecycleBinItemState.SecondStageRecycleBin, GetSiteRecycleBinAsSystemAccount, DeleteSiteRecycleBinItems, monitor);
		}
	}

	private SPRecycleBinItemCollection GetSiteRecycleBinAsSystemAccount(SPWeb web, SPRecycleBinQuery query)
	{
		SPRecycleBinItemCollection items = null;
		SPSecurity.RunWithElevatedSiteAndWeb(web, delegate(SPSite s, SPWeb w)
		{
			items = s.GetRecycleBinItems(query);
		});
		return items;
	}

	private void DeleteSiteRecycleBinItems(SPWeb web, List<Guid> items)
	{
		using (new SPSecurity.SuppressFarmAdminCheckInScope())
		{
			SPSecurity.RunWithElevatedSiteAndWeb(web, delegate(SPSite s, SPWeb w)
			{
				s.RecycleBin.Delete(items.ToArray(), w, skipSecurityCheck: true);
			});
		}
	}

	private void RemoveAllInstancesFromRecycleBin(SPWeb web, Guid productId, SPRecycleBinItemState recycleBinState, Func<SPWeb, SPRecycleBinQuery, SPRecycleBinItemCollection> queryRecycleBin, Action<SPWeb, List<Guid>> deleteFromRecycleBin, SPReliabilityMonitor monitor)
	{
		try
		{
			HashSet<Guid> hashSet = new HashSet<Guid>();
			Dictionary<Guid, Guid> dictionary = new Dictionary<Guid, Guid>();
			List<Guid> list = new List<Guid>();
			int num = 1000;
			int maxAppInstancesBatchSize = SPAppCatalog.MaxAppInstancesBatchSize;
			SPRecycleBinQuery sPRecycleBinQuery = new SPRecycleBinQuery();
			sPRecycleBinQuery.ItemState = recycleBinState;
			sPRecycleBinQuery.RowLimit = num;
			SPRecycleBinItemCollection sPRecycleBinItemCollection;
			do
			{
				sPRecycleBinItemCollection = queryRecycleBin(web, sPRecycleBinQuery);
				foreach (SPRecycleBinItem item in sPRecycleBinItemCollection)
				{
					if (item.ItemType != SPRecycleBinItemType.App || !web.ID.Equals(item.WebId))
					{
						continue;
					}
					Guid guid = Guid.Parse(item.LeafName);
					if (!hashSet.Contains(guid))
					{
						hashSet.Add(guid);
						dictionary.Add(guid, item.ID);
					}
					if (hashSet.Count >= maxAppInstancesBatchSize)
					{
						AddRecycleBinItemsToDeleteFilteredByAppId(web, productId, hashSet, dictionary, list);
						hashSet.Clear();
						dictionary.Clear();
						if (list.Count >= num)
						{
							SPUserEngagement.WriteLog("DeleteRecycleBinAppsCausedByAppInstall", new Dictionary<string, object>
							{
								{ "ProductId", productId },
								{ "NumberInstances", list.Count },
								{ "RecycleBin", recycleBinState }
							});
							ULS.SendTraceTag(17856148u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Deleting existing app instances from recycle bin. App ProductId: '{0}', number of instances: '{1}', Recycle Bin: '{2}'.", productId, list.Count, recycleBinState);
							deleteFromRecycleBin(web, list);
							list.Clear();
						}
					}
				}
				sPRecycleBinQuery.ItemCollectionPosition = sPRecycleBinItemCollection.ItemCollectionPosition;
			}
			while (sPRecycleBinItemCollection.Count == num);
			AddRecycleBinItemsToDeleteFilteredByAppId(web, productId, hashSet, dictionary, list);
			if (list.Count > 0)
			{
				SPUserEngagement.WriteLog("DeleteRecycleBinAppsCausedByAppInstall", new Dictionary<string, object>
				{
					{ "ProductId", productId },
					{ "NumberInstances", list.Count },
					{ "RecycleBin", recycleBinState }
				});
				ULS.SendTraceTag(19776582u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Deleting existing app instances from recycle bin. App ProductId: '{0}', number of instances: '{1}', Recycle Bin: '{2}'.", productId, list.Count, recycleBinState);
				deleteFromRecycleBin(web, list);
			}
		}
		catch (Exception ex)
		{
			monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19019012u), ex, new Dictionary<string, object>
			{
				{ "ProductId", productId },
				{ "RecycleBin", recycleBinState }
			});
			ULS.SendTraceTag(17856149u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Problem checking existing app in recycle bin. App id: '{0}', Recycle Bin: '{1}', Exception: {2}", productId, recycleBinState, ex);
			throw;
		}
	}

	private void AddRecycleBinItemsToDeleteFilteredByAppId(SPWeb web, Guid productId, IEnumerable<Guid> appInstanceIdsToRequest, Dictionary<Guid, Guid> appInstanceIdToRecycleBinItemId, List<Guid> recycleBinItemIdsToDelete)
	{
		Guid[] appInstanceIds = appInstanceIdsToRequest.ToArray();
		IList<SPAppInstance> appInstancesByIds = SPAppCatalog.GetAppInstancesByIds(web.Site, appInstanceIds);
		foreach (SPAppInstance item in appInstancesByIds)
		{
			if (productId.Equals(item.App.ProductId))
			{
				recycleBinItemIdsToDelete.Add(appInstanceIdToRecycleBinItemId[item.Id]);
			}
		}
	}

	internal static IList<Tuple<Guid, Guid>> SuperuserDetectOrphans(SqlSession session, Guid contentDatabaseId)
	{
		SPAppAdministrationSecurityContext.DemandFarmAdminRights();
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "App Orphan Detection - Database: {0}", new object[1] { contentDatabaseId })))
		{
			ULS.SendTraceTag(2242651u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Starting orphan App detection on content database {0}.", contentDatabaseId);
			IList<Tuple<Guid, Guid>> orphanedAppInstances = SprocWrappers.GetOrphanedAppInstances(session, contentDatabaseId, CultureInfo.CurrentUICulture.LCID);
			foreach (Tuple<Guid, Guid> item in orphanedAppInstances)
			{
				ULS.SendTraceTag(2242652u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "App instance with id {0} on site id {1} is an orphan.", item.Item2, item.Item1);
			}
			return orphanedAppInstances;
		}
	}

	internal static IList<SPAppInstance> SuperuserUninstallOrphans(SqlSession session, Guid contentDatabaseId, out IList<bool> uninstalling)
	{
		IList<Tuple<Guid, Guid>> list = SuperuserDetectOrphans(session, contentDatabaseId);
		IList<SPAppInstance> list2 = new List<SPAppInstance>(list.Count);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "App Orphan CleanUp - Database: {0}", new object[1] { contentDatabaseId })))
		{
			foreach (Tuple<Guid, Guid> item in list)
			{
				if (SprocWrappers.TryGetAppInstanceBySiteAndAppInstanceId(session, item.Item1, item.Item2, CultureInfo.CurrentUICulture.LCID, out var instance))
				{
					list2.Add(instance);
					continue;
				}
				ULS.SendTraceTag(2482979u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Orphan app instance with id {0} on site {1} doesn't exist.", item.Item2, item.Item1);
			}
			uninstalling = new bool[list2.Count];
			bool flag = true;
			int num = 5;
			while (flag)
			{
				num--;
				flag = false;
				for (int i = 0; i < list2.Count; i++)
				{
					if (!uninstalling[i])
					{
						SPAppInstance orphan = list2[i];
						uninstalling[i] = SuperuserRemoveOprhan(session, contentDatabaseId, orphan);
						if (num > 0 && !uninstalling[i])
						{
							flag = true;
						}
					}
				}
				if (flag)
				{
					Thread.Sleep(5000);
				}
			}
			return list2;
		}
	}

	private static bool SuperuserRemoveOprhan(SqlSession session, Guid contentDatabaseId, SPAppInstance orphan)
	{
		try
		{
			switch (orphan.Status)
			{
			default:
				return false;
			case SPAppInstanceStatus.Uninstalling:
			case SPAppInstanceStatus.Canceling:
				ULS.SendTraceTag(2242654u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Orphan app instance with id '{0}' on site '{1}' is already uninstalling (InError = {2}).", orphan.Id, orphan.SiteId, orphan.InError);
				if (orphan.InError)
				{
					orphan.RetryAllJobs();
				}
				return true;
			case SPAppInstanceStatus.Installing:
				ULS.SendTraceTag(2242655u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Cancelling install of orphan app instance with id '{0}' on site '{1}' (InError = {2}).", orphan.Id, orphan.SiteId, orphan.InError);
				orphan.CancelAllJobs();
				return true;
			case SPAppInstanceStatus.Initialized:
				ULS.SendTraceTag(19792734u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Deleting orphan app instance with id '{0}' on site '{1}'.", orphan.Id, orphan.SiteId);
				orphan.SuperuserDelete(session);
				return true;
			case SPAppInstanceStatus.Installed:
			case SPAppInstanceStatus.Disabled:
				ULS.SendTraceTag(2242656u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Uninstalling orphan app instance with id '{0}' on site '{1}'.", orphan.Id, orphan.SiteId);
				SuperuserUninstall(orphan, orphan.SiteId, session, contentDatabaseId);
				return true;
			case SPAppInstanceStatus.Upgrading:
			case SPAppInstanceStatus.UpgradeCanceling:
			case SPAppInstanceStatus.Disabling:
			case SPAppInstanceStatus.SecretRolling:
				ULS.SendTraceTag(2242657u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Orphan app instance '{0}' on site '{1}' is in transient state '{2}'. Try to uninstall again later.", orphan.Id, orphan.SiteId, orphan.Status);
				return false;
			}
		}
		catch (InvalidOperationException ex)
		{
			ULS.SendTraceTag(2242658u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Failed to handle orphan app instance '{0}' on site '{1}' is state '{2}', InError = {3}. Try to uninstall again later. Error: {4}", orphan.Id, orphan.SiteId, orphan.Status, orphan.InError, ex.ToString());
			return false;
		}
		catch (SPException ex2)
		{
			ULS.SendTraceTag(2242659u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Failed to handle orphan app instance '{0}' on site '{1}' is state '{2}', InError = {3}. Try to uninstall again later. Error: {4}", orphan.Id, orphan.SiteId, orphan.Status, orphan.InError, ex2.ToString());
			return false;
		}
	}

	internal static void SuperuserUninstallEntireSite(Guid siteId, SqlSession session, Guid contentDatabaseId)
	{
		SprocWrappers.GetInstalledAppInstanceIdsAndWebIdsForSite(session, siteId, out var instanceIds, out var webIds);
		for (int i = 0; i < instanceIds.Count; i++)
		{
			SPAppInstance appInstanceById = SprocWrappers.GetAppInstanceById(session, siteId, webIds[i], instanceIds[i], Thread.CurrentThread.CurrentUICulture.LCID);
			SuperuserUninstall(appInstanceById, appInstanceById.SiteId, session, contentDatabaseId);
		}
	}

	internal static Guid SuperuserUninstall(SPAppInstance instance, Guid siteId, SqlSession session, Guid contentDatabaseId)
	{
		SPAppAdministrationSecurityContext.DemandFarmAdminRights();
		return InstallNoPermissionCheck(instance, isUninstall: true, siteId, session, contentDatabaseId, null, null);
	}

	private static Guid InstallNoPermissionCheck(SPAppInstance instance, bool isUninstall, Guid siteId, SqlSession session, Guid contentDatabaseId, SPUser jobCreator, SPWeb web)
	{
		SPGraph<SPAppDeploymentGroup> deploymentGroups = GetDeploymentGroups(session, siteId, instance.Id);
		SPAppTaskTree sPAppTaskTree;
		SPAppJobOperation sPAppJobOperation;
		if (isUninstall)
		{
			sPAppTaskTree = new SPAppUninstallTaskTree(deploymentGroups, instance);
			sPAppJobOperation = SPAppJobOperation.Uninstall;
		}
		else
		{
			sPAppTaskTree = new SPAppInstallTaskTree(deploymentGroups, instance);
			sPAppJobOperation = SPAppJobOperation.Install;
		}
		Guid guid = RegisterTasksAndDependencies(session, sPAppTaskTree.GetTasks(), sPAppTaskTree.GetDependencies(), siteId, instance.Id, sPAppJobOperation, jobCreator);
		CommitJob(session, guid, siteId, contentDatabaseId, sPAppJobOperation, instance, web);
		return guid;
	}

	internal Guid Upgrade(SPAppInstance instance, SPApp newVersion, bool adminOperationMode)
	{
		return Upgrade(instance, instance.WebId, instance.SiteId, this, newVersion, adminOperationMode);
	}

	private static Guid Upgrade(SPAppInstance instance, Guid webId, Guid siteId, SPApp oldVersion, SPApp newVersion, bool adminOperationMode)
	{
		if (newVersion.IsDownloadInvalidated || !newVersion.IsDownloadComplete)
		{
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_NotYetSuccessfullyDownloaded"));
		}
		if (oldVersion.Version.CompareTo(newVersion.Version) >= 0 || oldVersion.ProductId != newVersion.ProductId)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_OnlyUpgradeAscendingVersions"), oldVersion.Version, oldVersion.ProductId, newVersion.Version, newVersion.ProductId));
		}
		using SPSite sPSite = new SPSite(siteId);
		sPSite.AdministratorOperationMode = adminOperationMode;
		using SPWeb sPWeb = sPSite.OpenWeb(webId);
		SPAppManifest appManifest = newVersion.GetAppManifest(sPWeb);
		if (appManifest.SupportedLanguages.Count > 0 && !appManifest.SupportedLanguages.Contains(instance.InstallationLocaleSettings.LocaleId))
		{
			throw new SPException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_AppInstallationLocaleNotFoundInUpgradePackage"), new object[1] { instance.InstallationLocaleSettings.CultureNameInvariant }));
		}
		SPAppAdministrationSecurityContext.DemandInstallRights(sPWeb);
		SqlSession sqlSession = sPSite.SqlSession;
		SPGraph<SPAppDeploymentGroup> deploymentGroups = GetDeploymentGroups(sqlSession, sPSite.ID, oldVersion.fingerprint);
		SPGraph<SPAppDeploymentGroup> deploymentGroups2 = GetDeploymentGroups(sqlSession, sPSite.ID, newVersion.fingerprint);
		return Upgrade(sqlSession, deploymentGroups, deploymentGroups2, sPSite.ID, instance, newVersion.SourceInfoId, sPSite.ContentDatabase.Id, sPWeb.CurrentUser);
	}

	internal static Guid Upgrade(SqlSession session, SPGraph<SPAppDeploymentGroup> oldDeploymentGroups, SPGraph<SPAppDeploymentGroup> newDeploymentGroups, Guid siteId, SPAppInstance instance, Guid newSourceInfoId, Guid contentDatabaseId, SPUser jobCreator)
	{
		SPAppUpgradeTaskTree sPAppUpgradeTaskTree = new SPAppUpgradeTaskTree(oldDeploymentGroups, newDeploymentGroups, instance);
		ICollection<SPAppTask> tasks = sPAppUpgradeTaskTree.GetTasks();
		ICollection<Tuple<SPAppTask, SPAppTask>> dependencies = sPAppUpgradeTaskTree.GetDependencies();
		SPAppJobOperation operation = SPAppJobOperation.Upgrade;
		Guid guid = RegisterTasksAndDependencies(session, tasks, dependencies, siteId, instance.Id, operation, jobCreator);
		SprocWrappers.SetAppInstanceSourceInfo(session, siteId, instance.Id, newSourceInfoId);
		CommitJob(session, guid, siteId, contentDatabaseId, SPAppJobOperation.Upgrade, instance);
		return guid;
	}

	internal Guid Restore(SPAppInstance instance, SPWeb web, bool isDisable, SPUser jobCreator)
	{
		SPAppAdministrationSecurityContext.DemandInstallRights(web);
		try
		{
			return Restore(instance, web.Site.ContentDatabase, isDisable, jobCreator);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1401551u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Failed to create the {0} app job operation. InstanceId : {1}, SiteId : {2}, WebId : {3}. Exception: {4}", isDisable ? "disable" : "restore", instance.Id, web.Site.ID, web.ID, ex.ToString());
			throw;
		}
	}

	internal Guid SuperuserRestore(SPAppInstance instance, SPContentDatabase contentDatabase, bool isDisable)
	{
		SPAppAdministrationSecurityContext.DemandFarmAdminRights();
		try
		{
			return Restore(instance, contentDatabase, isDisable, null);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2762134u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Failed to create the {0} app job operation. InstanceId : {1}, SiteId : {2}. Exception: {3}", isDisable ? "disable" : "restore", instance.Id, siteId, ex.ToString());
			throw;
		}
	}

	private Guid Restore(SPAppInstance instance, SPContentDatabase contentDatabase, bool isDisable, SPUser jobCreator)
	{
		SqlSession sqlSession = contentDatabase.SqlSession;
		SPGraph<SPAppDeploymentGroup> deploymentGroups = GetDeploymentGroups(sqlSession, siteId, fingerprint);
		SPAppTaskTree sPAppTaskTree = new SPAppRestoreTaskTree(deploymentGroups, isDisable);
		if (isDisable)
		{
			SPAppJobOperation sPAppJobOperation = SPAppJobOperation.Disable;
			Guid guid = RegisterTasksAndDependencies(sqlSession, sPAppTaskTree.GetTasks(), sPAppTaskTree.GetDependencies(), siteId, instance.Id, sPAppJobOperation, jobCreator);
			CommitJob(sqlSession, guid, siteId, contentDatabase.Id, sPAppJobOperation, instance);
			return guid;
		}
		throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_RestoreNotSupported"));
	}

	internal Guid SecretRoll(SqlSession session, SPAppInstance instance, Guid contentDatabaseId, SPUser jobCreator, bool overwrite)
	{
		try
		{
			SPAppAdministrationSecurityContext.DemandFarmAdminRights();
			List<SPAppDeploymentGroup> nodes = GetDeploymentGroups(session, SiteId, fingerprint).Nodes;
			SPAppTaskTree sPAppTaskTree = new SPAppSecretRollTaskTree(nodes, instance.Id, SiteId, overwrite);
			if (sPAppTaskTree.GetTasks().Count > 0)
			{
				Guid guid = RegisterTasksAndDependencies(session, sPAppTaskTree.GetTasks(), sPAppTaskTree.GetDependencies(), SiteId, instance.Id, SPAppJobOperation.SecretRoll, jobCreator);
				CommitJob(session, guid, SiteId, contentDatabaseId, SPAppJobOperation.SecretRoll, instance);
				return guid;
			}
			return Guid.Empty;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(3463309u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Failed to update the client secret for AppInstanceId : {0}, SiteId : {1}, Exception : {2}", instance.Id, SiteId, ex.ToString());
			throw;
		}
	}

	private static Guid RegisterTasksAndDependencies(SqlSession session, ICollection<SPAppTask> tasks, ICollection<Tuple<SPAppTask, SPAppTask>> dependencies, Guid siteId, Guid instanceId, SPAppJobOperation operation, SPUser jobCreator)
	{
		Guid result = RegisterTasks(session, instanceId, siteId, tasks, operation, jobCreator);
		RegisterDependencies(session, dependencies, siteId);
		return result;
	}

	private static void CommitJob(SqlSession session, Guid jobId, Guid siteId, Guid contentDatabaseId, SPAppJobOperation jobOperation, SPAppInstance instance, SPWeb web = null)
	{
		if (instance != null)
		{
			SPUserEngagement.WriteLog("AppLifeCycleCommitJob", new Dictionary<string, object>
			{
				{
					"ProductId",
					instance.App.ProductId
				},
				{ "JobOperation", jobOperation },
				{ "AppInstanceId", instance.Id },
				{ "AppTitle", instance.Title },
				{ "SiteId", siteId },
				{ "JobId", jobId }
			});
			ULS.SendTraceTag(5293187u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPApp: CommitJob - Committing Job '{0}' with JobId '{1}' for App with InstanceId: '{2}', ProductId: '{3}', Title: '{4}', Source: '{5}', ContentMarket: '{6}' on SiteId : '{7}'", jobOperation, jobId, instance.Id, instance.App.ProductId, instance.Title, instance.App.Source, instance.App.ContentMarket, siteId);
		}
		SprocWrappers.CommitJob(session, jobId, siteId);
		ScheduleTimerJob(contentDatabaseId, web);
	}

	private static SPGraph<SPAppDeploymentGroup> GetDeploymentGroupsFromPackage(SPAppPackage package)
	{
		return package.DeploymentGroups;
	}

	private static Guid RegisterTasks(SqlSession session, Guid originalAppInstanceId, Guid paramSiteId, ICollection<SPAppTask> tasks, SPAppJobOperation operation, SPUser jobCreator)
	{
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPApp: RegisterTasks - originalAppInstanceId '{0}', paramSiteId '{1}'", new object[2] { originalAppInstanceId, paramSiteId })))
		{
			if (jobCreator != null)
			{
				SPAppAdministrationSecurityContext.ThrowIfSystemAccountIsNotAllowedAppOperations(jobCreator);
			}
			Guid guid = SprocWrappers.CreateJob(session, originalAppInstanceId, paramSiteId, operation, jobCreator);
			foreach (SPAppTask task in tasks)
			{
				task.Task.JobId = guid;
				SprocWrappers.RegisterTask(session, task, paramSiteId);
			}
			return guid;
		}
	}

	private static void RegisterDependencies(SqlSession session, ICollection<Tuple<SPAppTask, SPAppTask>> dependencies, Guid paramSiteId)
	{
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPApp: RegisterDependencies - paramSiteId '{0}'", new object[1] { paramSiteId })))
		{
			foreach (Tuple<SPAppTask, SPAppTask> dependency in dependencies)
			{
				SprocWrappers.RegisterDependency(session, dependency.Item1, dependency.Item2, paramSiteId);
			}
		}
	}

	internal static void ScheduleTimerJob(Guid contentDatabaseId, SPWeb web = null)
	{
		SPAppInstallationJobDefinition.ScheduleNow(contentDatabaseId, web);
	}

	internal static SPApp LoadAppWithRemoteChecks(SPWeb web, Stream appPackageStream)
	{
		SPAppSource sPAppSource;
		if (SPAppAdministrationSecurityContext.CheckIfInClientRequest())
		{
			sPAppSource = SPAppSource.RemoteObjectModel;
			SPAppAdministrationSecurityContext.DemandSiteIsRemoteDevelopmentEnabled(web.Site);
		}
		else
		{
			sPAppSource = SPAppSource.ObjectModel;
		}
		return CreateAppUsingPackageMetadata(appPackageStream, web, sPAppSource, isCabStream: false, null, null, throwIfClientSolution: true);
	}

	internal void RegisterAppDatabaseMetadata(SPAppInstance appInstance, SPWeb web, Guid serverReferenceId, string databaseName, string targetAppId, Guid appSiteId)
	{
		SqlSession sqlSession = web.Site.SqlSession;
		Task task = new SPDatabaseDeploymentGroup();
		task.AppInstanceId = appInstance.Id;
		task.SiteId = appSiteId;
		SprocWrappers.SetAppInstallationProperty(sqlSession, task, DatabaseDeploymentConstants.ServerReferenceId, serverReferenceId.ToString());
		SprocWrappers.SetAppInstallationProperty(sqlSession, task, DatabaseDeploymentConstants.DbName, databaseName);
		SprocWrappers.SetAppInstallationProperty(sqlSession, task, DatabaseDeploymentConstants.DatabaseCredentialsTargetAppId, targetAppId);
		SprocWrappers.SetAppDatabaseMetadata(sqlSession, appInstance.Id, databaseName, serverReferenceId, targetAppId, SiteId, Source);
	}
}
