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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000675 RID: 1653
	[ClientCallableType(Name = "AppInstance", ServerTypeId = "{211A55DF-058B-4917-AC93-2B5E08B1A9FD}", FactoryType = typeof(SPObjectFactory), ObjectIdentityPropertyName = "CanonicalId", ScriptClientNamespace = "SP", ManagedClientNamespace = "Microsoft.SharePoint.Client")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPAppInstance
	{
		// Token: 0x0600411F RID: 16671 RVA: 0x00208F4C File Offset: 0x0020714C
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
			this.installationLocaleSettings = new SPAppInstallationLocaleSettings(installationLCID);
		}

		// Token: 0x06004120 RID: 16672 RVA: 0x0020900C File Offset: 0x0020720C
		internal static SPAppInstance GetById(Guid siteId, Guid webId, Guid instanceId)
		{
			SPAppInstance appInstanceById;
			using (SPSite spsite = new SPSite(siteId))
			{
				appInstanceById = SprocWrappers.GetAppInstanceById(spsite.SqlSession, siteId, webId, instanceId, Thread.CurrentThread.CurrentUICulture.LCID);
			}
			return appInstanceById;
		}

		// Token: 0x170011E6 RID: 4582
		// (get) Token: 0x06004121 RID: 16673 RVA: 0x0020905C File Offset: 0x0020725C
		internal int CreatorId
		{
			get
			{
				return this.creatorId;
			}
		}

		// Token: 0x170011E7 RID: 4583
		// (get) Token: 0x06004122 RID: 16674 RVA: 0x00209064 File Offset: 0x00207264
		internal SPAppInstallationLocaleSettings InstallationLocaleSettings
		{
			get
			{
				return this.installationLocaleSettings;
			}
		}

		// Token: 0x170011E8 RID: 4584
		// (get) Token: 0x06004123 RID: 16675 RVA: 0x0020906C File Offset: 0x0020726C
		[ClientCallableProperty]
		public Uri ImageUrl
		{
			get
			{
				if (!string.IsNullOrEmpty(this.IconUrlRelative))
				{
					return new Uri(this.IconUrlRelative, UriKind.Relative);
				}
				return null;
			}
		}

		// Token: 0x170011E9 RID: 4585
		// (get) Token: 0x06004124 RID: 16676 RVA: 0x00209089 File Offset: 0x00207289
		[ClientCallableProperty]
		public Uri ImageFallbackUrl
		{
			get
			{
				if (this.app != null && this.app.IconFallbackUrlAbsolute != null)
				{
					return new Uri(this.app.IconFallbackUrlAbsolute, UriKind.RelativeOrAbsolute);
				}
				return null;
			}
		}

		// Token: 0x170011EA RID: 4586
		// (get) Token: 0x06004125 RID: 16677 RVA: 0x002090B3 File Offset: 0x002072B3
		[ClientCallableProperty]
		public byte[] PackageFingerprint
		{
			get
			{
				if (this.app != null)
				{
					return this.app.GetFingerprint();
				}
				return null;
			}
		}

		// Token: 0x170011EB RID: 4587
		// (get) Token: 0x06004126 RID: 16678 RVA: 0x002090CA File Offset: 0x002072CA
		[ClientCallableProperty]
		public Guid ProductId
		{
			get
			{
				return this.App.ProductId;
			}
		}

		// Token: 0x170011EC RID: 4588
		// (get) Token: 0x06004127 RID: 16679 RVA: 0x002090D7 File Offset: 0x002072D7
		internal string IconUrlRelative
		{
			get
			{
				if (this.isIconHosted)
				{
					return SPAppInstance.GenerateRelativeIconUrl(this.Id, this.App.GetFingerprint());
				}
				return null;
			}
		}

		// Token: 0x06004128 RID: 16680 RVA: 0x002090FC File Offset: 0x002072FC
		internal static string GenerateRelativeIconUrl(Guid instanceId, byte[] fingerprint)
		{
			string text = Convert.ToBase64String(fingerprint);
			string text2 = SPHttpUtility.UrlKeyValueEncode("InstanceId", instanceId.ToString());
			string text3 = SPHttpUtility.UrlKeyValueEncode("Fingerprint", text);
			return string.Format(CultureInfo.InvariantCulture, "appicons.ashx?{0}&{1}", new object[] { text2, text3 });
		}

		// Token: 0x170011ED RID: 4589
		// (get) Token: 0x06004129 RID: 16681 RVA: 0x00209153 File Offset: 0x00207353
		internal DateTime UtcCreationTime
		{
			get
			{
				return this.creationTimeUtc;
			}
		}

		// Token: 0x170011EE RID: 4590
		// (get) Token: 0x0600412A RID: 16682 RVA: 0x0020915B File Offset: 0x0020735B
		internal SPAppJobOperation LastJobOperation
		{
			get
			{
				return this.lastJobOperation;
			}
		}

		// Token: 0x170011EF RID: 4591
		// (get) Token: 0x0600412B RID: 16683 RVA: 0x00209163 File Offset: 0x00207363
		internal bool WasLastJobCancelled
		{
			get
			{
				return this.wasLastJobCancelled;
			}
		}

		// Token: 0x170011F0 RID: 4592
		// (get) Token: 0x0600412C RID: 16684 RVA: 0x0020916B File Offset: 0x0020736B
		internal bool WasLastJobManuallyCancelled
		{
			get
			{
				return this.wasLastJobManuallyCancelled;
			}
		}

		// Token: 0x170011F1 RID: 4593
		// (get) Token: 0x0600412D RID: 16685 RVA: 0x00209173 File Offset: 0x00207373
		[ClientCallableProperty]
		public string AppPrincipalId
		{
			get
			{
				return this.oauthAppId;
			}
		}

		// Token: 0x170011F2 RID: 4594
		// (get) Token: 0x0600412E RID: 16686 RVA: 0x0020917B File Offset: 0x0020737B
		[ClientCallableProperty]
		public bool InError
		{
			get
			{
				return this.inError;
			}
		}

		// Token: 0x0600412F RID: 16687 RVA: 0x00209184 File Offset: 0x00207384
		[ClientCallableMethod]
		public IList<SPAppInstanceErrorDetails> GetErrorDetails()
		{
			IList<SPAppInstanceErrorDetails> list = new List<SPAppInstanceErrorDetails>();
			foreach (string text in SprocWrappers.GetAppInstanceErrorsById(this.SqlSession, this.siteId, this.id))
			{
				list.Add(SPAppInstanceErrorDetails.FromXml(text));
			}
			return list;
		}

		// Token: 0x06004130 RID: 16688 RVA: 0x002091F0 File Offset: 0x002073F0
		internal static void ClearAppWebById(Guid siteId, Guid appInstanceId)
		{
			using (SPSite spsite = new SPSite(siteId))
			{
				SprocWrappers.UpdateAppInstanceAppWebById(spsite.SqlSession, null, siteId, appInstanceId);
			}
		}

		// Token: 0x06004131 RID: 16689 RVA: 0x00209238 File Offset: 0x00207438
		internal static void SetAppWebById(Guid webId, Guid siteId, Guid appInstanceId)
		{
			using (SPSite spsite = new SPSite(siteId))
			{
				SprocWrappers.UpdateAppInstanceAppWebById(spsite.SqlSession, new Guid?(webId), siteId, appInstanceId);
			}
		}

		// Token: 0x06004132 RID: 16690 RVA: 0x0020927C File Offset: 0x0020747C
		internal static void SetRemoteAppUrlById(Uri remoteAppUrl, Guid siteId, Guid appInstanceId)
		{
			using (SPSite spsite = new SPSite(siteId))
			{
				SPAppInstance.SetRemoteAppUrlById(spsite.SqlSession, remoteAppUrl, siteId, appInstanceId);
			}
		}

		// Token: 0x06004133 RID: 16691 RVA: 0x002092BC File Offset: 0x002074BC
		internal static void SetRemoteAppUrlById(SqlSession sqlSession, Uri remoteAppUrl, Guid siteId, Guid appInstanceId)
		{
			SprocWrappers.UpdateAppInstanceRemoteAppUrlById(sqlSession, remoteAppUrl, siteId, appInstanceId);
		}

		// Token: 0x06004134 RID: 16692 RVA: 0x002092C8 File Offset: 0x002074C8
		internal static void SetLaunchUrlById(Uri launchUrl, Guid siteId, Guid appInstanceId)
		{
			using (SPSite spsite = new SPSite(siteId))
			{
				SprocWrappers.UpdateAppInstanceLaunchUrlById(spsite.SqlSession, launchUrl, siteId, appInstanceId);
			}
		}

		// Token: 0x06004135 RID: 16693 RVA: 0x00209308 File Offset: 0x00207508
		internal static void SetSettingsPageUrlById(Uri settingPageUrl, Guid siteId, Guid appInstanceId)
		{
			using (SPSite spsite = new SPSite(siteId))
			{
				SprocWrappers.UpdateAppInstanceSettingsPageUrlById(spsite.SqlSession, settingPageUrl, siteId, appInstanceId);
			}
		}

		// Token: 0x06004136 RID: 16694 RVA: 0x00209348 File Offset: 0x00207548
		[ClientCallable]
		public Guid Uninstall()
		{
			return this.Uninstall(false);
		}

		// Token: 0x06004137 RID: 16695 RVA: 0x00209351 File Offset: 0x00207551
		internal Guid Uninstall(bool adminOperationMode)
		{
			if (this.Status == SPAppInstanceStatus.Initialized)
			{
				this.Delete();
				return Guid.Empty;
			}
			return this.UninstallInternal(adminOperationMode);
		}

		// Token: 0x06004138 RID: 16696 RVA: 0x00209370 File Offset: 0x00207570
		internal Guid UninstallInternal(bool adminOperationMode)
		{
			Guid guid3;
			using (SPSite spsite = new SPSite(this.siteId))
			{
				spsite.AdministratorOperationMode = adminOperationMode;
				using (SPWeb spweb = spsite.OpenWeb(this.webId))
				{
					if (this.InError && DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.AppInErrorUnInstall, null))
					{
						IList<SPAppJob> jobs = this.GetJobs();
						if (jobs.Count > 0)
						{
							SprocWrappers.FinishJob(this.SqlSession, jobs[0].Id, jobs[0].InstallationId, jobs[0].SiteId, this.Status);
						}
					}
					Guid guid = ((spsite.SiteSubscription == null) ? Guid.Empty : spsite.SiteSubscription.Id.Id);
					SPUserEngagement.WriteLog("AppLifeCycleUninstallAppInstance", null);
					ULS.SendTraceTag(2884422U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppInstance: Queuing uninstall for app instance {0} on sitesubscription {1} site {2} web {3}", new object[] { this.Id, guid, this.SiteId, this.WebId });
					SPApp spapp = this.App;
					Guid guid2 = spapp.Uninstall(this, spweb);
					SPAppAnalyticsUtility.LogAppEvent(spsite, AppAnalyticsEventId.AppUninstall, this.App.ProductId);
					guid3 = guid2;
				}
			}
			return guid3;
		}

		// Token: 0x170011F3 RID: 4595
		// (get) Token: 0x06004139 RID: 16697 RVA: 0x002094F4 File Offset: 0x002076F4
		public SPApp App
		{
			get
			{
				return this.app;
			}
		}

		// Token: 0x170011F4 RID: 4596
		// (get) Token: 0x0600413A RID: 16698 RVA: 0x002094FC File Offset: 0x002076FC
		internal SPApp AsyncDownloadApp
		{
			get
			{
				return this.asyncDownloadApp;
			}
		}

		// Token: 0x170011F5 RID: 4597
		// (get) Token: 0x0600413B RID: 16699 RVA: 0x00209504 File Offset: 0x00207704
		[ClientCallableProperty]
		public Guid SiteId
		{
			get
			{
				return this.siteId;
			}
		}

		// Token: 0x170011F6 RID: 4598
		// (get) Token: 0x0600413C RID: 16700 RVA: 0x0020950C File Offset: 0x0020770C
		[ClientCallableProperty]
		public Guid WebId
		{
			get
			{
				return this.webId;
			}
		}

		// Token: 0x170011F7 RID: 4599
		// (get) Token: 0x0600413D RID: 16701 RVA: 0x00209514 File Offset: 0x00207714
		[ClientCallableProperty]
		public string Title
		{
			get
			{
				return this.title;
			}
		}

		// Token: 0x170011F8 RID: 4600
		// (get) Token: 0x0600413E RID: 16702 RVA: 0x0020951C File Offset: 0x0020771C
		[ClientCallableProperty]
		public Guid Id
		{
			get
			{
				return this.id;
			}
		}

		// Token: 0x170011F9 RID: 4601
		// (get) Token: 0x0600413F RID: 16703 RVA: 0x00209524 File Offset: 0x00207724
		internal string CanonicalId
		{
			get
			{
				return SPObjectFactory.GetAppInstanceCanonicalId(this.Id, this.webId, this.siteId);
			}
		}

		// Token: 0x170011FA RID: 4602
		// (get) Token: 0x06004140 RID: 16704 RVA: 0x0020953D File Offset: 0x0020773D
		[ClientCallableProperty(Name = "StartPage", SetProperty = false)]
		public Uri LaunchUrl
		{
			get
			{
				return this.launchUrl;
			}
		}

		// Token: 0x170011FB RID: 4603
		// (get) Token: 0x06004141 RID: 16705 RVA: 0x00209545 File Offset: 0x00207745
		[ClientCallableProperty]
		public SPAppInstanceStatus Status
		{
			get
			{
				return this.status;
			}
		}

		// Token: 0x06004142 RID: 16706 RVA: 0x00209550 File Offset: 0x00207750
		internal SPAppMetadataDetail GetAppDetails(SPWeb web)
		{
			if (web.ID != this.WebId)
			{
				ULS.SendTraceTag(6411593U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "web id for web paramater doesn't match web associated with the appinstance.");
				throw new ArgumentException(null, "web");
			}
			if (this.appMetaDetail == null)
			{
				SPAppMetadataDetail spappMetadataDetail = null;
				SPAppSource source = this.App.Source;
				if (source == SPAppSource.Marketplace)
				{
					OfficeProxy.GetAppDetails(null, this.App.ContentMarket, this.app.AssetId, out spappMetadataDetail);
				}
				else if (source == SPAppSource.CorporateCatalog || (!SPKillSwitch.IsActivated(SPCorporateCatalogAccessorBase.SiteCollectionCatalogKillSwitch, "10/31/2016", "Enable site collection app catalog") && source == SPAppSource.SiteCollectionCorporateCatalog))
				{
					ISPCorporateCatalogAccessor ispcorporateCatalogAccessor = null;
					try
					{
						if (source == SPAppSource.CorporateCatalog)
						{
							ispcorporateCatalogAccessor = new SPTenantCorporateCatalogAccessor(web);
						}
						else if (source == SPAppSource.SiteCollectionCorporateCatalog)
						{
							ispcorporateCatalogAccessor = new SPSiteCollectionCorporateCatalogAccessor(web);
						}
						Guid productId = this.App.ProductId;
						if (ispcorporateCatalogAccessor != null && productId != Guid.Empty)
						{
							spappMetadataDetail = ispcorporateCatalogAccessor.GetAppDetailsByProductID(productId);
						}
					}
					finally
					{
						if (ispcorporateCatalogAccessor != null)
						{
							ispcorporateCatalogAccessor.Dispose();
						}
					}
				}
				this.appMetaDetail = spappMetadataDetail;
			}
			return this.appMetaDetail;
		}

		// Token: 0x06004143 RID: 16707 RVA: 0x00209654 File Offset: 0x00207854
		[ClientCallable]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public void Upgrade(Stream appPackageStream)
		{
			using (SPSite spsite = new SPSite(this.siteId))
			{
				using (SPWeb spweb = spsite.OpenWeb(this.WebId))
				{
					Guid guid = ((spsite.SiteSubscription == null) ? Guid.Empty : spsite.SiteSubscription.Id.Id);
					SPUserEngagement.WriteLog("AppLifeCycleUpgradeAppInstance", null);
					ULS.SendTraceTag(2884423U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppInstance: Queuing upgrade for app instance {0} on sitesubscription {1} site {2} web {3}", new object[] { this.Id, guid, this.SiteId, this.WebId });
					SPApp spapp = SPApp.LoadAppWithRemoteChecks(spweb, appPackageStream);
					this.Upgrade(spapp);
				}
			}
		}

		// Token: 0x170011FC RID: 4604
		// (get) Token: 0x06004144 RID: 16708 RVA: 0x00209740 File Offset: 0x00207940
		[ClientCallableProperty]
		public Uri RemoteAppUrl
		{
			get
			{
				return this.remoteAppUrl;
			}
		}

		// Token: 0x170011FD RID: 4605
		// (get) Token: 0x06004145 RID: 16709 RVA: 0x00209748 File Offset: 0x00207948
		[ClientCallableProperty]
		public Uri AppWebFullUrl
		{
			get
			{
				if (this.appWebFullUrl == null && this.appWebUrl != null)
				{
					SPSite spsite;
					if (SPContext.Current != null && SPContext.Current.Site != null)
					{
						spsite = new SPSite(this.siteId, SPContext.Current.Site.Zone);
					}
					else
					{
						spsite = new SPSite(this.SiteId);
					}
					using (spsite)
					{
						using (SPWeb spweb = spsite.OpenWeb(this.appWebUrl.ToString()))
						{
							if (spweb.Exists)
							{
								this.appWebFullUrl = new Uri(spweb.Url);
							}
							else
							{
								ULS.SendTraceTag(2376717U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPAppInstance: The Url '{0}' cannot be resolved to a web. The web may be temporarily unavailable.", new object[] { this.appWebUrl });
								this.appWebFullUrl = null;
							}
						}
					}
				}
				return this.appWebFullUrl;
			}
		}

		// Token: 0x170011FE RID: 4606
		// (get) Token: 0x06004146 RID: 16710 RVA: 0x0020984C File Offset: 0x00207A4C
		[ClientCallableProperty]
		public Uri SettingsPageUrl
		{
			get
			{
				return this.settingsPageUrl;
			}
		}

		// Token: 0x170011FF RID: 4607
		// (get) Token: 0x06004147 RID: 16711 RVA: 0x00209854 File Offset: 0x00207A54
		internal Uri AppWebRelativeUrl
		{
			get
			{
				return this.appWebUrl;
			}
		}

		// Token: 0x17001200 RID: 4608
		// (get) Token: 0x06004148 RID: 16712 RVA: 0x0020985C File Offset: 0x00207A5C
		internal SqlSession SqlSession
		{
			get
			{
				if (this.cachedSqlSession == null)
				{
					using (SPSite spsite = new SPSite(this.siteId))
					{
						this.cachedSqlSession = spsite.SqlSession;
					}
				}
				return this.cachedSqlSession;
			}
		}

		// Token: 0x06004149 RID: 16713 RVA: 0x002098AC File Offset: 0x00207AAC
		internal IList<SPAppJob> GetJobs()
		{
			IList<SPAppJob> allJobsForInstance = SprocWrappers.GetAllJobsForInstance(this.SqlSession, this.Id, this.siteId);
			int count = allJobsForInstance.Count;
			return allJobsForInstance;
		}

		// Token: 0x0600414A RID: 16714 RVA: 0x002098D9 File Offset: 0x00207AD9
		internal SPAppJob GetJobById(Guid jobId)
		{
			return SprocWrappers.GetJobById(this.SqlSession, this.Id, jobId, this.siteId);
		}

		// Token: 0x0600414B RID: 16715 RVA: 0x002098F4 File Offset: 0x00207AF4
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[ClientCallable]
		public bool CancelAllJobs()
		{
			bool flag = false;
			IList<SPAppJob> jobs = this.GetJobs();
			foreach (SPAppJob spappJob in jobs)
			{
				spappJob.Cancel();
				flag = true;
			}
			return flag;
		}

		// Token: 0x0600414C RID: 16716 RVA: 0x002099A8 File Offset: 0x00207BA8
		[ClientCallableMethod(OperationType = OperationType.Read, IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		internal string GetAppDatabaseConnectionString()
		{
			bool flag = SPTenantAdmin.IsCurrentUserTenantAdministrator() || SPTenantAdmin.IsCurrentUserMemberOfTenantAdminsGroup();
			SPContext spcontext = SPContext.Current;
			if (spcontext == null || spcontext.Site == null || !flag)
			{
				ULS.SendTraceTag(6346586U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Unauthorized call to AppDatabaseConnectionString, SPContext == null: {0}, SpContext.Site == null: {1}, isTenantAdmin: {2}", new object[]
				{
					spcontext == null,
					spcontext == null || spcontext.Site == null,
					flag
				});
				throw new UnauthorizedAccessException();
			}
			if (this.AppWebRelativeUrl != null)
			{
				using (SPWeb spweb = spcontext.Site.OpenWeb(this.AppWebRelativeUrl.ToString()))
				{
					if (spweb.Exists && spweb.WebTemplateId == 2757)
					{
						ULS.SendTraceTag(6346587U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Unauthorized call to AppDatabaseConnectionString, call is not allowed for Access databases.");
						throw new UnauthorizedAccessException();
					}
				}
			}
			IList<Tuple<string, Guid, string>> results = new List<Tuple<string, Guid, string>>(1);
			SqlSession sqlSession = this.SqlSession;
			using (SPSqlCommand spsqlCommand = new SPSqlCommand())
			{
				spsqlCommand.AppendQuery("SELECT DatabaseName, ReferenceId, TargetAppId FROM TVF_AppDatabaseMetadata_AppInstallationId(@SiteId, @AppInstallationId)");
				spsqlCommand.Parameters.AddWithValue("@SiteId", this.SiteId);
				spsqlCommand.Parameters.AddWithValue("@AppInstallationId", this.Id);
				using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand))
				{
					while (sqlDataReader.Read())
					{
						results.Add(new Tuple<string, Guid, string>((string)sqlDataReader["DatabaseName"], (Guid)sqlDataReader["ReferenceId"], (string)sqlDataReader["TargetAppId"]));
					}
				}
			}
			string connectionString = null;
			if (results.Count != 0)
			{
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					connectionString = SPDatabaseDeploymentGroup.GetConnectionStringForApp(results[0].Item3, this.SiteId, results[0].Item1, results[0].Item2);
				});
			}
			return connectionString;
		}

		// Token: 0x0600414D RID: 16717 RVA: 0x00209BDC File Offset: 0x00207DDC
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
			this.oauthAppId = appId;
			SprocWrappers.SetOAuthAppIdOnAppInstance(web.Site.SqlSession, this.siteId, this.Id, this.oauthAppId);
		}

		// Token: 0x0600414E RID: 16718 RVA: 0x00209C48 File Offset: 0x00207E48
		internal void EnsureOAuthAppId(SPWeb web)
		{
			if (string.IsNullOrEmpty(this.AppPrincipalId))
			{
				string orCreateAppPrincipal = this.GetOrCreateAppPrincipal(web);
				this.SetOAuthAppId(web, orCreateAppPrincipal);
			}
		}

		// Token: 0x0600414F RID: 16719 RVA: 0x00209C74 File Offset: 0x00207E74
		private string GetOrCreateAppPrincipal(SPWeb web)
		{
			SPAppManifest appManifest = this.app.GetAppManifest(web);
			string text = this.Title;
			return SPAppPrincipalPermissionsManager.GetOrCreateAppPrincipal(web, appManifest.AppPermissionRequests, appManifest.AppPrincipal, text);
		}

		// Token: 0x06004150 RID: 16720 RVA: 0x00209CA8 File Offset: 0x00207EA8
		[ClientCallable]
		public Guid Install()
		{
			return this.Install(false);
		}

		// Token: 0x06004151 RID: 16721 RVA: 0x00209CB4 File Offset: 0x00207EB4
		internal Guid Install(bool administratorOperationMode)
		{
			Guid guid;
			using (SPSite spsite = new SPSite(this.siteId))
			{
				spsite.AdministratorOperationMode = administratorOperationMode;
				using (SPWeb spweb = spsite.OpenWeb(this.WebId))
				{
					guid = this.InstallCore(spweb);
				}
			}
			return guid;
		}

		// Token: 0x06004152 RID: 16722 RVA: 0x00209D1C File Offset: 0x00207F1C
		internal Guid InstallCore(SPWeb web)
		{
			this.EnsureOAuthAppId(web);
			Guid guid = ((web.Site.SiteSubscription == null) ? Guid.Empty : web.Site.SiteSubscription.Id.Id);
			SPUserEngagement.WriteLog("AppLifeCycleInstallAppInstance", null);
			ULS.SendTraceTag(2884424U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppInstance: Queuing install for app instance {0} on sitesubscription {1} site {2} web {3}", new object[] { this.Id, guid, this.SiteId, this.WebId });
			Guid guid2 = this.App.Install(this, web, this.AppPrincipalId, false);
			SPAppAnalyticsUtility.LogAppEvent(web.Site, AppAnalyticsEventId.AppInstall, this.App.ProductId);
			return guid2;
		}

		// Token: 0x06004153 RID: 16723 RVA: 0x00209DE7 File Offset: 0x00207FE7
		internal void SetAsyncDownloadApp(SPSite site, SPApp asyncApp)
		{
			SprocWrappers.SetAsyncDownloadAppForAppInstance(site.SqlSession, this.Id, site.ID, asyncApp.SourceInfoId);
		}

		// Token: 0x06004154 RID: 16724 RVA: 0x00209E06 File Offset: 0x00208006
		internal Guid UpgradeToAsyncDownloadApp()
		{
			return this.Upgrade(this.AsyncDownloadApp);
		}

		// Token: 0x06004155 RID: 16725 RVA: 0x00209E14 File Offset: 0x00208014
		internal Guid Upgrade(SPApp appToUpgradeTo)
		{
			return this.Upgrade(appToUpgradeTo, false);
		}

		// Token: 0x06004156 RID: 16726 RVA: 0x00209E1E File Offset: 0x0020801E
		internal Guid Upgrade(SPApp appToUpgradeTo, bool adminOperationMode)
		{
			return this.App.Upgrade(this, appToUpgradeTo, adminOperationMode);
		}

		// Token: 0x06004157 RID: 16727 RVA: 0x00209E2E File Offset: 0x0020802E
		public Guid Disable()
		{
			return this.Disable(SPAppDisableAuthority.Local);
		}

		// Token: 0x06004158 RID: 16728 RVA: 0x00209E38 File Offset: 0x00208038
		private Guid Disable(SPAppDisableAuthority authority)
		{
			Guid guid2;
			using (SPSite spsite = new SPSite(this.siteId))
			{
				using (SPWeb spweb = spsite.OpenWeb(this.WebId))
				{
					Guid guid = ((spsite.SiteSubscription == null) ? Guid.Empty : spsite.SiteSubscription.Id.Id);
					ULS.SendTraceTag(2884425U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppInstance: Queuing disable for app instance {0} on sitesubscription {1} site {2} web {3}", new object[] { this.Id, guid, this.SiteId, this.WebId });
					guid2 = this.Disable(authority, spweb.CurrentUser, spweb);
				}
			}
			return guid2;
		}

		// Token: 0x06004159 RID: 16729 RVA: 0x00209F18 File Offset: 0x00208118
		private Guid Disable(SPAppDisableAuthority authority, SPUser user, SPWeb web)
		{
			SPAppAdministrationSecurityContext.DemandInstallRights(web);
			SprocWrappers.SetDisableAuthority(web.Site.SqlSession, authority, this.siteId, this.Id);
			if (this.Status == SPAppInstanceStatus.Disabled)
			{
				ULS.SendTraceTag(2376093U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppInstance: This app instance is already disabled, but the disable authority will still be updated.");
				return Guid.Empty;
			}
			return this.App.Restore(this, web, true, user);
		}

		// Token: 0x0600415A RID: 16730 RVA: 0x00209F80 File Offset: 0x00208180
		internal Guid SuperuserDisable(SPAppDisableAuthority authority, SPContentDatabase contentDatabase)
		{
			SPAppAdministrationSecurityContext.DemandFarmAdminRights();
			SprocWrappers.SetDisableAuthority(contentDatabase.SqlSession, authority, this.siteId, this.Id);
			if (this.Status == SPAppInstanceStatus.Disabled)
			{
				ULS.SendTraceTag(2762135U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppInstance: This app instance is already disabled, but the disable authority will still be updated.");
				return Guid.Empty;
			}
			return this.App.SuperuserRestore(this, contentDatabase, true);
		}

		// Token: 0x0600415B RID: 16731 RVA: 0x00209FE0 File Offset: 0x002081E0
		[ClientCallable]
		public Guid Recycle()
		{
			Guid guid3;
			using (SPSite spsite = new SPSite(this.siteId))
			{
				if (!spsite.ContentDatabase.SupportsAppRecycleBin)
				{
					throw new NotImplementedException();
				}
				using (SPWeb spweb = spsite.OpenWeb(this.webId))
				{
					if (!spweb.RecycleBinEnabled)
					{
						throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "CannotRecycleAppRecycleBinDisabled", new object[0]));
					}
					Guid guid = ((spsite.SiteSubscription == null) ? Guid.Empty : spsite.SiteSubscription.Id.Id);
					ULS.SendTraceTag(4215965U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppInstance: Queuing recycle for app instance {0} on sitesubscription {1} site {2} web {3}", new object[] { this.Id, guid, this.SiteId, this.WebId });
					SPApp spapp = this.App;
					Guid guid2 = spapp.Recycle(this, spweb);
					SPAppAnalyticsUtility.LogAppEvent(spsite, AppAnalyticsEventId.AppRecycle, this.App.ProductId);
					guid3 = guid2;
				}
			}
			return guid3;
		}

		// Token: 0x0600415C RID: 16732 RVA: 0x0020A114 File Offset: 0x00208314
		[ClientCallable]
		public Guid Restore()
		{
			Guid guid3;
			using (SPSite spsite = new SPSite(this.siteId))
			{
				if (!spsite.ContentDatabase.SupportsAppRecycleBin)
				{
					throw new NotImplementedException();
				}
				try
				{
					using (SPWeb spweb = spsite.OpenWeb(this.webId))
					{
						if (!spweb.RecycleBinEnabled)
						{
							throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "CannotRestoreAppRecycleBinDisabled", new object[0]));
						}
						Guid guid = ((spsite.SiteSubscription == null) ? Guid.Empty : spsite.SiteSubscription.Id.Id);
						ULS.SendTraceTag(4215966U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppInstance: Queuing restore for app instance {0} on sitesubscription {1} site {2} web {3}", new object[] { this.Id, guid, this.SiteId, this.WebId });
						SPApp spapp = this.App;
						Guid guid2 = spapp.RestoreFromRecycleBin(this, spweb);
						SPAppAnalyticsUtility.LogAppEvent(spsite, AppAnalyticsEventId.AppRestore, this.App.ProductId);
						guid3 = guid2;
					}
				}
				catch (FileNotFoundException)
				{
					ULS.SendTraceTag(4215967U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPAppInstance: Restoring app instance {0} failed because the parent web with id {1} was deleted.", new object[] { this.Id, this.webId });
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "CannotRestoreApp_WebDeleted", new object[0]));
				}
			}
			return guid3;
		}

		// Token: 0x0600415D RID: 16733 RVA: 0x0020A2D0 File Offset: 0x002084D0
		internal Uri ResolveUrl(Uri url)
		{
			if (url == null)
			{
				return null;
			}
			if (url.IsAbsoluteUri)
			{
				ULS.SendTraceTag(1111318U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppInstance: The Url '{0}' is absolute, no Url fixup is being done.", new object[] { url });
				return url;
			}
			Dictionary<string, string> dictionary = this.BuildTokenMap();
			TokenReplacer tokenReplacer = new TokenReplacer(dictionary);
			string text = tokenReplacer.ReplaceStart(url.OriginalString);
			return SPAppInstance.CreateUriFromString(text);
		}

		// Token: 0x0600415E RID: 16734 RVA: 0x0020A33C File Offset: 0x0020853C
		private Dictionary<string, string> BuildTokenMap()
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>(2);
			Uri uri = this.AppWebFullUrl;
			if (uri != null)
			{
				dictionary.Add("~appWebUrl", uri.AbsoluteUri.TrimEnd(new char[] { '/' }));
			}
			Uri uri2 = this.RemoteAppUrl;
			if (uri2 != null)
			{
				dictionary.Add("~remoteAppUrl", uri2.AbsoluteUri.TrimEnd(new char[] { '/' }));
			}
			return dictionary;
		}

		// Token: 0x0600415F RID: 16735 RVA: 0x0020A3BC File Offset: 0x002085BC
		private static Uri CreateUriFromString(string combinedUrl)
		{
			Uri uri;
			bool flag = Uri.TryCreate(combinedUrl, UriKind.Absolute, out uri);
			if (flag)
			{
				ULS.SendTraceTag(1111320U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppInstance: Successfuly created absolute url '{0}' ", new object[] { uri });
				return uri;
			}
			ULS.SendTraceTag(1111321U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppInstance: Failed to create absolute url from '{0}'", new object[] { combinedUrl });
			throw new InvalidDataException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppPackageMalformedUrl", new object[] { combinedUrl }));
		}

		// Token: 0x06004160 RID: 16736 RVA: 0x0020A444 File Offset: 0x00208644
		internal void Delete()
		{
			using (SPSite spsite = new SPSite(this.siteId))
			{
				using (SPWeb spweb = spsite.OpenWeb(this.WebId))
				{
					SPAppAdministrationSecurityContext.DemandInstallRights(spweb);
					using (new SPServiceContextScope(SPServiceContext.GetContext(spsite)))
					{
						SPAppPrincipalPermissionsManager.CleanupAppPrincipalPermissionsOnAppUninstall(spsite.SqlSession, this.SiteId, this.WebId, this.Id, this.AppPrincipalId, true);
					}
					Guid guid = ((spsite.SiteSubscription == null) ? Guid.Empty : spsite.SiteSubscription.Id.Id);
					SprocWrappers.DeleteAppInstance(this.SqlSession, this.Id, this.SiteId, this.WebId, guid);
					SPAppAnalyticsUtility.LogAppEvent(spsite, AppAnalyticsEventId.AppUninstall, this.App.ProductId);
				}
			}
		}

		// Token: 0x06004161 RID: 16737 RVA: 0x0020A540 File Offset: 0x00208740
		internal void SuperuserDelete(SqlSession sqlSession)
		{
			SPAppAdministrationSecurityContext.DemandFarmAdminRights();
			SprocWrappers.DeleteAppInstance(sqlSession, this.Id, this.SiteId, this.WebId, Guid.Empty);
		}

		// Token: 0x06004162 RID: 16738 RVA: 0x0020A564 File Offset: 0x00208764
		[ClientCallable]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public SPApp GetPreviousAppVersion()
		{
			if (this.previousSourceInfoId == Guid.Empty)
			{
				return null;
			}
			return SprocWrappers.GetAppBySourceInfoId(this.SqlSession, this.SiteId, this.previousSourceInfoId);
		}

		// Token: 0x06004163 RID: 16739 RVA: 0x0020A594 File Offset: 0x00208794
		[ClientCallable]
		public void RetryAllJobs()
		{
			using (SPSite spsite = new SPSite(this.SiteId))
			{
				using (SPWeb spweb = spsite.OpenWeb(this.WebId))
				{
					SPAppAdministrationSecurityContext.DemandInstallRights(spweb);
					Guid guid = ((spsite.SiteSubscription == null) ? Guid.Empty : spsite.SiteSubscription.Id.Id);
					IList<SPAppJob> jobs = this.GetJobs();
					foreach (SPAppJob spappJob in jobs)
					{
						SPUserEngagement.WriteLog("AppLifeCycleRetryJob", new Dictionary<string, object> { 
						{
							"ProductId",
							this.App.ProductId
						} });
						ULS.SendTraceTag(2884426U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppInstance: Retrying jobs for app instance '{0}' with productId '{1}' on sitesubscription '{2}' site '{3}' web '{4}' jobId '{5}' operation '{6}'", new object[]
						{
							this.Id,
							this.App.ProductId,
							guid,
							this.SiteId,
							this.WebId,
							spappJob.Id,
							spappJob.Operation.ToString()
						});
						IEnumerable<SPAppTask> tasks = spappJob.GetTasks();
						foreach (SPAppTask spappTask in tasks)
						{
							spappTask.Retry();
						}
					}
					SPApp.ScheduleTimerJob(spsite.ContentDatabase.Id, null);
				}
			}
		}

		// Token: 0x06004164 RID: 16740 RVA: 0x0020A804 File Offset: 0x00208A04
		[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonJavaScript)]
		public static string RetrieveAppDatabaseConnectionString()
		{
			SPAppRequestContext spappRequestContext = SPAppRequestContext.Current;
			SPContext spContext = SPContext.Current;
			if (spappRequestContext == null || string.IsNullOrWhiteSpace(spappRequestContext.AppIdentifier) || spContext == null || spContext.Site == null)
			{
				ULS.SendTraceTag(2488204U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Unauthorized call to RetrieveAppDatabaseConnectionString. AppContext == null: {0}, SPContext == null: {1}, AppContext.Identifier == null: {2}, SpContext.Site == null: {3}", new object[]
				{
					spappRequestContext == null,
					spContext == null,
					spappRequestContext == null || string.IsNullOrWhiteSpace(spappRequestContext.AppIdentifier),
					spContext == null || spContext.Site == null
				});
				throw new UnauthorizedAccessException();
			}
			IList<Tuple<Guid, string, Guid, string>> entries = SprocWrappers.GetAppDatabaseMetadata(spContext.Site.SqlSession, spappRequestContext.AppIdentifier, spContext.Site.ID, 0);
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

		// Token: 0x06004165 RID: 16741 RVA: 0x0020A92C File Offset: 0x00208B2C
		[ClientCallable]
		internal static SPAppIcon GetAppIcon(SPWeb hostWeb, Guid appinstanceId, byte[] packageFingerprint)
		{
			bool flag = false;
			return SPAppCatalog.GetAppInstanceIcon(hostWeb, appinstanceId, flag, packageFingerprint);
		}

		// Token: 0x06004166 RID: 16742 RVA: 0x0020A944 File Offset: 0x00208B44
		public void UpdateAppDatabaseMetadata(Guid databaseServerId, string databaseName, string secureStoreId)
		{
			using (SPSite spsite = new SPSite(this.siteId))
			{
				using (SPWeb spweb = spsite.OpenWeb(this.WebId))
				{
					if (spweb.Exists)
					{
						ULS.SendTraceTag(8397517U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Updating Application Metadata. New Server Id:{0}, new database name:{1}, new secureStoreId:{2}", new object[] { databaseServerId, databaseName, secureStoreId });
						this.App.RegisterAppDatabaseMetadata(this, spweb, databaseServerId, databaseName, secureStoreId, this.siteId);
					}
				}
			}
		}

		// Token: 0x040029E3 RID: 10723
		private string title;

		// Token: 0x040029E4 RID: 10724
		private Guid id;

		// Token: 0x040029E5 RID: 10725
		private Uri launchUrl;

		// Token: 0x040029E6 RID: 10726
		private Guid siteId;

		// Token: 0x040029E7 RID: 10727
		private Guid webId;

		// Token: 0x040029E8 RID: 10728
		private SPAppInstanceStatus status;

		// Token: 0x040029E9 RID: 10729
		private SPApp app;

		// Token: 0x040029EA RID: 10730
		private SPApp asyncDownloadApp;

		// Token: 0x040029EB RID: 10731
		private Uri remoteAppUrl;

		// Token: 0x040029EC RID: 10732
		private Uri appWebUrl;

		// Token: 0x040029ED RID: 10733
		private Uri appWebFullUrl;

		// Token: 0x040029EE RID: 10734
		private bool inError;

		// Token: 0x040029EF RID: 10735
		private string oauthAppId;

		// Token: 0x040029F0 RID: 10736
		private DateTime creationTimeUtc;

		// Token: 0x040029F1 RID: 10737
		private SPAppJobOperation lastJobOperation;

		// Token: 0x040029F2 RID: 10738
		private bool wasLastJobCancelled;

		// Token: 0x040029F3 RID: 10739
		private bool wasLastJobManuallyCancelled;

		// Token: 0x040029F4 RID: 10740
		private bool isIconHosted;

		// Token: 0x040029F5 RID: 10741
		private Guid previousSourceInfoId;

		// Token: 0x040029F6 RID: 10742
		private int creatorId;

		// Token: 0x040029F7 RID: 10743
		private Uri settingsPageUrl;

		// Token: 0x040029F8 RID: 10744
		private SPAppInstallationLocaleSettings installationLocaleSettings;

		// Token: 0x040029F9 RID: 10745
		private SPAppMetadataDetail appMetaDetail;

		// Token: 0x040029FA RID: 10746
		private SqlSession cachedSqlSession;
	}
}
