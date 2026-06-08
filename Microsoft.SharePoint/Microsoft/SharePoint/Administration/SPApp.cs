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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000665 RID: 1637
	[ClientCallableType(Name = "App", ServerTypeId = "{7b3e0c67-45c1-423c-af60-240bd774adc0}", FactoryType = typeof(SPObjectFactory), ObjectIdentityPropertyName = "CanonicalId", ScriptClientNamespace = "SP", ManagedClientNamespace = "Microsoft.SharePoint.Client")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPApp
	{
		// Token: 0x0600405B RID: 16475 RVA: 0x002046D8 File Offset: 0x002028D8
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

		// Token: 0x0600405C RID: 16476 RVA: 0x00204760 File Offset: 0x00202960
		private static void DemandSiteIsAppEnabled(SPSite site)
		{
			if (site.CompatibilityLevel < 15)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_NoAppsInPreFifteenSites", new object[0]));
			}
		}

		// Token: 0x0600405D RID: 16477 RVA: 0x00204787 File Offset: 0x00202987
		internal static SPApp CreateAppUsingPackageMetadata(Stream appStream, SPWeb web, SPAppSource source, bool isCabStream, string assetId, string contentMarket)
		{
			return SPApp.CreateAppUsingPackageMetadata(appStream, web, source, isCabStream, assetId, contentMarket, false);
		}

		// Token: 0x0600405E RID: 16478 RVA: 0x00204798 File Offset: 0x00202998
		internal static SPApp CreateAppUsingPackageMetadata(Stream appStream, SPWeb web, SPAppSource source, bool isCabStream, string assetId, string contentMarket, bool throwIfClientSolution)
		{
			SPAppAdministrationSecurityContext.DemandInstallRights(web);
			SPSite site = web.Site;
			SPApp.DemandSiteIsAppEnabled(site);
			SPApp spapp2;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPApp: CreateAppUsingPackageMetadata", new object[0])))
			{
				try
				{
					SqlSession sqlSession = site.SqlSession;
					TemporaryDirectory temporaryDirectory = SPAppFileSystemUtility.ElevateToCreateAndEnsureTemporaryDirectory();
					SPApp spapp;
					try
					{
						string text3;
						byte[] array2;
						if (isCabStream)
						{
							string text = Path.Combine(temporaryDirectory.FullPath, "app.cab");
							ULS.SendTraceTag(1712349U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPApp: CreateAppUsingPackageMetadata: isCabStream is true. Treating the stream as a CAB.");
							SPApp.MonitoredStreamToDisk(appStream, text, 104857600L);
							appStream = null;
							ULS.SendTraceTag(1712350U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPApp: CreateAppUsingPackageMetadata: Finished streaming package to disk at location '{0}'.", new object[] { text });
							string text2 = Path.Combine(temporaryDirectory.FullPath, "cab");
							SPAppFileSystemUtility.ElevateToExtractCab(text, text2);
							string[] array = SPAppFileSystemUtility.ElevateToGetFilesInDirectory(text2);
							if (array.Count<string>() != 1)
							{
								ULS.SendTraceTag(1712351U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "SPApp: CreateAppUsingPackageMetadata: The package '{0}' contained more than one file.", new object[] { text });
								throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_SignedPackageWrongNumberOfFiles", new object[]
								{
									1,
									array.Count<string>()
								}), "appStream");
							}
							text3 = array.First<string>();
							array2 = SPApp.GetFingerprint(text3);
						}
						else
						{
							ULS.SendTraceTag(1712352U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPApp: CreateAppUsingPackageMetadata: isCabStream is false. Treating the stream as a ZIP.");
							string text = Path.Combine(temporaryDirectory.FullPath, "app.spapp");
							text3 = text;
							array2 = SPApp.MonitoredStreamToDiskAndFingerprint(appStream, text3);
						}
						SPApp.DeleteAppIfExistsAndIsInvalidated(array2, site);
						if (!SprocWrappers.AppWithFingerprintExists(sqlSession, array2, site.ID))
						{
							spapp = SPApp.CreateAppAndCommitPackage(sqlSession, array2, text3, site.ID, assetId, contentMarket, source, throwIfClientSolution);
						}
						else
						{
							string text4 = null;
							spapp = SprocWrappers.GetAppAndEnsureSource(sqlSession, site.ID, array2, source, assetId, contentMarket, text4);
						}
					}
					finally
					{
						SPAppFileSystemUtility.ElevateToDisposeTempDir(temporaryDirectory);
					}
					spapp2 = spapp;
				}
				finally
				{
					if (appStream != null)
					{
						appStream.Dispose();
					}
				}
			}
			return spapp2;
		}

		// Token: 0x0600405F RID: 16479 RVA: 0x002049E4 File Offset: 0x00202BE4
		private static SPApp.AppPackageInfo GetAppPackageInfo(SPAppPackage appPackage)
		{
			SPAppManifest appManifest = appPackage.AppManifest;
			return new SPApp.AppPackageInfo(appManifest.Version, appManifest.Title, appManifest.TitleToken, appManifest.ProductID, appManifest.GetResourceEntries());
		}

		// Token: 0x06004060 RID: 16480 RVA: 0x00204A1B File Offset: 0x00202C1B
		private static void DeleteAppIfExistsAndIsInvalidated(byte[] fingerprint, SPSite site)
		{
			SprocWrappers.DeleteAppIfExistsAndIsInvalidated(site.SqlSession, fingerprint, site.ID);
		}

		// Token: 0x06004061 RID: 16481 RVA: 0x00204A30 File Offset: 0x00202C30
		internal static SPAppInstance AsyncLoadAndInstall(byte[] fingerprint, Stream appStream, SPWeb web, Guid productId, Version version, string title, long expectedSize, SPAppSource source, string contentMarket, string marketAssetId, string tempIconUrl, string oauthAppId, CultureInfo installationCulture)
		{
			SPAppInstance spappInstance;
			using (new SPMonitoredScope("SPApp: AsyncLoadAndInstall"))
			{
				SPApp spapp;
				bool flag;
				SPApp.ValidateParametersAndConfigureAppStub(fingerprint, appStream, web, productId, version, title, source, contentMarket, marketAssetId, tempIconUrl, oauthAppId, out spapp, out flag);
				Guid guid = spapp.CreateAppInstance(web, installationCulture);
				SPAppInstance appInstance = SPAppCatalog.GetAppInstance(web, guid);
				appInstance.SetOAuthAppId(web, oauthAppId);
				if (flag)
				{
					ULS.SendTraceTag(2173059U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPApp: AsyncLoadAndInstall: Queuing async download and install for app instance '{0}'.", new object[] { appInstance.Id });
					SPApp.AppDownloadContext appDownloadContext = new SPApp.AppDownloadContext(appStream, appInstance, expectedSize, spapp, SPDiagnosticsState.Current);
					SPThreadPool.QueueUserWorkItemWithCurrentContext(new WaitCallback(SPApp.LoadAndInstallCallback), appDownloadContext, web.CurrentUser.UserToken);
				}
				else
				{
					ULS.SendTraceTag(2173061U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPApp: AsyncLoadAndInstall: Not queuing async download and install for app instance '{0}'.", new object[] { appInstance.Id });
					try
					{
					}
					finally
					{
						if (appStream != null)
						{
							((IDisposable)appStream).Dispose();
						}
					}
					if (spapp.IsDownloadComplete)
					{
						ULS.SendTraceTag(2449442U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Download is complete; beginning install");
						appInstance.Install();
					}
					else
					{
						ULS.SendTraceTag(2449443U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Waiting for another client's download to finish before beginning install");
						SPApp.DownloadCompletionCallbackState downloadCompletionCallbackState = new SPApp.DownloadCompletionCallbackState(appInstance.Id, web.Site.ID, new SPApp.GetRelevantAppFromAppInstance(SPApp.GetRelevantAppFromAppInstanceForInstall), new SPApp.HasOperationAlreadyBegun(SPApp.HasInstallOperationAlreadyBegun), new SPApp.OnDownloadCompletion(SPApp.OnDownloadCompletionInstall), SPDiagnosticsState.Current);
						SPThreadPool.QueueUserWorkItemWithImpersonation(new WaitCallback(SPApp.DownloadCompletionCallback), downloadCompletionCallbackState);
					}
				}
				spappInstance = appInstance;
			}
			return spappInstance;
		}

		// Token: 0x06004062 RID: 16482 RVA: 0x00204C00 File Offset: 0x00202E00
		private static SPApp GetRelevantAppFromAppInstanceForInstall(SPAppInstance instance)
		{
			ULS.SendTraceTag(2449473U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "GetRelevantAppFromAppInstanceForInstall");
			return instance.App;
		}

		// Token: 0x06004063 RID: 16483 RVA: 0x00204C1E File Offset: 0x00202E1E
		private static SPApp GetRelevantAppFromAppInstanceForUpgrade(SPAppInstance instance)
		{
			ULS.SendTraceTag(2449475U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "GetRelevantAppFromAppInstanceForUpgrade");
			return instance.AsyncDownloadApp;
		}

		// Token: 0x06004064 RID: 16484 RVA: 0x00204C3C File Offset: 0x00202E3C
		private static bool HasInstallOperationAlreadyBegun(SPAppInstance instance)
		{
			ULS.SendTraceTag(2449477U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "HasInstallOperationAlreadyBegun");
			return instance.LastJobOperation != SPAppJobOperation.InvalidOperation;
		}

		// Token: 0x06004065 RID: 16485 RVA: 0x00204C5F File Offset: 0x00202E5F
		private static bool HasUpgradeOperationAlreadyBegun(SPAppInstance instance)
		{
			ULS.SendTraceTag(2449479U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "HasUpgradeOperationAlreadyBegun");
			return instance.Status != SPAppInstanceStatus.Installed;
		}

		// Token: 0x06004066 RID: 16486 RVA: 0x00204C83 File Offset: 0x00202E83
		private static void OnDownloadCompletionInstall(SPAppInstance instance, SPApp app)
		{
			ULS.SendTraceTag(2449482U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "OnDownloadCompletionInstall");
			instance.Install();
		}

		// Token: 0x06004067 RID: 16487 RVA: 0x00204CA2 File Offset: 0x00202EA2
		private static void OnDownloadCompletionUpgrade(SPAppInstance instance, SPApp app)
		{
			ULS.SendTraceTag(2449485U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "OnDownloadCompletionUpgrade");
			instance.Upgrade(app);
		}

		// Token: 0x06004068 RID: 16488 RVA: 0x00204CC4 File Offset: 0x00202EC4
		private static void DownloadCompletionCallback(object state)
		{
			ULS.SendTraceTag(2449493U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "DownloadCompletionCallback");
			SPApp.DownloadCompletionCallbackState downloadCompletionCallbackState = (SPApp.DownloadCompletionCallbackState)state;
			Guid instanceId = downloadCompletionCallbackState.InstanceId;
			Guid guid = downloadCompletionCallbackState.SiteId;
			SPApp.GetRelevantAppFromAppInstance getRelevantAppFromAppInstance = downloadCompletionCallbackState.GetRelevantAppFromAppInstance;
			SPApp.HasOperationAlreadyBegun hasOperationAlreadyBegun = downloadCompletionCallbackState.HasOperationAlreadyBegun;
			SPApp.OnDownloadCompletion onDownloadCompletion = downloadCompletionCallbackState.OnDownloadCompletion;
			using (new SPAsyncThreadDiagnosticsContext(downloadCompletionCallbackState.CurrentState))
			{
				try
				{
					SPApp.OperateOnCompletedDownload(guid, instanceId, true, hasOperationAlreadyBegun, getRelevantAppFromAppInstance, onDownloadCompletion);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(2449494U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPApp: DownloadCompletionCallback: Catching exception to prevent process crash for instanceId {0} on siteId {1}: '{2}'.", new object[]
					{
						instanceId,
						guid,
						ex.ToString()
					});
				}
				finally
				{
					ULS.SendTraceTag(2449495U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "DownloadCompletionCallback: exiting callback");
				}
			}
		}

		// Token: 0x06004069 RID: 16489 RVA: 0x00204DC4 File Offset: 0x00202FC4
		private static void OperateOnCompletedDownload(Guid siteId, Guid instanceId, bool waitForDownloadCompletion, SPApp.HasOperationAlreadyBegun hasOperationAlreadyBegun, SPApp.GetRelevantAppFromAppInstance getRelevantAppFromAppInstance, SPApp.OnDownloadCompletion onDownloadCompletion)
		{
			DateTime utcNow = DateTime.UtcNow;
			using (SPSite spsite = new SPSite(siteId))
			{
				SPAppInstance spappInstance;
				SPApp spapp;
				for (;;)
				{
					if (waitForDownloadCompletion)
					{
						ULS.SendTraceTag(2449496U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "DownloadCompletionCallback beginning sleep");
						Thread.Sleep(SPApp.DownloadCompletionSleepTime);
						ULS.SendTraceTag(2449497U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "DownloadCompletionCallback sleep over");
						if (DateTime.UtcNow.Subtract(utcNow) > SPApp.DownloadCompletionCallbackTimeout)
						{
							break;
						}
					}
					if (!SprocWrappers.TryGetAppInstanceBySiteAndAppInstanceId(spsite.SqlSession, siteId, instanceId, 0, out spappInstance))
					{
						goto Block_4;
					}
					if (hasOperationAlreadyBegun(spappInstance))
					{
						goto Block_5;
					}
					spapp = getRelevantAppFromAppInstance(spappInstance);
					if (spapp.IsDownloadInvalidated)
					{
						goto Block_6;
					}
					if (!waitForDownloadCompletion || spapp.IsDownloadComplete)
					{
						goto IL_0105;
					}
				}
				ULS.SendTraceTag(2449498U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "DownloadCompletionCallback expired due to timeout");
				return;
				Block_4:
				ULS.SendTraceTag(2449499U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "DownloadCompletionCallback: the instance no longer exists");
				return;
				Block_5:
				ULS.SendTraceTag(2449500U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "DownloadCompletionCallback: an operation has already begun");
				return;
				Block_6:
				ULS.SendTraceTag(2449501U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "DownloadCompletionCallback: the app is invalidated");
				return;
				IL_0105:
				ULS.SendTraceTag(2449503U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "DownloadCompletionCallback: the download is complete");
				onDownloadCompletion(spappInstance, spapp);
				ULS.SendTraceTag(2449504U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "DownloadCompletionCallback: finished the on-completion action");
			}
		}

		// Token: 0x0600406A RID: 16490 RVA: 0x00204F34 File Offset: 0x00203134
		private static void ValidateParametersAndConfigureAppStub(byte[] fingerprint, Stream appStream, SPWeb web, Guid productId, Version version, string title, SPAppSource source, string contentMarket, string marketAssetId, string tempIconUrl, string oauthAppId, out SPApp app, out bool appNeedsDownload)
		{
			SPAppAdministrationSecurityContext.DemandInstallRights(web);
			SPSite site = web.Site;
			SPApp.DemandSiteIsAppEnabled(site);
			SPApp.DeleteAppIfExistsAndIsInvalidated(fingerprint, site);
			SqlSession sqlSession = site.SqlSession;
			appNeedsDownload = !SprocWrappers.AppWithFingerprintExists(sqlSession, fingerprint, site.ID);
			if (appNeedsDownload)
			{
				app = SprocWrappers.CreateApp(sqlSession, fingerprint, site.ID, productId, version, title, contentMarket, marketAssetId, source, tempIconUrl);
				return;
			}
			app = SprocWrappers.GetAppAndEnsureSource(sqlSession, site.ID, fingerprint, source, marketAssetId, contentMarket, tempIconUrl);
		}

		// Token: 0x0600406B RID: 16491 RVA: 0x00204FB0 File Offset: 0x002031B0
		internal static void AsyncLoadAndUpgrade(Guid appInstanceId, byte[] fingerprint, Stream appStream, SPWeb web, Guid productId, Version version, string title, long expectedSize, SPAppSource source, string contentMarket, string marketAssetId, string tempIconUrl, string oauthAppId)
		{
			using (new SPMonitoredScope("SPApp: AsyncLoadAndUpgrade"))
			{
				SPApp spapp;
				bool flag;
				SPApp.ValidateParametersAndConfigureAppStub(fingerprint, appStream, web, productId, version, title, source, contentMarket, marketAssetId, tempIconUrl, oauthAppId, out spapp, out flag);
				SPAppInstance appInstance = SPAppCatalog.GetAppInstance(web, appInstanceId);
				if (flag)
				{
					appInstance.SetAsyncDownloadApp(web.Site, spapp);
					ULS.SendTraceTag(2427043U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPApp: AsyncLoadAndUpgrade: Queuing async download and upgrade for app instance '{0}'.", new object[] { appInstance.Id });
					SPApp.AppDownloadContext appDownloadContext = new SPApp.AppDownloadContext(appStream, appInstance, expectedSize, spapp, SPDiagnosticsState.Current);
					SPThreadPool.QueueUserWorkItemWithCurrentContext(new WaitCallback(SPApp.LoadAndUpgradeCallback), appDownloadContext, web.CurrentUser.UserToken);
				}
				else
				{
					ULS.SendTraceTag(2427073U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPApp: AsyncLoadAndUpgrade: Not queuing async download and upgrade for app instance '{0}'.", new object[] { appInstance.Id });
					try
					{
					}
					finally
					{
						if (appStream != null)
						{
							((IDisposable)appStream).Dispose();
						}
					}
					if (spapp.IsDownloadComplete)
					{
						ULS.SendTraceTag(2449505U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "download is complete; beginning upgrade");
						appInstance.Upgrade(spapp);
					}
					else
					{
						appInstance.SetAsyncDownloadApp(web.Site, spapp);
						ULS.SendTraceTag(2449506U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Waiting for another client's download to finish before beginning upgrade");
						SPApp.DownloadCompletionCallbackState downloadCompletionCallbackState = new SPApp.DownloadCompletionCallbackState(appInstance.Id, web.Site.ID, new SPApp.GetRelevantAppFromAppInstance(SPApp.GetRelevantAppFromAppInstanceForUpgrade), new SPApp.HasOperationAlreadyBegun(SPApp.HasUpgradeOperationAlreadyBegun), new SPApp.OnDownloadCompletion(SPApp.OnDownloadCompletionUpgrade), SPDiagnosticsState.Current);
						SPThreadPool.QueueUserWorkItemWithImpersonation(new WaitCallback(SPApp.DownloadCompletionCallback), downloadCompletionCallbackState);
					}
				}
			}
		}

		// Token: 0x0600406C RID: 16492 RVA: 0x00205184 File Offset: 0x00203384
		private static byte[] MonitoredStreamToDiskAndFingerprint(Stream sourceStream, string filePath)
		{
			byte[] hash;
			using (FileStream fileStream = SPAppFileSystemUtility.ElevateToCreateFile(filePath))
			{
				using (HashAlgorithm hashAlgorithm = new SHA512Managed())
				{
					ULS.SendTraceTag(787347U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Wrapping stream with maximum size of {0} bytes.", new object[] { 104857600 });
					Stream stream = new SPAppStreamMonitoringWrapper(sourceStream, 104857600L);
					using (CryptoStream cryptoStream = new CryptoStream(stream, hashAlgorithm, CryptoStreamMode.Read))
					{
						cryptoStream.CopyTo(fileStream);
					}
					hash = hashAlgorithm.Hash;
				}
			}
			return hash;
		}

		// Token: 0x0600406D RID: 16493 RVA: 0x00205240 File Offset: 0x00203440
		private static void MonitoredStreamToDiskWithReporting(Stream sourceStream, string filePath, long expectedSize, SPApp reportApp, SqlSession reportSession)
		{
			using (FileStream fileStream = SPAppFileSystemUtility.ElevateToCreateFile(filePath))
			{
				ULS.SendTraceTag(1410594U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPApp: MonitoredStreamToDiskWithReporting: Wrapping stream with maximum size of {0} bytes.", new object[] { 104857600 });
				using (Stream stream = new SPAppStreamMonitoringWrapper(sourceStream, 104857600L, expectedSize, reportApp, reportSession))
				{
					stream.CopyTo(fileStream);
				}
			}
		}

		// Token: 0x0600406E RID: 16494 RVA: 0x002052CC File Offset: 0x002034CC
		private static void MonitoredStreamToDisk(Stream sourceStream, string filePath, long maxAllowedStreamLength)
		{
			using (FileStream fileStream = SPAppFileSystemUtility.ElevateToCreateFile(filePath))
			{
				ULS.SendTraceTag(1712353U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPApp: MonitoredStreamToDisk: Wrapping stream with maximum size of {0} bytes.", new object[] { maxAllowedStreamLength });
				using (Stream stream = new SPAppStreamMonitoringWrapper(sourceStream, maxAllowedStreamLength))
				{
					stream.CopyTo(fileStream);
				}
			}
		}

		// Token: 0x0600406F RID: 16495 RVA: 0x0020534C File Offset: 0x0020354C
		internal static byte[] GetFingerprint(string filePath)
		{
			byte[] array;
			using (FileStream fileStream = SPAppFileSystemUtility.ElevateToReadStream(filePath))
			{
				using (HashAlgorithm hashAlgorithm = new SHA512Managed())
				{
					array = hashAlgorithm.ComputeHash(fileStream);
				}
			}
			return array;
		}

		// Token: 0x06004070 RID: 16496 RVA: 0x002053A4 File Offset: 0x002035A4
		private static void LoadAndUpgradeCallback(object state)
		{
			SPApp.AppDownloadContext appDownloadContext = (SPApp.AppDownloadContext)state;
			using (new SPAsyncThreadDiagnosticsContext(appDownloadContext.CurrentState))
			{
				SPApp.DownloadApp(appDownloadContext, new SPApp.HasOperationAlreadyBegun(SPApp.HasUpgradeOperationAlreadyBegun), new SPApp.GetRelevantAppFromAppInstance(SPApp.GetRelevantAppFromAppInstanceForUpgrade), new SPApp.OnDownloadCompletion(SPApp.OnDownloadCompletionUpgrade));
			}
		}

		// Token: 0x06004071 RID: 16497 RVA: 0x0020540C File Offset: 0x0020360C
		private static void LoadAndInstallCallback(object state)
		{
			SPApp.AppDownloadContext appDownloadContext = (SPApp.AppDownloadContext)state;
			using (new SPAsyncThreadDiagnosticsContext(appDownloadContext.CurrentState))
			{
				SPApp.DownloadApp(appDownloadContext, new SPApp.HasOperationAlreadyBegun(SPApp.HasInstallOperationAlreadyBegun), new SPApp.GetRelevantAppFromAppInstance(SPApp.GetRelevantAppFromAppInstanceForInstall), new SPApp.OnDownloadCompletion(SPApp.OnDownloadCompletionInstall));
			}
		}

		// Token: 0x06004072 RID: 16498 RVA: 0x00205474 File Offset: 0x00203674
		private static void DownloadApp(SPApp.AppDownloadContext downloadInfo, SPApp.HasOperationAlreadyBegun hasOperationAlreadyBegun, SPApp.GetRelevantAppFromAppInstance getRelevantAppFromAppInstance, SPApp.OnDownloadCompletion onDownloadCompletion)
		{
			SPAppInstance appInstance = downloadInfo.AppInstance;
			Stream stream = downloadInfo.DownloadStream;
			long expectedSize = downloadInfo.ExpectedSize;
			Guid webId = appInstance.WebId;
			SPApp app = downloadInfo.App;
			Guid guid = appInstance.SiteId;
			try
			{
				using (SPSite spsite = new SPSite(guid))
				{
					try
					{
						using (spsite.OpenWeb(webId))
						{
							using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPApp: LoadAndInstallCallback - SiteId '{0}'", new object[] { guid })))
							{
								TemporaryDirectory temporaryDirectory = SPAppFileSystemUtility.ElevateToCreateAndEnsureTemporaryDirectory();
								try
								{
									ULS.SendTraceTag(1372376U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Ready to read app stream.");
									string text = Path.Combine(temporaryDirectory.FullPath, "app.spapp");
									ULS.SendTraceTag(2152328U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPApp: DownloadApp: Downloading the app cab to '{0}'.", new object[] { text });
									SPApp.MonitoredStreamToDiskWithReporting(stream, text, expectedSize, app, spsite.SqlSession);
									stream = null;
									if (SPAppSignatureVerification.IsAppPackageSignatureVerificationEnabled())
									{
										ULS.SendTraceTag(1410595U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPApp: DownloadApp: Package signature verification is enabled. Checking the signature.");
										if (!SPAppSignatureVerification.IsAppPackageSignatureValid(text))
										{
											ULS.SendTraceTag(1410624U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "SPApp: DownloadApp: The package '{0}' failed signature validation.", new object[] { text });
											throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_InvalidAppPackageSignature", new object[0]));
										}
										ULS.SendTraceTag(1410625U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPApp: DownloadApp: The package '{0}' passed signature validation.", new object[] { text });
									}
									else
									{
										ULS.SendTraceTag(2152329U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPApp: DownloadApp: Package signature verification is disabled. Skipping signature validation.");
									}
									string text2 = Path.Combine(temporaryDirectory.FullPath, "cab");
									SPAppFileSystemUtility.ElevateToExtractCab(text, text2);
									string[] array = SPAppFileSystemUtility.ElevateToGetFilesInDirectory(text2);
									if (array.Count<string>() != 1)
									{
										ULS.SendTraceTag(1410626U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "SPApp: DownloadApp: The package '{0}' contained more than one file.", new object[] { text });
										throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_SignedPackageWrongNumberOfFiles", new object[]
										{
											1,
											array.Count<string>()
										}));
									}
									string text3 = array.First<string>();
									SPApp.ValidateAndCommitPackage(spsite, app, text3);
								}
								finally
								{
									SPAppFileSystemUtility.ElevateToDisposeTempDir(temporaryDirectory);
								}
							}
						}
						SPApp.OperateOnCompletedDownload(spsite.ID, appInstance.Id, false, hasOperationAlreadyBegun, getRelevantAppFromAppInstance, onDownloadCompletion);
					}
					catch (Exception ex)
					{
						try
						{
							ULS.SendTraceTag(1372377U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Exception while downloading asynchronously: {0}", new object[] { ex.ToString() });
							SprocWrappers.InvalidatePackage(spsite.SqlSession, app.GetFingerprint(), spsite.ID);
						}
						catch (Exception ex2)
						{
							ULS.SendTraceTag(1372378U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Exception while handling async download exception: {0}", new object[] { ex2.ToString() });
						}
					}
				}
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(2427077U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Exception while opening site to download asynchronously: {0}", new object[] { ex3.ToString() });
			}
			finally
			{
				if (stream != null)
				{
					stream.Dispose();
				}
			}
		}

		// Token: 0x06004073 RID: 16499 RVA: 0x0020586C File Offset: 0x00203A6C
		private static void ValidateAndCommitPackage(SPSite site, SPApp app, string uncabbedAppFilePath)
		{
			byte[] array = app.GetFingerprint();
			byte[] array2 = SPApp.GetFingerprint(uncabbedAppFilePath);
			for (int i = 0; i < 64; i++)
			{
				if (array2[i] != array[i])
				{
					ULS.SendTraceTag(4814082U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "ValidateAndCommitPackage: Calculated fingerprint does not match app fingerprint.  Expected fingerprint: {0}  Calculated fingerprint: {1}", new object[]
					{
						Convert.ToBase64String(array),
						Convert.ToBase64String(array2)
					});
					throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_BadFingerprint", new object[0]));
				}
			}
			using (Stream stream = SPAppFileSystemUtility.ElevateToReadStream(uncabbedAppFilePath))
			{
				using (SPAppPackage spappPackage = (SPAppPackage)SPPackageFactory.CreatePackage(stream))
				{
					SPApp.AppPackageInfo appPackageInfo = SPApp.GetAppPackageInfo(spappPackage);
					if (!app.Version.Equals(appPackageInfo.Version))
					{
						throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_BadVersion", new object[0]));
					}
					if (!app.ProductId.Equals(appPackageInfo.ProductId))
					{
						throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_BadProductId", new object[0]));
					}
					using (Stream stream2 = spappPackage.AppManifest.GetStream())
					{
						using (FileStream fileStream = SPAppFileSystemUtility.ElevateToReadStream(uncabbedAppFilePath))
						{
							SprocWrappers.CommitAppResources(site.SqlSession, site.ID, array, appPackageInfo.ResourceEntries);
							SprocWrappers.CommitPackage(site.SqlSession, array, fileStream, site.ID, appPackageInfo.Title, appPackageInfo.TitleToken, stream2);
						}
					}
				}
			}
		}

		// Token: 0x06004074 RID: 16500 RVA: 0x00205A28 File Offset: 0x00203C28
		private static SPApp CreateAppAndCommitPackage(SqlSession session, byte[] fingerprint, string path, Guid siteId, string assetId, string contentMarket, SPAppSource source, bool throwIfClientSolution)
		{
			SPApp spapp2;
			using (Stream stream = SPAppFileSystemUtility.ElevateToReadStream(path))
			{
				using (SPAppPackage spappPackage = (SPAppPackage)SPPackageFactory.CreatePackage(stream))
				{
					if (throwIfClientSolution && spappPackage.AppManifest.IsClientSideSolution)
					{
						throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "ClientSideSolutionsCannotBeUsed", new object[0]));
					}
					SPApp.AppPackageInfo appPackageInfo = SPApp.GetAppPackageInfo(spappPackage);
					using (Stream stream2 = spappPackage.AppManifest.GetStream())
					{
						using (FileStream fileStream = SPAppFileSystemUtility.ElevateToReadStream(path))
						{
							string text = null;
							SPApp spapp = SprocWrappers.CreateApp(session, fingerprint, siteId, appPackageInfo.ProductId, appPackageInfo.Version, appPackageInfo.Title, contentMarket, assetId, source, text);
							SprocWrappers.CommitPackage(session, fingerprint, fileStream, siteId, appPackageInfo.Title, appPackageInfo.TitleToken, stream2);
							SprocWrappers.CommitAppResources(session, siteId, fingerprint, appPackageInfo.ResourceEntries);
							spapp = SprocWrappers.GetAppBySourceInfoId(session, siteId, spapp.SourceInfoId);
							spapp2 = spapp;
						}
					}
				}
			}
			return spapp2;
		}

		// Token: 0x06004075 RID: 16501 RVA: 0x00205B54 File Offset: 0x00203D54
		internal byte[] GetFingerprint()
		{
			return (byte[])this.fingerprint.Clone();
		}

		// Token: 0x06004076 RID: 16502 RVA: 0x00205B66 File Offset: 0x00203D66
		internal Guid Install(SPAppInstance instance, SPWeb web, string oauthAppId, bool alwaysOverwrite)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			return this.Install(instance, web, oauthAppId, alwaysOverwrite, false);
		}

		// Token: 0x06004077 RID: 16503 RVA: 0x00205B82 File Offset: 0x00203D82
		public Guid CreateAppInstance(SPWeb web)
		{
			return this.CreateAppInstance(web, CultureInfo.InvariantCulture);
		}

		// Token: 0x06004078 RID: 16504 RVA: 0x00205B90 File Offset: 0x00203D90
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
			if (site.ID != this.siteId)
			{
				throw new ArgumentException("The specified URL is not in the same Site Collection as this App");
			}
			SPAppAdministrationSecurityContext.DemandInstallRights(web);
			if (web.IsAppWeb)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_NoAppsInsideApps", new object[0]));
			}
			SPSiteSubscription siteSubscription = site.SiteSubscription;
			Guid guid = Guid.Empty;
			if (siteSubscription != null)
			{
				guid = siteSubscription.Id.Id;
			}
			SPUser currentUser = web.CurrentUser;
			if (currentUser == null)
			{
				Exception ex = new ArgumentException("web.CurrentUser is null.");
				ULS.SendExceptionTag(3213390U, ULSCat.msoulscat_WSS_AppDeployment, ex);
				throw ex;
			}
			SPAppAdministrationSecurityContext.ThrowIfSystemAccountIsNotAllowedAppOperations(currentUser);
			if (installationLocale.LCID != CultureInfo.InvariantCulture.LCID)
			{
				SPAppInstallationLocaleSettings spappInstallationLocaleSettings = new SPAppInstallationLocaleSettings(installationLocale.LCID);
				if (!spappInstallationLocaleSettings.IsInstalled(web))
				{
					throw new SPException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_NoLanguagePackSupportsAppInstallationLocale", new object[0]), new object[] { installationLocale.Name }));
				}
			}
			return SprocWrappers.CreateAppInstance(site.SqlSession, this.fingerprint, web.ID, site.ID, guid, this.SourceInfoId, currentUser, installationLocale.LCID, this.productId, this.version);
		}

		// Token: 0x06004079 RID: 16505 RVA: 0x00205D03 File Offset: 0x00203F03
		internal Guid Uninstall(SPAppInstance instance, SPWeb web)
		{
			return this.Install(instance, web, null, false, true);
		}

		// Token: 0x0600407A RID: 16506 RVA: 0x00205D10 File Offset: 0x00203F10
		internal Guid Recycle(SPAppInstance instance, SPWeb web)
		{
			SPAppAdministrationSecurityContext.DemandInstallRights(web);
			SPGraph<SPAppDeploymentGroup> deploymentGroups = SPApp.GetDeploymentGroups(web.Site.SqlSession, this.siteId, instance.Id);
			SPAppTaskTree spappTaskTree = new SPAppRecycleTaskTree(deploymentGroups);
			SPAppJobOperation spappJobOperation = SPAppJobOperation.Recycle;
			Guid guid = SPApp.RegisterTasksAndDependencies(web.Site.SqlSession, spappTaskTree.GetTasks(), spappTaskTree.GetDependencies(), this.siteId, instance.Id, spappJobOperation, web.CurrentUser);
			SPApp.CommitJob(web.Site.SqlSession, guid, this.siteId, web.Site.ContentDatabase.Id, SPAppJobOperation.Recycle, instance, null);
			return guid;
		}

		// Token: 0x0600407B RID: 16507 RVA: 0x00205DA4 File Offset: 0x00203FA4
		internal Guid RestoreFromRecycleBin(SPAppInstance instance, SPWeb web)
		{
			SPAppAdministrationSecurityContext.DemandInstallRights(web);
			IList<SPAppInstance> appInstancesByProductId = SPAppCatalog.GetAppInstancesByProductId(web, this.ProductId);
			foreach (SPAppInstance spappInstance in appInstancesByProductId)
			{
				if (spappInstance.Status != SPAppInstanceStatus.Recycled)
				{
					throw new SPException(SPResource.GetString("RecycleBinAppRestoreConflict", new object[] { instance.Title }), -2147024713);
				}
			}
			SPGraph<SPAppDeploymentGroup> deploymentGroups = SPApp.GetDeploymentGroups(web.Site.SqlSession, this.siteId, instance.Id);
			SPAppTaskTree spappTaskTree = new SPAppRestoreFromRecycleBinTaskTree(deploymentGroups);
			SPAppJobOperation spappJobOperation = SPAppJobOperation.RestoreFromRecycleBin;
			Guid guid = SPApp.RegisterTasksAndDependencies(web.Site.SqlSession, spappTaskTree.GetTasks(), spappTaskTree.GetDependencies(), this.siteId, instance.Id, spappJobOperation, web.CurrentUser);
			SPApp.CommitJob(web.Site.SqlSession, guid, this.siteId, web.Site.ContentDatabase.Id, SPAppJobOperation.RestoreFromRecycleBin, instance, null);
			return guid;
		}

		// Token: 0x0600407C RID: 16508 RVA: 0x00205EB8 File Offset: 0x002040B8
		private static SPGraph<SPAppDeploymentGroup> GetDeploymentGroups(SPApp.ReadPackage readPackage)
		{
			Stream stream = null;
			SPGraph<SPAppDeploymentGroup> spgraph;
			try
			{
				stream = readPackage();
				using (SPAppPackage spappPackage = (SPAppPackage)SPPackageFactory.CreatePackage(stream))
				{
					stream = null;
					spappPackage.CalculateDeploymentGroupFingerprints();
					SPGraph<SPAppDeploymentGroup> deploymentGroupsFromPackage = SPApp.GetDeploymentGroupsFromPackage(spappPackage);
					spgraph = deploymentGroupsFromPackage;
				}
			}
			finally
			{
				if (stream != null)
				{
					stream.Dispose();
				}
			}
			return spgraph;
		}

		// Token: 0x0600407D RID: 16509 RVA: 0x00205F44 File Offset: 0x00204144
		private static SPGraph<SPAppDeploymentGroup> GetDeploymentGroups(SqlSession session, Guid siteId, byte[] fingerprint)
		{
			return SPApp.GetDeploymentGroups(() => SprocWrappers.ReadPackage(session, fingerprint, siteId));
		}

		// Token: 0x0600407E RID: 16510 RVA: 0x00205FA0 File Offset: 0x002041A0
		private static SPGraph<SPAppDeploymentGroup> GetDeploymentGroups(SqlSession session, Guid siteId, Guid appInstanceId)
		{
			return SPApp.GetDeploymentGroups(() => SprocWrappers.ReadPackageForAppInstance(session, appInstanceId, siteId));
		}

		// Token: 0x0600407F RID: 16511 RVA: 0x00205FDC File Offset: 0x002041DC
		internal Stream GetPackage()
		{
			Stream stream;
			using (SPSite spsite = new SPSite(this.siteId))
			{
				SPAppAdministrationSecurityContext.DemandPackageManagementRights();
				SqlSession sqlSession = spsite.SqlSession;
				stream = SprocWrappers.ReadPackage(sqlSession, this.fingerprint, this.siteId);
			}
			return stream;
		}

		// Token: 0x06004080 RID: 16512 RVA: 0x00206034 File Offset: 0x00204234
		internal SPAppManifest GetAppManifest(SPWeb web)
		{
			SPAppAdministrationSecurityContext.DemandReadRights(web);
			return SPAppManifest.Create(SprocWrappers.ReadManifest(web.Site.SqlSession, this.fingerprint, this.siteId));
		}

		// Token: 0x06004081 RID: 16513 RVA: 0x00206060 File Offset: 0x00204260
		internal List<Uri> GetRemoteEndpoints(SPWeb web)
		{
			SPAppManifest appManifest = this.GetAppManifest(web);
			return appManifest.RemoteEndpoints;
		}

		// Token: 0x06004082 RID: 16514 RVA: 0x0020607B File Offset: 0x0020427B
		internal static SPApp SideLoadPackage(Stream packageStream, SPSite site, SPAppSource source, string assetId, string contentMarket)
		{
			SPAppAdministrationSecurityContext.DemandPackageManagementRights();
			return SPApp.CreateAppUsingPackageMetadata(packageStream, site.RootWeb, source, false, assetId, contentMarket, true);
		}

		// Token: 0x06004083 RID: 16515 RVA: 0x00206094 File Offset: 0x00204294
		private Guid Install(SPAppInstance instance, SPWeb web, string oauthAppId, bool alwaysOverwrite, bool isUninstall)
		{
			Guid guid2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPAppInstall", TaggingUtilities.ReserveTag(19018976U), TaggingUtilities.ReserveTag(19018977U), TaggingUtilities.ReserveTag(19018978U), SPLogType.Diagnostic, null))
			{
				if (alwaysOverwrite)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19018979U), "AlwaysOverwrite is not yet implemented", null);
					throw new InvalidOperationException("AlwaysOverwrite is not yet implemented");
				}
				if (this.IsDownloadInvalidated || !this.IsDownloadComplete)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19019008U), "The App package has not been downloaded.", null);
					throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_NotYetSuccessfullyDownloaded", new object[0]));
				}
				if (!web.Exists)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19019009U), "The specified web does not exist.", null);
					throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_WebDoesNotExist", new object[0]));
				}
				if (!isUninstall)
				{
					if (DarkDeploymentUtility.IsFeatureEnabledEx(ExpFeatureId.SPPPLATRemoveAppsFromRecycleBinWhenInstalling, null))
					{
						this.RemoveFromFirstRecycleBin(web, instance.App.ProductId, spreliabilityMonitor);
						this.RemoveFromSecondRecycleBin(web, instance.App.ProductId, spreliabilityMonitor);
					}
					SPAppManifest appManifest = this.GetAppManifest(web);
					if (instance.InstallationLocaleSettings.LocaleId != CultureInfo.InvariantCulture.LCID)
					{
						ULS.SendTraceTag(2470618U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "App Installation locale {0} was set before Install.", new object[] { instance.InstallationLocaleSettings.LocaleId });
						if (appManifest.SupportedLanguages.Count > 0 && !instance.InstallationLocaleSettings.IsSupportedByApp(appManifest.SupportedLanguages))
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19019010U), "App Installation locale not present in app manifest.", new Dictionary<string, object> { 
							{
								"LocaleId",
								instance.InstallationLocaleSettings.LocaleId
							} });
							ULS.SendTraceTag(2470619U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "App Installation locale {0} not present in app manifest.", new object[] { instance.InstallationLocaleSettings.LocaleId });
							throw new SPException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_AppInstallationLocaleNotSupported", new object[0]), new object[] { instance.InstallationLocaleSettings.CultureNameInvariant }));
						}
					}
					else
					{
						int num = SPAppInstallationLocaleSettings.CalculateEffectiveAppInstallationLocaleLcid(web, appManifest.SupportedLanguages);
						using (SPSite spsite = new SPSite(this.siteId))
						{
							SprocWrappers.UpdateAppInstanceInstallationLocaleId(spsite.SqlSession, num, this.SiteId, instance.Id);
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
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19019011U), ex, null);
					throw;
				}
				SqlSession sqlSession = web.Site.SqlSession;
				if (!isUninstall && string.IsNullOrEmpty(oauthAppId))
				{
					instance.EnsureOAuthAppId(web);
				}
				Guid guid = SPApp.InstallNoPermissionCheck(instance, isUninstall, web.Site.ID, sqlSession, web.Site.ContentDatabase.Id, web.CurrentUser, web);
				spreliabilityMonitor.Success(null);
				guid2 = guid;
			}
			return guid2;
		}

		// Token: 0x06004084 RID: 16516 RVA: 0x00206458 File Offset: 0x00204658
		private void RemoveFromFirstRecycleBin(SPWeb web, Guid productId, SPReliabilityMonitor monitor)
		{
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.ViewPages))
			{
				this.RemoveAllInstancesFromRecycleBin(web, productId, SPRecycleBinItemState.FirstStageRecycleBin, (SPWeb w, SPRecycleBinQuery q) => w.GetRecycleBinItems(q), delegate(SPWeb w, List<Guid> l)
				{
					w.RecycleBin.Delete(l.ToArray());
				}, monitor);
			}
		}

		// Token: 0x06004085 RID: 16517 RVA: 0x002064D4 File Offset: 0x002046D4
		private void RemoveFromSecondRecycleBin(SPWeb web, Guid productId, SPReliabilityMonitor monitor)
		{
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.ViewPages | SPBasePermissions.ManageWeb | SPBasePermissions.UseRemoteAPIs | SPBasePermissions.EnumeratePermissions))
			{
				this.RemoveAllInstancesFromRecycleBin(web, productId, SPRecycleBinItemState.SecondStageRecycleBin, new Func<SPWeb, SPRecycleBinQuery, SPRecycleBinItemCollection>(this.GetSiteRecycleBinAsSystemAccount), new Action<SPWeb, List<Guid>>(this.DeleteSiteRecycleBinItems), monitor);
			}
		}

		// Token: 0x06004086 RID: 16518 RVA: 0x0020654C File Offset: 0x0020474C
		private SPRecycleBinItemCollection GetSiteRecycleBinAsSystemAccount(SPWeb web, SPRecycleBinQuery query)
		{
			SPRecycleBinItemCollection items = null;
			SPSecurity.RunWithElevatedSiteAndWeb(web, delegate(SPSite s, SPWeb w)
			{
				items = s.GetRecycleBinItems(query);
			});
			return items;
		}

		// Token: 0x06004087 RID: 16519 RVA: 0x002065A8 File Offset: 0x002047A8
		private void DeleteSiteRecycleBinItems(SPWeb web, List<Guid> items)
		{
			using (new SPSecurity.SuppressFarmAdminCheckInScope())
			{
				SPSecurity.RunWithElevatedSiteAndWeb(web, delegate(SPSite s, SPWeb w)
				{
					s.RecycleBin.Delete(items.ToArray(), w, true);
				});
			}
		}

		// Token: 0x06004088 RID: 16520 RVA: 0x00206600 File Offset: 0x00204800
		private void RemoveAllInstancesFromRecycleBin(SPWeb web, Guid productId, SPRecycleBinItemState recycleBinState, Func<SPWeb, SPRecycleBinQuery, SPRecycleBinItemCollection> queryRecycleBin, Action<SPWeb, List<Guid>> deleteFromRecycleBin, SPReliabilityMonitor monitor)
		{
			try
			{
				HashSet<Guid> hashSet = new HashSet<Guid>();
				Dictionary<Guid, Guid> dictionary = new Dictionary<Guid, Guid>();
				List<Guid> list = new List<Guid>();
				int num = 1000;
				int maxAppInstancesBatchSize = SPAppCatalog.MaxAppInstancesBatchSize;
				SPRecycleBinQuery sprecycleBinQuery = new SPRecycleBinQuery();
				sprecycleBinQuery.ItemState = recycleBinState;
				sprecycleBinQuery.RowLimit = num;
				SPRecycleBinItemCollection sprecycleBinItemCollection;
				do
				{
					sprecycleBinItemCollection = queryRecycleBin(web, sprecycleBinQuery);
					foreach (object obj in sprecycleBinItemCollection)
					{
						SPRecycleBinItem sprecycleBinItem = (SPRecycleBinItem)obj;
						if (sprecycleBinItem.ItemType == SPRecycleBinItemType.App && web.ID.Equals(sprecycleBinItem.WebId))
						{
							Guid guid = Guid.Parse(sprecycleBinItem.LeafName);
							if (!hashSet.Contains(guid))
							{
								hashSet.Add(guid);
								dictionary.Add(guid, sprecycleBinItem.ID);
							}
							if (hashSet.Count >= maxAppInstancesBatchSize)
							{
								this.AddRecycleBinItemsToDeleteFilteredByAppId(web, productId, hashSet, dictionary, list);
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
									ULS.SendTraceTag(17856148U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Deleting existing app instances from recycle bin. App ProductId: '{0}', number of instances: '{1}', Recycle Bin: '{2}'.", new object[] { productId, list.Count, recycleBinState });
									deleteFromRecycleBin(web, list);
									list.Clear();
								}
							}
						}
					}
					sprecycleBinQuery.ItemCollectionPosition = sprecycleBinItemCollection.ItemCollectionPosition;
				}
				while (sprecycleBinItemCollection.Count == num);
				this.AddRecycleBinItemsToDeleteFilteredByAppId(web, productId, hashSet, dictionary, list);
				if (list.Count > 0)
				{
					SPUserEngagement.WriteLog("DeleteRecycleBinAppsCausedByAppInstall", new Dictionary<string, object>
					{
						{ "ProductId", productId },
						{ "NumberInstances", list.Count },
						{ "RecycleBin", recycleBinState }
					});
					ULS.SendTraceTag(19776582U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Deleting existing app instances from recycle bin. App ProductId: '{0}', number of instances: '{1}', Recycle Bin: '{2}'.", new object[] { productId, list.Count, recycleBinState });
					deleteFromRecycleBin(web, list);
				}
			}
			catch (Exception ex)
			{
				monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19019012U), ex, new Dictionary<string, object>
				{
					{ "ProductId", productId },
					{ "RecycleBin", recycleBinState }
				});
				ULS.SendTraceTag(17856149U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Problem checking existing app in recycle bin. App id: '{0}', Recycle Bin: '{1}', Exception: {2}", new object[] { productId, recycleBinState, ex });
				throw;
			}
		}

		// Token: 0x06004089 RID: 16521 RVA: 0x00206938 File Offset: 0x00204B38
		private void AddRecycleBinItemsToDeleteFilteredByAppId(SPWeb web, Guid productId, IEnumerable<Guid> appInstanceIdsToRequest, Dictionary<Guid, Guid> appInstanceIdToRecycleBinItemId, List<Guid> recycleBinItemIdsToDelete)
		{
			Guid[] array = appInstanceIdsToRequest.ToArray<Guid>();
			IList<SPAppInstance> appInstancesByIds = SPAppCatalog.GetAppInstancesByIds(web.Site, array);
			foreach (SPAppInstance spappInstance in appInstancesByIds)
			{
				if (productId.Equals(spappInstance.App.ProductId))
				{
					recycleBinItemIdsToDelete.Add(appInstanceIdToRecycleBinItemId[spappInstance.Id]);
				}
			}
		}

		// Token: 0x0600408A RID: 16522 RVA: 0x002069B8 File Offset: 0x00204BB8
		internal static IList<Tuple<Guid, Guid>> SuperuserDetectOrphans(SqlSession session, Guid contentDatabaseId)
		{
			SPAppAdministrationSecurityContext.DemandFarmAdminRights();
			IList<Tuple<Guid, Guid>> list;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "App Orphan Detection - Database: {0}", new object[] { contentDatabaseId })))
			{
				ULS.SendTraceTag(2242651U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Starting orphan App detection on content database {0}.", new object[] { contentDatabaseId });
				IList<Tuple<Guid, Guid>> orphanedAppInstances = SprocWrappers.GetOrphanedAppInstances(session, contentDatabaseId, CultureInfo.CurrentUICulture.LCID);
				foreach (Tuple<Guid, Guid> tuple in orphanedAppInstances)
				{
					ULS.SendTraceTag(2242652U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "App instance with id {0} on site id {1} is an orphan.", new object[] { tuple.Item2, tuple.Item1 });
				}
				list = orphanedAppInstances;
			}
			return list;
		}

		// Token: 0x0600408B RID: 16523 RVA: 0x00206AC4 File Offset: 0x00204CC4
		internal static IList<SPAppInstance> SuperuserUninstallOrphans(SqlSession session, Guid contentDatabaseId, out IList<bool> uninstalling)
		{
			IList<Tuple<Guid, Guid>> list = SPApp.SuperuserDetectOrphans(session, contentDatabaseId);
			IList<SPAppInstance> list2 = new List<SPAppInstance>(list.Count);
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "App Orphan CleanUp - Database: {0}", new object[] { contentDatabaseId })))
			{
				foreach (Tuple<Guid, Guid> tuple in list)
				{
					SPAppInstance spappInstance;
					if (SprocWrappers.TryGetAppInstanceBySiteAndAppInstanceId(session, tuple.Item1, tuple.Item2, CultureInfo.CurrentUICulture.LCID, out spappInstance))
					{
						list2.Add(spappInstance);
					}
					else
					{
						ULS.SendTraceTag(2482979U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Orphan app instance with id {0} on site {1} doesn't exist.", new object[] { tuple.Item2, tuple.Item1 });
					}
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
							SPAppInstance spappInstance2 = list2[i];
							uninstalling[i] = SPApp.SuperuserRemoveOprhan(session, contentDatabaseId, spappInstance2);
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
			}
			return list2;
		}

		// Token: 0x0600408C RID: 16524 RVA: 0x00206C64 File Offset: 0x00204E64
		private static bool SuperuserRemoveOprhan(SqlSession session, Guid contentDatabaseId, SPAppInstance orphan)
		{
			bool flag;
			try
			{
				switch (orphan.Status)
				{
				default:
					flag = false;
					break;
				case SPAppInstanceStatus.Installing:
					ULS.SendTraceTag(2242655U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Cancelling install of orphan app instance with id '{0}' on site '{1}' (InError = {2}).", new object[] { orphan.Id, orphan.SiteId, orphan.InError });
					orphan.CancelAllJobs();
					flag = true;
					break;
				case SPAppInstanceStatus.Uninstalling:
				case SPAppInstanceStatus.Canceling:
					ULS.SendTraceTag(2242654U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Orphan app instance with id '{0}' on site '{1}' is already uninstalling (InError = {2}).", new object[] { orphan.Id, orphan.SiteId, orphan.InError });
					if (orphan.InError)
					{
						orphan.RetryAllJobs();
					}
					flag = true;
					break;
				case SPAppInstanceStatus.Installed:
				case SPAppInstanceStatus.Disabled:
					ULS.SendTraceTag(2242656U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Uninstalling orphan app instance with id '{0}' on site '{1}'.", new object[] { orphan.Id, orphan.SiteId });
					SPApp.SuperuserUninstall(orphan, orphan.SiteId, session, contentDatabaseId);
					flag = true;
					break;
				case SPAppInstanceStatus.Upgrading:
				case SPAppInstanceStatus.UpgradeCanceling:
				case SPAppInstanceStatus.Disabling:
				case SPAppInstanceStatus.SecretRolling:
					ULS.SendTraceTag(2242657U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Orphan app instance '{0}' on site '{1}' is in transient state '{2}'. Try to uninstall again later.", new object[] { orphan.Id, orphan.SiteId, orphan.Status });
					flag = false;
					break;
				case SPAppInstanceStatus.Initialized:
					ULS.SendTraceTag(19792734U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Deleting orphan app instance with id '{0}' on site '{1}'.", new object[] { orphan.Id, orphan.SiteId });
					orphan.SuperuserDelete(session);
					flag = true;
					break;
				}
			}
			catch (InvalidOperationException ex)
			{
				ULS.SendTraceTag(2242658U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Failed to handle orphan app instance '{0}' on site '{1}' is state '{2}', InError = {3}. Try to uninstall again later. Error: {4}", new object[]
				{
					orphan.Id,
					orphan.SiteId,
					orphan.Status,
					orphan.InError,
					ex.ToString()
				});
				flag = false;
			}
			catch (SPException ex2)
			{
				ULS.SendTraceTag(2242659U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Failed to handle orphan app instance '{0}' on site '{1}' is state '{2}', InError = {3}. Try to uninstall again later. Error: {4}", new object[]
				{
					orphan.Id,
					orphan.SiteId,
					orphan.Status,
					orphan.InError,
					ex2.ToString()
				});
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600408D RID: 16525 RVA: 0x00206F78 File Offset: 0x00205178
		internal static void SuperuserUninstallEntireSite(Guid siteId, SqlSession session, Guid contentDatabaseId)
		{
			List<Guid> list;
			List<Guid> list2;
			SprocWrappers.GetInstalledAppInstanceIdsAndWebIdsForSite(session, siteId, out list, out list2);
			for (int i = 0; i < list.Count; i++)
			{
				SPAppInstance appInstanceById = SprocWrappers.GetAppInstanceById(session, siteId, list2[i], list[i], Thread.CurrentThread.CurrentUICulture.LCID);
				SPApp.SuperuserUninstall(appInstanceById, appInstanceById.SiteId, session, contentDatabaseId);
			}
		}

		// Token: 0x0600408E RID: 16526 RVA: 0x00206FD5 File Offset: 0x002051D5
		internal static Guid SuperuserUninstall(SPAppInstance instance, Guid siteId, SqlSession session, Guid contentDatabaseId)
		{
			SPAppAdministrationSecurityContext.DemandFarmAdminRights();
			return SPApp.InstallNoPermissionCheck(instance, true, siteId, session, contentDatabaseId, null, null);
		}

		// Token: 0x0600408F RID: 16527 RVA: 0x00206FE8 File Offset: 0x002051E8
		private static Guid InstallNoPermissionCheck(SPAppInstance instance, bool isUninstall, Guid siteId, SqlSession session, Guid contentDatabaseId, SPUser jobCreator, SPWeb web)
		{
			SPGraph<SPAppDeploymentGroup> deploymentGroups = SPApp.GetDeploymentGroups(session, siteId, instance.Id);
			SPAppTaskTree spappTaskTree;
			SPAppJobOperation spappJobOperation;
			if (isUninstall)
			{
				spappTaskTree = new SPAppUninstallTaskTree(deploymentGroups, instance);
				spappJobOperation = SPAppJobOperation.Uninstall;
			}
			else
			{
				spappTaskTree = new SPAppInstallTaskTree(deploymentGroups, instance);
				spappJobOperation = SPAppJobOperation.Install;
			}
			Guid guid = SPApp.RegisterTasksAndDependencies(session, spappTaskTree.GetTasks(), spappTaskTree.GetDependencies(), siteId, instance.Id, spappJobOperation, jobCreator);
			SPApp.CommitJob(session, guid, siteId, contentDatabaseId, spappJobOperation, instance, web);
			return guid;
		}

		// Token: 0x06004090 RID: 16528 RVA: 0x00207048 File Offset: 0x00205248
		internal Guid Upgrade(SPAppInstance instance, SPApp newVersion, bool adminOperationMode)
		{
			return SPApp.Upgrade(instance, instance.WebId, instance.SiteId, this, newVersion, adminOperationMode);
		}

		// Token: 0x06004091 RID: 16529 RVA: 0x00207060 File Offset: 0x00205260
		private static Guid Upgrade(SPAppInstance instance, Guid webId, Guid siteId, SPApp oldVersion, SPApp newVersion, bool adminOperationMode)
		{
			if (newVersion.IsDownloadInvalidated || !newVersion.IsDownloadComplete)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_NotYetSuccessfullyDownloaded", new object[0]));
			}
			if (oldVersion.Version.CompareTo(newVersion.Version) >= 0 || oldVersion.ProductId != newVersion.ProductId)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_OnlyUpgradeAscendingVersions", new object[0]), new object[] { oldVersion.Version, oldVersion.ProductId, newVersion.Version, newVersion.ProductId }));
			}
			Guid guid;
			using (SPSite spsite = new SPSite(siteId))
			{
				spsite.AdministratorOperationMode = adminOperationMode;
				using (SPWeb spweb = spsite.OpenWeb(webId))
				{
					SPAppManifest appManifest = newVersion.GetAppManifest(spweb);
					if (appManifest.SupportedLanguages.Count > 0 && !appManifest.SupportedLanguages.Contains(instance.InstallationLocaleSettings.LocaleId))
					{
						throw new SPException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_AppInstallationLocaleNotFoundInUpgradePackage", new object[0]), new object[] { instance.InstallationLocaleSettings.CultureNameInvariant }));
					}
					SPAppAdministrationSecurityContext.DemandInstallRights(spweb);
					SqlSession sqlSession = spsite.SqlSession;
					SPGraph<SPAppDeploymentGroup> deploymentGroups = SPApp.GetDeploymentGroups(sqlSession, spsite.ID, oldVersion.fingerprint);
					SPGraph<SPAppDeploymentGroup> deploymentGroups2 = SPApp.GetDeploymentGroups(sqlSession, spsite.ID, newVersion.fingerprint);
					guid = SPApp.Upgrade(sqlSession, deploymentGroups, deploymentGroups2, spsite.ID, instance, newVersion.SourceInfoId, spsite.ContentDatabase.Id, spweb.CurrentUser);
				}
			}
			return guid;
		}

		// Token: 0x06004092 RID: 16530 RVA: 0x00207240 File Offset: 0x00205440
		internal static Guid Upgrade(SqlSession session, SPGraph<SPAppDeploymentGroup> oldDeploymentGroups, SPGraph<SPAppDeploymentGroup> newDeploymentGroups, Guid siteId, SPAppInstance instance, Guid newSourceInfoId, Guid contentDatabaseId, SPUser jobCreator)
		{
			SPAppUpgradeTaskTree spappUpgradeTaskTree = new SPAppUpgradeTaskTree(oldDeploymentGroups, newDeploymentGroups, instance);
			ICollection<SPAppTask> tasks = spappUpgradeTaskTree.GetTasks();
			ICollection<Tuple<SPAppTask, SPAppTask>> dependencies = spappUpgradeTaskTree.GetDependencies();
			SPAppJobOperation spappJobOperation = SPAppJobOperation.Upgrade;
			Guid guid = SPApp.RegisterTasksAndDependencies(session, tasks, dependencies, siteId, instance.Id, spappJobOperation, jobCreator);
			SprocWrappers.SetAppInstanceSourceInfo(session, siteId, instance.Id, newSourceInfoId);
			SPApp.CommitJob(session, guid, siteId, contentDatabaseId, SPAppJobOperation.Upgrade, instance, null);
			return guid;
		}

		// Token: 0x06004093 RID: 16531 RVA: 0x002072A0 File Offset: 0x002054A0
		internal Guid Restore(SPAppInstance instance, SPWeb web, bool isDisable, SPUser jobCreator)
		{
			SPAppAdministrationSecurityContext.DemandInstallRights(web);
			Guid guid;
			try
			{
				guid = this.Restore(instance, web.Site.ContentDatabase, isDisable, jobCreator);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1401551U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Failed to create the {0} app job operation. InstanceId : {1}, SiteId : {2}, WebId : {3}. Exception: {4}", new object[]
				{
					isDisable ? "disable" : "restore",
					instance.Id,
					web.Site.ID,
					web.ID,
					ex.ToString()
				});
				throw;
			}
			return guid;
		}

		// Token: 0x06004094 RID: 16532 RVA: 0x00207348 File Offset: 0x00205548
		internal Guid SuperuserRestore(SPAppInstance instance, SPContentDatabase contentDatabase, bool isDisable)
		{
			SPAppAdministrationSecurityContext.DemandFarmAdminRights();
			Guid guid;
			try
			{
				guid = this.Restore(instance, contentDatabase, isDisable, null);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2762134U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Failed to create the {0} app job operation. InstanceId : {1}, SiteId : {2}. Exception: {3}", new object[]
				{
					isDisable ? "disable" : "restore",
					instance.Id,
					this.siteId,
					ex.ToString()
				});
				throw;
			}
			return guid;
		}

		// Token: 0x06004095 RID: 16533 RVA: 0x002073D0 File Offset: 0x002055D0
		private Guid Restore(SPAppInstance instance, SPContentDatabase contentDatabase, bool isDisable, SPUser jobCreator)
		{
			SqlSession sqlSession = contentDatabase.SqlSession;
			SPGraph<SPAppDeploymentGroup> deploymentGroups = SPApp.GetDeploymentGroups(sqlSession, this.siteId, this.fingerprint);
			SPAppTaskTree spappTaskTree = new SPAppRestoreTaskTree(deploymentGroups, isDisable);
			if (isDisable)
			{
				SPAppJobOperation spappJobOperation = SPAppJobOperation.Disable;
				Guid guid = SPApp.RegisterTasksAndDependencies(sqlSession, spappTaskTree.GetTasks(), spappTaskTree.GetDependencies(), this.siteId, instance.Id, spappJobOperation, jobCreator);
				SPApp.CommitJob(sqlSession, guid, this.siteId, contentDatabase.Id, spappJobOperation, instance, null);
				return guid;
			}
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_RestoreNotSupported", new object[0]));
		}

		// Token: 0x06004096 RID: 16534 RVA: 0x00207460 File Offset: 0x00205660
		internal Guid SecretRoll(SqlSession session, SPAppInstance instance, Guid contentDatabaseId, SPUser jobCreator, bool overwrite)
		{
			Guid guid2;
			try
			{
				SPAppAdministrationSecurityContext.DemandFarmAdminRights();
				List<SPAppDeploymentGroup> nodes = SPApp.GetDeploymentGroups(session, this.SiteId, this.fingerprint).Nodes;
				SPAppTaskTree spappTaskTree = new SPAppSecretRollTaskTree(nodes, instance.Id, this.SiteId, overwrite);
				if (spappTaskTree.GetTasks().Count > 0)
				{
					Guid guid = SPApp.RegisterTasksAndDependencies(session, spappTaskTree.GetTasks(), spappTaskTree.GetDependencies(), this.SiteId, instance.Id, SPAppJobOperation.SecretRoll, jobCreator);
					SPApp.CommitJob(session, guid, this.SiteId, contentDatabaseId, SPAppJobOperation.SecretRoll, instance, null);
					guid2 = guid;
				}
				else
				{
					guid2 = Guid.Empty;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(3463309U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Failed to update the client secret for AppInstanceId : {0}, SiteId : {1}, Exception : {2}", new object[]
				{
					instance.Id,
					this.SiteId,
					ex.ToString()
				});
				throw;
			}
			return guid2;
		}

		// Token: 0x06004097 RID: 16535 RVA: 0x0020754C File Offset: 0x0020574C
		private static Guid RegisterTasksAndDependencies(SqlSession session, ICollection<SPAppTask> tasks, ICollection<Tuple<SPAppTask, SPAppTask>> dependencies, Guid siteId, Guid instanceId, SPAppJobOperation operation, SPUser jobCreator)
		{
			Guid guid = SPApp.RegisterTasks(session, instanceId, siteId, tasks, operation, jobCreator);
			SPApp.RegisterDependencies(session, dependencies, siteId);
			return guid;
		}

		// Token: 0x06004098 RID: 16536 RVA: 0x00207574 File Offset: 0x00205774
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
				ULS.SendTraceTag(5293187U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPApp: CommitJob - Committing Job '{0}' with JobId '{1}' for App with InstanceId: '{2}', ProductId: '{3}', Title: '{4}', Source: '{5}', ContentMarket: '{6}' on SiteId : '{7}'", new object[]
				{
					jobOperation,
					jobId,
					instance.Id,
					instance.App.ProductId,
					instance.Title,
					instance.App.Source,
					instance.App.ContentMarket,
					siteId
				});
			}
			SprocWrappers.CommitJob(session, jobId, siteId);
			SPApp.ScheduleTimerJob(contentDatabaseId, web);
		}

		// Token: 0x06004099 RID: 16537 RVA: 0x002076AC File Offset: 0x002058AC
		private static SPGraph<SPAppDeploymentGroup> GetDeploymentGroupsFromPackage(SPAppPackage package)
		{
			return package.DeploymentGroups;
		}

		// Token: 0x0600409A RID: 16538 RVA: 0x002076B4 File Offset: 0x002058B4
		private static Guid RegisterTasks(SqlSession session, Guid originalAppInstanceId, Guid paramSiteId, ICollection<SPAppTask> tasks, SPAppJobOperation operation, SPUser jobCreator)
		{
			Guid guid2;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPApp: RegisterTasks - originalAppInstanceId '{0}', paramSiteId '{1}'", new object[] { originalAppInstanceId, paramSiteId })))
			{
				if (jobCreator != null)
				{
					SPAppAdministrationSecurityContext.ThrowIfSystemAccountIsNotAllowedAppOperations(jobCreator);
				}
				Guid guid = SprocWrappers.CreateJob(session, originalAppInstanceId, paramSiteId, operation, jobCreator);
				foreach (SPAppTask spappTask in tasks)
				{
					spappTask.Task.JobId = guid;
					SprocWrappers.RegisterTask(session, spappTask, paramSiteId);
				}
				guid2 = guid;
			}
			return guid2;
		}

		// Token: 0x0600409B RID: 16539 RVA: 0x00207774 File Offset: 0x00205974
		private static void RegisterDependencies(SqlSession session, ICollection<Tuple<SPAppTask, SPAppTask>> dependencies, Guid paramSiteId)
		{
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPApp: RegisterDependencies - paramSiteId '{0}'", new object[] { paramSiteId })))
			{
				foreach (Tuple<SPAppTask, SPAppTask> tuple in dependencies)
				{
					SprocWrappers.RegisterDependency(session, tuple.Item1, tuple.Item2, paramSiteId);
				}
			}
		}

		// Token: 0x0600409C RID: 16540 RVA: 0x00207808 File Offset: 0x00205A08
		internal static void ScheduleTimerJob(Guid contentDatabaseId, SPWeb web = null)
		{
			SPAppInstallationJobDefinition.ScheduleNow(contentDatabaseId, web);
		}

		// Token: 0x170011B7 RID: 4535
		// (get) Token: 0x0600409D RID: 16541 RVA: 0x00207811 File Offset: 0x00205A11
		internal Guid SiteId
		{
			get
			{
				return this.siteId;
			}
		}

		// Token: 0x170011B8 RID: 4536
		// (get) Token: 0x0600409E RID: 16542 RVA: 0x00207819 File Offset: 0x00205A19
		internal Guid SourceInfoId
		{
			get
			{
				return this.sourceInfoId;
			}
		}

		// Token: 0x170011B9 RID: 4537
		// (get) Token: 0x0600409F RID: 16543 RVA: 0x00207821 File Offset: 0x00205A21
		internal bool IsDownloadInvalidated
		{
			get
			{
				return this.downloadInvalidated;
			}
		}

		// Token: 0x170011BA RID: 4538
		// (get) Token: 0x060040A0 RID: 16544 RVA: 0x00207829 File Offset: 0x00205A29
		internal bool IsDownloadComplete
		{
			get
			{
				return this.downloadComplete;
			}
		}

		// Token: 0x170011BB RID: 4539
		// (get) Token: 0x060040A1 RID: 16545 RVA: 0x00207831 File Offset: 0x00205A31
		internal double DownloadProgress
		{
			get
			{
				return this.downloadProgress;
			}
		}

		// Token: 0x170011BC RID: 4540
		// (get) Token: 0x060040A2 RID: 16546 RVA: 0x00207839 File Offset: 0x00205A39
		[ClientCallableProperty]
		public string AssetId
		{
			get
			{
				return this.assetId;
			}
		}

		// Token: 0x170011BD RID: 4541
		// (get) Token: 0x060040A3 RID: 16547 RVA: 0x00207841 File Offset: 0x00205A41
		[ClientCallableProperty]
		public string ContentMarket
		{
			get
			{
				return this.contentMarket;
			}
		}

		// Token: 0x170011BE RID: 4542
		// (get) Token: 0x060040A4 RID: 16548 RVA: 0x00207849 File Offset: 0x00205A49
		[ClientCallableProperty]
		public string VersionString
		{
			get
			{
				return this.version.ToString();
			}
		}

		// Token: 0x170011BF RID: 4543
		// (get) Token: 0x060040A5 RID: 16549 RVA: 0x00207856 File Offset: 0x00205A56
		internal Version Version
		{
			get
			{
				return this.version;
			}
		}

		// Token: 0x170011C0 RID: 4544
		// (get) Token: 0x060040A6 RID: 16550 RVA: 0x0020785E File Offset: 0x00205A5E
		internal bool IsUpdateAvailable
		{
			get
			{
				return this.updateAvailable;
			}
		}

		// Token: 0x170011C1 RID: 4545
		// (get) Token: 0x060040A7 RID: 16551 RVA: 0x00207866 File Offset: 0x00205A66
		public SPAppSourceState SourceState
		{
			get
			{
				return this.sourceState;
			}
		}

		// Token: 0x170011C2 RID: 4546
		// (get) Token: 0x060040A8 RID: 16552 RVA: 0x0020786E File Offset: 0x00205A6E
		public Guid ProductId
		{
			get
			{
				return this.productId;
			}
		}

		// Token: 0x170011C3 RID: 4547
		// (get) Token: 0x060040A9 RID: 16553 RVA: 0x00207876 File Offset: 0x00205A76
		internal string CanonicalId
		{
			get
			{
				return SPObjectFactory.GetAppCanonicalId(this.SourceInfoId, this.SiteId);
			}
		}

		// Token: 0x170011C4 RID: 4548
		// (get) Token: 0x060040AA RID: 16554 RVA: 0x00207889 File Offset: 0x00205A89
		public Uri DefaultImageUrl
		{
			get
			{
				if (!string.IsNullOrEmpty(this.IconFallbackUrlAbsolute))
				{
					return new Uri(this.IconFallbackUrlAbsolute, UriKind.RelativeOrAbsolute);
				}
				return null;
			}
		}

		// Token: 0x170011C5 RID: 4549
		// (get) Token: 0x060040AB RID: 16555 RVA: 0x002078A6 File Offset: 0x00205AA6
		internal string IconFallbackUrlAbsolute
		{
			get
			{
				if (this.tempIconUrl != null)
				{
					return this.tempIconUrl;
				}
				return null;
			}
		}

		// Token: 0x060040AC RID: 16556 RVA: 0x002078B8 File Offset: 0x00205AB8
		internal static SPApp LoadAppWithRemoteChecks(SPWeb web, Stream appPackageStream)
		{
			SPAppSource spappSource;
			if (SPAppAdministrationSecurityContext.CheckIfInClientRequest())
			{
				spappSource = SPAppSource.RemoteObjectModel;
				SPAppAdministrationSecurityContext.DemandSiteIsRemoteDevelopmentEnabled(web.Site);
			}
			else
			{
				spappSource = SPAppSource.ObjectModel;
			}
			return SPApp.CreateAppUsingPackageMetadata(appPackageStream, web, spappSource, false, null, null, true);
		}

		// Token: 0x170011C6 RID: 4550
		// (get) Token: 0x060040AD RID: 16557 RVA: 0x002078EB File Offset: 0x00205AEB
		public SPAppSource Source
		{
			get
			{
				return this.source;
			}
		}

		// Token: 0x170011C7 RID: 4551
		// (get) Token: 0x060040AE RID: 16558 RVA: 0x002078F3 File Offset: 0x00205AF3
		internal DateTime LastDownloadProgressUpdateUtc
		{
			get
			{
				return this.lastDownloadProgressUpdateUtc;
			}
		}

		// Token: 0x060040AF RID: 16559 RVA: 0x002078FC File Offset: 0x00205AFC
		internal void RegisterAppDatabaseMetadata(SPAppInstance appInstance, SPWeb web, Guid serverReferenceId, string databaseName, string targetAppId, Guid appSiteId)
		{
			SqlSession sqlSession = web.Site.SqlSession;
			Task task = new SPDatabaseDeploymentGroup();
			task.AppInstanceId = appInstance.Id;
			task.SiteId = appSiteId;
			SprocWrappers.SetAppInstallationProperty(sqlSession, task, DatabaseDeploymentConstants.ServerReferenceId, serverReferenceId.ToString());
			SprocWrappers.SetAppInstallationProperty(sqlSession, task, DatabaseDeploymentConstants.DbName, databaseName);
			SprocWrappers.SetAppInstallationProperty(sqlSession, task, DatabaseDeploymentConstants.DatabaseCredentialsTargetAppId, targetAppId);
			SprocWrappers.SetAppDatabaseMetadata(sqlSession, appInstance.Id, databaseName, serverReferenceId, targetAppId, this.SiteId, this.Source);
		}

		// Token: 0x040029A3 RID: 10659
		internal const int FingerprintLength = 64;

		// Token: 0x040029A4 RID: 10660
		internal const string AppFileName = "app.spapp";

		// Token: 0x040029A5 RID: 10661
		internal const string SignedAppFileName = "app.cab";

		// Token: 0x040029A6 RID: 10662
		private byte[] fingerprint;

		// Token: 0x040029A7 RID: 10663
		private Guid siteId;

		// Token: 0x040029A8 RID: 10664
		private Guid productId;

		// Token: 0x040029A9 RID: 10665
		private Version version;

		// Token: 0x040029AA RID: 10666
		private string assetId;

		// Token: 0x040029AB RID: 10667
		private string contentMarket;

		// Token: 0x040029AC RID: 10668
		private bool updateAvailable;

		// Token: 0x040029AD RID: 10669
		private SPAppSourceState sourceState;

		// Token: 0x040029AE RID: 10670
		private bool downloadInvalidated;

		// Token: 0x040029AF RID: 10671
		private bool downloadComplete;

		// Token: 0x040029B0 RID: 10672
		private double downloadProgress;

		// Token: 0x040029B1 RID: 10673
		private Guid sourceInfoId;

		// Token: 0x040029B2 RID: 10674
		private string tempIconUrl;

		// Token: 0x040029B3 RID: 10675
		private SPAppSource source;

		// Token: 0x040029B4 RID: 10676
		private DateTime lastDownloadProgressUpdateUtc;

		// Token: 0x040029B5 RID: 10677
		internal static TimeSpan DownloadCompletionCallbackTimeout = new TimeSpan(0, 5, 0);

		// Token: 0x040029B6 RID: 10678
		internal static int DownloadCompletionSleepTime = 5000;

		// Token: 0x02000666 RID: 1638
		// (Invoke) Token: 0x060040B4 RID: 16564
		private delegate SPApp GetRelevantAppFromAppInstance(SPAppInstance instance);

		// Token: 0x02000667 RID: 1639
		// (Invoke) Token: 0x060040B8 RID: 16568
		private delegate bool HasOperationAlreadyBegun(SPAppInstance instance);

		// Token: 0x02000668 RID: 1640
		// (Invoke) Token: 0x060040BC RID: 16572
		private delegate void OnDownloadCompletion(SPAppInstance instance, SPApp app);

		// Token: 0x02000669 RID: 1641
		private class DownloadCompletionCallbackState
		{
			// Token: 0x060040BF RID: 16575 RVA: 0x0020799A File Offset: 0x00205B9A
			public DownloadCompletionCallbackState(Guid instanceId, Guid siteId, SPApp.GetRelevantAppFromAppInstance getRelevantAppFromAppInstance, SPApp.HasOperationAlreadyBegun hasOperationAlreadyBegun, SPApp.OnDownloadCompletion onDownloadCompletion, SPDiagnosticsState currentState)
			{
				this.InstanceId = instanceId;
				this.SiteId = siteId;
				this.GetRelevantAppFromAppInstance = getRelevantAppFromAppInstance;
				this.HasOperationAlreadyBegun = hasOperationAlreadyBegun;
				this.OnDownloadCompletion = onDownloadCompletion;
				this.CurrentState = currentState;
			}

			// Token: 0x170011C8 RID: 4552
			// (get) Token: 0x060040C0 RID: 16576 RVA: 0x002079CF File Offset: 0x00205BCF
			// (set) Token: 0x060040C1 RID: 16577 RVA: 0x002079D7 File Offset: 0x00205BD7
			public Guid InstanceId { get; private set; }

			// Token: 0x170011C9 RID: 4553
			// (get) Token: 0x060040C2 RID: 16578 RVA: 0x002079E0 File Offset: 0x00205BE0
			// (set) Token: 0x060040C3 RID: 16579 RVA: 0x002079E8 File Offset: 0x00205BE8
			public Guid SiteId { get; private set; }

			// Token: 0x170011CA RID: 4554
			// (get) Token: 0x060040C4 RID: 16580 RVA: 0x002079F1 File Offset: 0x00205BF1
			// (set) Token: 0x060040C5 RID: 16581 RVA: 0x002079F9 File Offset: 0x00205BF9
			public SPApp.GetRelevantAppFromAppInstance GetRelevantAppFromAppInstance { get; private set; }

			// Token: 0x170011CB RID: 4555
			// (get) Token: 0x060040C6 RID: 16582 RVA: 0x00207A02 File Offset: 0x00205C02
			// (set) Token: 0x060040C7 RID: 16583 RVA: 0x00207A0A File Offset: 0x00205C0A
			public SPApp.HasOperationAlreadyBegun HasOperationAlreadyBegun { get; private set; }

			// Token: 0x170011CC RID: 4556
			// (get) Token: 0x060040C8 RID: 16584 RVA: 0x00207A13 File Offset: 0x00205C13
			// (set) Token: 0x060040C9 RID: 16585 RVA: 0x00207A1B File Offset: 0x00205C1B
			public SPApp.OnDownloadCompletion OnDownloadCompletion { get; private set; }

			// Token: 0x170011CD RID: 4557
			// (get) Token: 0x060040CA RID: 16586 RVA: 0x00207A24 File Offset: 0x00205C24
			// (set) Token: 0x060040CB RID: 16587 RVA: 0x00207A2C File Offset: 0x00205C2C
			public SPDiagnosticsState CurrentState { get; private set; }
		}

		// Token: 0x0200066A RID: 1642
		private class AppPackageInfo
		{
			// Token: 0x060040CC RID: 16588 RVA: 0x00207A35 File Offset: 0x00205C35
			public AppPackageInfo(Version version, string title, string titleToken, Guid productId, IEnumerable<AppResourceEntry> resourceEntries)
			{
				this.version = version;
				this.title = title;
				this.titleToken = titleToken;
				this.productId = productId;
				this.resourceEntries = resourceEntries;
			}

			// Token: 0x170011CE RID: 4558
			// (get) Token: 0x060040CD RID: 16589 RVA: 0x00207A62 File Offset: 0x00205C62
			internal Version Version
			{
				get
				{
					return this.version;
				}
			}

			// Token: 0x170011CF RID: 4559
			// (get) Token: 0x060040CE RID: 16590 RVA: 0x00207A6A File Offset: 0x00205C6A
			internal string Title
			{
				get
				{
					return this.title;
				}
			}

			// Token: 0x170011D0 RID: 4560
			// (get) Token: 0x060040CF RID: 16591 RVA: 0x00207A72 File Offset: 0x00205C72
			internal string TitleToken
			{
				get
				{
					return this.titleToken;
				}
			}

			// Token: 0x170011D1 RID: 4561
			// (get) Token: 0x060040D0 RID: 16592 RVA: 0x00207A7A File Offset: 0x00205C7A
			internal Guid ProductId
			{
				get
				{
					return this.productId;
				}
			}

			// Token: 0x170011D2 RID: 4562
			// (get) Token: 0x060040D1 RID: 16593 RVA: 0x00207A82 File Offset: 0x00205C82
			internal IEnumerable<AppResourceEntry> ResourceEntries
			{
				get
				{
					return this.resourceEntries;
				}
			}

			// Token: 0x040029BF RID: 10687
			private Version version;

			// Token: 0x040029C0 RID: 10688
			private string title;

			// Token: 0x040029C1 RID: 10689
			private string titleToken;

			// Token: 0x040029C2 RID: 10690
			private Guid productId;

			// Token: 0x040029C3 RID: 10691
			private IEnumerable<AppResourceEntry> resourceEntries;
		}

		// Token: 0x0200066B RID: 1643
		private class AppDownloadContext
		{
			// Token: 0x060040D2 RID: 16594 RVA: 0x00207A8A File Offset: 0x00205C8A
			public AppDownloadContext(Stream downloadStream, SPAppInstance appInstance, long expectedSize, SPApp app, SPDiagnosticsState currentState)
			{
				this.downloadStream = downloadStream;
				this.appInstance = appInstance;
				this.expectedSize = expectedSize;
				this.app = app;
				this.currentState = currentState;
			}

			// Token: 0x170011D3 RID: 4563
			// (get) Token: 0x060040D3 RID: 16595 RVA: 0x00207AB7 File Offset: 0x00205CB7
			internal Stream DownloadStream
			{
				get
				{
					return this.downloadStream;
				}
			}

			// Token: 0x170011D4 RID: 4564
			// (get) Token: 0x060040D4 RID: 16596 RVA: 0x00207ABF File Offset: 0x00205CBF
			internal SPAppInstance AppInstance
			{
				get
				{
					return this.appInstance;
				}
			}

			// Token: 0x170011D5 RID: 4565
			// (get) Token: 0x060040D5 RID: 16597 RVA: 0x00207AC7 File Offset: 0x00205CC7
			internal long ExpectedSize
			{
				get
				{
					return this.expectedSize;
				}
			}

			// Token: 0x170011D6 RID: 4566
			// (get) Token: 0x060040D6 RID: 16598 RVA: 0x00207ACF File Offset: 0x00205CCF
			internal SPApp App
			{
				get
				{
					return this.app;
				}
			}

			// Token: 0x170011D7 RID: 4567
			// (get) Token: 0x060040D7 RID: 16599 RVA: 0x00207AD7 File Offset: 0x00205CD7
			internal SPDiagnosticsState CurrentState
			{
				get
				{
					return this.currentState;
				}
			}

			// Token: 0x040029C4 RID: 10692
			private Stream downloadStream;

			// Token: 0x040029C5 RID: 10693
			private SPAppInstance appInstance;

			// Token: 0x040029C6 RID: 10694
			private long expectedSize;

			// Token: 0x040029C7 RID: 10695
			private SPApp app;

			// Token: 0x040029C8 RID: 10696
			private SPDiagnosticsState currentState;
		}

		// Token: 0x0200066C RID: 1644
		// (Invoke) Token: 0x060040D9 RID: 16601
		private delegate Stream ReadPackage();
	}
}
