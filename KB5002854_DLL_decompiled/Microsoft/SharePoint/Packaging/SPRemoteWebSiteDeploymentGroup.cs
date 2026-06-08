using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text.RegularExpressions;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.AppDeployment;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Authentication;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Packaging.RemoteWebHost.Client;
using Microsoft.SharePoint.Utilities;
using Microsoft.Web.Hosting.Administration;

namespace Microsoft.SharePoint.Packaging;

[UrlSource]
internal sealed class SPRemoteWebSiteDeploymentGroup : SPCopyUpgradeAppDeploymentGroup, IConnectionStringDestination, IFinalDeploy, ITokenSource, ISecretRoll
{
	internal delegate void PublishToSiteDelegate(Site webSite, SPRemoteWebSiteAppPart fileBackedRemoteWebSiteAppPart, AntaresDeploymentClient client, RemoteWebSiteAccount account);

	internal delegate void GetWebSiteConfigurationDelegate(AntaresDeploymentClient client, RemoteWebSiteAccount account, Site webSite, string configFilePath);

	internal delegate void SetWebSiteConfigurationDelegate(AntaresDeploymentClient client, RemoteWebSiteAccount account, Site webSite, string configFilePath);

	private AntaresDeploymentClient client;

	private RemoteWebSiteAccount account;

	private bool clientAndAccountConfigured;

	private bool usePublicAzure;

	private SPAppScaleProfilePersistedObject scaleProfile;

	internal static PublishToSiteDelegate PublishToSite = PublishToSiteInternal;

	internal static GetWebSiteConfigurationDelegate GetWebSiteConfiguration = GetWebSiteConfigurationInternal;

	internal static SetWebSiteConfigurationDelegate SetWebSiteConfiguration = SetWebSiteConfigurationInternal;

	internal AntaresDeploymentClient DeploymentClient
	{
		get
		{
			return client;
		}
		set
		{
			client = value;
		}
	}

	internal RemoteWebSiteAccount Account
	{
		get
		{
			return account;
		}
		set
		{
			account = value;
		}
	}

	internal bool UsePublicAzure => usePublicAzure;

	internal SPAppScaleProfilePersistedObject ScaleProfile
	{
		get
		{
			if (scaleProfile == null)
			{
				scaleProfile = SPAppScaleProfilePersistedObject.GetOrCreate();
			}
			return scaleProfile;
		}
	}

	internal override Guid DeploymentId => new Guid("{F97A8C9B-9293-41B7-AEFE-0DA381A40A8D}");

	public SPRemoteWebSiteDeploymentGroup()
	{
	}

	internal SPRemoteWebSiteDeploymentGroup(IEnumerable<SPAppPart> appParts)
		: base(appParts, new SPRemoteWebSiteDeploymentGroupTaskData())
	{
	}

	internal void ConfigureClientAndAccount()
	{
		if (clientAndAccountConfigured)
		{
			return;
		}
		PushErrorToContext(SPAppInstanceErrorType.Configuration, "AppLifecycleError_RemoteWebHost_Setup");
		ULS.SendTraceTag(1704670u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: ConfigureClientAndAccount: Configuring client and account. {0}", TaskContext.Current.ToString());
		AntaresConfiguration antaresConfiguration = null;
		if (!DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.PublicAzureAutohostedApps))
		{
			account = new RemoteWebSiteAccount(SPServiceContext.Current);
			account.Initialize();
			Uri serviceEndpoint = account.ServiceEndpoint;
			string userName = account.UserName;
			SecureString password = account.Password;
			antaresConfiguration = new AntaresConfiguration(serviceEndpoint, userName, SPSecureString.ToString(password));
		}
		else
		{
			SPSite site = SPSite.TryGetSiteById(base.SiteId);
			AzureDeploymentManager azureDeploymentManager = new AzureDeploymentManager(site);
			account = azureDeploymentManager.GetAzureAccount();
			account.Initialize();
			ULS.SendTraceTag(4507803u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Initialized public azure account with subscription id: {0}", account.SubscriptionId);
			Uri serviceEndpoint2 = account.ServiceEndpoint;
			X509Certificate2 certificate = account.Certificate;
			if (certificate == null)
			{
				ULS.SendTraceTag(4507804u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Could not find management certificate. Make sure it is in the personal cert store of the timer service account.");
			}
			else
			{
				ULS.SendTraceTag(4507805u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Found certificate. Includes private key: {0}", certificate.HasPrivateKey);
			}
			antaresConfiguration = new AntaresConfiguration(serviceEndpoint2, certificate, account.HostNameFormat);
			usePublicAzure = true;
		}
		client = new AntaresDeploymentClient(antaresConfiguration);
		clientAndAccountConfigured = true;
		PopErrorFromContext();
	}

	public override int GetEstimatedDurationMinutes()
	{
		return 5;
	}

	public override TaskSuccess Deploy()
	{
		ULS.SendTraceTag(1704672u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: Deploy: Started. {0}", TaskContext.Current.ToString());
		if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.ODPDepracateAutohostedApps, base.SiteSubscriptionId))
		{
			ULS.SendTraceTag(6034464u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Throwing Antares not supported exception.");
			PushErrorToContext(SPAppInstanceErrorType.Configuration, "AppLifecycleError_RemoteWebHost_Deprecated");
			throw new AntaresDeploymentException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleError_RemoteWebHost_Deprecated"));
		}
		TaskSuccess taskSuccess;
		using (new SPMonitoredScope("SPRemoteWebSiteDeploymentGroup: Deploy"))
		{
			taskSuccess = DeployInternal();
		}
		ULS.SendTraceTag(1704673u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: Deploy: Finished. Success: '{0}'. {1}", taskSuccess.GetSuccess(), TaskContext.Current.ToString());
		return taskSuccess;
	}

	private TaskSuccess DeployInternal()
	{
		ConfigureClientAndAccount();
		VerifyAutoProvisionEnabled();
		string text = GenerateWebSiteName();
		SetAppInstallationProperty("WebSiteName", text);
		PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_RemoteWebHost_Transient");
		Site site = null;
		if (UsePublicAzure)
		{
			string text2 = GeneratePublicAzureWebSiteHostName(text);
			ULS.SendTraceTag(4507806u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: DeployInternal: creating webSite '{0}' with hostname '{1}'. {2}", text, text2, TaskContext.Current.ToString());
			site = client.CreatePublicAzureWebSite(account.SubscriptionId, account.WebSpaceName, account.WebSpaceRegion, text, new string[1] { text2 });
		}
		else
		{
			string text3 = GenerateWebSiteHostName();
			ULS.SendTraceTag(1704675u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: DeployInternal: creating webSite '{0}' with hostname '{1}'. {2}", text, text3, TaskContext.Current.ToString());
			try
			{
				site = client.CreateWebSite(account.SubscriptionId, account.WebSpaceName, text, new string[1] { text3 });
			}
			catch (AntaresDeploymentException ex)
			{
				int extendedErrorCode = ex.ExtendedErrorCode;
				if (extendedErrorCode == 3001)
				{
					PushErrorToContext(SPAppInstanceErrorType.Configuration, "AppLifecycleError_RemoteWebHost_Publish");
					throw new AntaresDeploymentException("Sorry, you have reached the limit of apps you can install which use Access, Azure SQL Databases or Azure Web Sites. You can free up space by removing unused apps.");
				}
				throw ex;
			}
		}
		PopErrorFromContext();
		ULS.SendTraceTag(1704721u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: DeployInternal: Created webSite with name '{0}' hostname '{1}'. {2}", site.Name, site.HostNames.First(), TaskContext.Current.ToString());
		OpenPackageAndPublishToSite(site);
		string text4 = site.HostNames.FirstOrDefault();
		Uri uri = new Uri(string.Format(CultureInfo.InvariantCulture, "https://{0}", new object[1] { text4 }), UriKind.Absolute);
		SetAppInstallationProperty("RemoteWebUrl", uri.OriginalString);
		SPAppInstance.SetRemoteAppUrlById(uri, base.SiteId, base.AppInstanceId);
		if (IsAutoDeployedPrincipal())
		{
			Uri item = new Uri(string.Format(CultureInfo.InvariantCulture, "https://{0}/Redirect_uri.aspx", new object[1] { text4 }), UriKind.Absolute);
			if (!UpdateAppPrincipalEndpointAuthorityAndRedirectUri(GetUnEncodedOAuthAppId(), new List<string>(1) { uri.Authority }, new List<Uri>(1) { item }, base.IsLastRetry))
			{
				return new BooleanTaskSuccess(s: false);
			}
			UpdateAppPrincipalSettingsInWebConfig(site);
		}
		else
		{
			ULS.SendTraceTag(2159952u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: DeployInternal: Not updating app principal info because this app's principal is internal. {0}", TaskContext.Current.ToString());
		}
		SetWorkerInstanceCount(text);
		return new BooleanTaskSuccess(s: true);
	}

	private void SetWorkerInstanceCount(string webSiteName)
	{
		PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_RemoteWebHost_Transient");
		SiteConfig webSiteConfig = client.GetWebSiteConfig(account.SubscriptionId, account.WebSpaceName, webSiteName);
		PopErrorFromContext();
		if (webSiteConfig.NumberOfWorkers == ScaleProfile.RemoteWebHostInstanceCount)
		{
			ULS.SendTraceTag(1979604u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: Deploy: the deployed website's NumberOfWorkers ('{0}') is already equal to the value defined in the scale profile. Not updating the config. {1}", webSiteConfig.NumberOfWorkers, TaskContext.Current.ToString());
			return;
		}
		ULS.SendTraceTag(1979605u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: Deploy: SiteConfig NumberOfWorkers ='{0}', ScaleProfile RemoteWebSiteInstanceCount = '{1}'. Updating SiteConfig NumberOfWorkers to '{1}'. {2}", webSiteConfig.NumberOfWorkers, ScaleProfile.RemoteWebHostInstanceCount, TaskContext.Current.ToString());
		webSiteConfig.NumberOfWorkers = ScaleProfile.RemoteWebHostInstanceCount;
		PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_RemoteWebHost_Transient");
		client.UpdateWebSiteConfig(account.SubscriptionId, account.WebSpaceName, webSiteName, webSiteConfig);
		PopErrorFromContext();
	}

	private void VerifyAutoProvisionEnabled()
	{
		PushContentDBErrorToContext();
		SPSite sPSite = SPSite.TryGetSiteById(base.SiteId);
		PopErrorFromContext();
		if (sPSite == null)
		{
			ULS.SendTraceTag(2429334u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: VerifyAutoProvisionEnabled: Failed to get SPSite, continuing.");
			return;
		}
		bool flag;
		using (sPSite)
		{
			flag = SPAppDeploymentUtility.ArePreviewFeaturesEnabled(sPSite);
		}
		if (ScaleProfile.IsEnabled && account.IsEnabled && flag)
		{
			return;
		}
		PushErrorToContext(SPAppInstanceErrorType.Configuration, "AppLifecycleError_RemoteWebHost_Disabled");
		ULS.SendTraceTag(2155978u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: DeployInternal: Attempted app deployment when it was disabled Tenant Enabled: {0}, Farm Enabled: {1}, Preview Features Enabled: {2} . {3}", ScaleProfile.IsEnabled, account.IsEnabled, flag, TaskContext.Current.ToString());
		throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AutoProvisioningDisabled"));
	}

	private static bool UpdateAppPrincipalEndpointAuthorityAndRedirectUri(string appPrincipalIdentifier, List<string> newEndpointAuthorities, List<Uri> redirectUris, bool isLastRetry)
	{
		using (new SPMonitoredScope("SPRemoteWebSiteDeploymentGroup: UpdateAppPrincipalEndpointAuthorityAndRedirectUri"))
		{
			SPAppInstanceErrorTracker.PushErrorContext(SPAppInstanceErrorType.Configuration, typeof(SPRemoteWebSiteDeploymentGroup), "AppLifecycleError_RemoteWebHost_Principal");
			SPAppPrincipalManager manager = SPAppPrincipalManager.GetManager(SPServiceContext.Current);
			SPAppPrincipal appPrincipal = manager.LookupAppPrincipal(SPAppPrincipalIdentityProvider.External, SPAppPrincipalName.CreateFromAppPrincipalIdentifier(appPrincipalIdentifier));
			SPAppPrincipalConfiguration appPrincipalConfiguration;
			try
			{
				appPrincipalConfiguration = manager.GetAppPrincipalConfiguration(appPrincipal);
			}
			catch (Exception ex)
			{
				if (!isLastRetry && (ex is InvalidOperationException || ex is SPPrincipalManagementException))
				{
					ULS.SendTraceTag(3486664u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPRemoteWebSiteDeploymentGroup: UpdateAppPrincipalEndpointAuthority: Exception when trying to get the app principal configuration for appPrincipal '{0}'. {1}", appPrincipalIdentifier, ex.ToString());
					return false;
				}
				throw;
			}
			foreach (string applicationEndpointAuthority in appPrincipalConfiguration.ApplicationEndpointAuthorities)
			{
				ULS.SendTraceTag(2173074u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: UpdateAppPrincipalEndpointAuthorityAndRedirectUri: removing old endpoint authority '{0}'. {1}", applicationEndpointAuthority, TaskContext.Current.ToString());
			}
			appPrincipalConfiguration.ApplicationEndpointAuthorities.Clear();
			foreach (string newEndpointAuthority in newEndpointAuthorities)
			{
				ULS.SendTraceTag(2173075u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: UpdateAppPrincipalEndpointAuthorityAndRedirectUri: adding endpoint authority '{0}'. {1}", newEndpointAuthority, TaskContext.Current.ToString());
				appPrincipalConfiguration.ApplicationEndpointAuthorities.Add(newEndpointAuthority);
			}
			foreach (Uri redirectAddress in appPrincipalConfiguration.RedirectAddresses)
			{
				ULS.SendTraceTag(3463074u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: UpdateAppPrincipalEndpointAuthorityAndRedirectUri: removing old redirect uri '{0}'. {1}", redirectAddress.OriginalString, TaskContext.Current.ToString());
			}
			appPrincipalConfiguration.RedirectAddresses.Clear();
			foreach (Uri redirectUri in redirectUris)
			{
				ULS.SendTraceTag(3463075u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: UpdateAppPrincipalEndpointAuthorityAndRedirectUri: adding redirect uri '{0}'. {1}", (redirectUri == null) ? string.Empty : redirectUri.OriginalString, TaskContext.Current.ToString());
				appPrincipalConfiguration.RedirectAddresses.Add(redirectUri);
			}
			ULS.SendTraceTag(2173076u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: UpdateAppPrincipalEndpointAuthorityAndRedirectUri: updating app principal configuration. {0}", TaskContext.Current.ToString());
			try
			{
				manager.SetAppPrincipalConfiguration(appPrincipalConfiguration);
			}
			catch (SPPrincipalManagementException ex2)
			{
				if (!isLastRetry)
				{
					ULS.SendTraceTag(3486665u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPRemoteWebSiteDeploymentGroup: UpdateAppPrincipalEndpointAuthority: Exception when trying to set the app principal configuration for appPrincipal '{0}'. {1}", appPrincipalIdentifier, ex2.ToString());
					return false;
				}
				throw;
			}
			SPAppInstanceErrorTracker.PopErrorContext();
			ULS.SendTraceTag(2173077u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: UpdateAppPrincipalEndpointAuthorityAndRedirectUri: done updating app principal configuration. {0}", TaskContext.Current.ToString());
		}
		return true;
	}

	private static void PublishToSiteInternal(Site webSite, SPRemoteWebSiteAppPart fileBackedRemoteWebSiteAppPart, AntaresDeploymentClient client, RemoteWebSiteAccount account)
	{
		ULS.SendTraceTag(1704705u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: Deploy: Calling publish on website '{0}' with webDeployFilePath '{1}'. {2}", webSite.Name, fileBackedRemoteWebSiteAppPart.ExtractedWebDeployFilePath, TaskContext.Current.ToString());
		using (new SPMonitoredScope("SPRemoteWebSiteDeploymentGroup: Deploy: Publish"))
		{
			client.Publish(account.SubscriptionId, webSite, fileBackedRemoteWebSiteAppPart.ExtractedWebDeployFilePath);
		}
		ULS.SendTraceTag(1704706u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: Deploy: Done calling publish on website '{0}' with webDeployFilePath '{1}'. {2}", webSite.Name, fileBackedRemoteWebSiteAppPart.ExtractedWebDeployFilePath, TaskContext.Current.ToString());
	}

	public override TaskSuccess Rollback()
	{
		ULS.SendTraceTag(1704707u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: Rollback: Started. {0}", TaskContext.Current.ToString());
		TaskSuccess taskSuccess;
		using (new SPMonitoredScope("SPRemoteWebSiteDeploymentGroup: Rollback"))
		{
			taskSuccess = RollbackInternal();
		}
		ULS.SendTraceTag(1704708u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: Rollback: Finished. Success: '{0}'. {1}", taskSuccess.GetSuccess(), TaskContext.Current.ToString());
		return taskSuccess;
	}

	private TaskSuccess RollbackInternal()
	{
		bool flag = false;
		try
		{
			ConfigureClientAndAccount();
			flag = true;
		}
		catch (SecureStoreTargetApplicationNotFoundException)
		{
			ULS.SendTraceTag(2173078u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackInternal: No target app exists, which means rollback will not attempt to delete anything provisioned in the remote web host. {0}", TaskContext.Current.ToString());
		}
		if (flag)
		{
			VerifyAutoProvisionEnabled();
			string appInstallationProperty = GetAppInstallationProperty("WebSiteName");
			if (!string.IsNullOrEmpty(appInstallationProperty))
			{
				if (client.TryGetWebSite(account.SubscriptionId, account.WebSpaceName, appInstallationProperty, out var site) && site != null)
				{
					ULS.SendTraceTag(1704709u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackInternal: webSite '{0}' exists. Deleting it. {1}", site.Name, TaskContext.Current.ToString());
					PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_RemoteWebHost_Transient");
					client.DeleteWebSite(account.SubscriptionId, account.WebSpaceName, appInstallationProperty);
					PopErrorFromContext();
				}
				else
				{
					ULS.SendTraceTag(1704710u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackInternal: No webSite exists. Not calling delete. {0}", TaskContext.Current.ToString());
				}
			}
		}
		SPAppInstance.SetRemoteAppUrlById(TaskContext.Current.Session, null, base.SiteId, base.AppInstanceId);
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess SetReadOnly()
	{
		ULS.SendTraceTag(1704713u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: SetReadOnly: Started. {0}", TaskContext.Current.ToString());
		TaskSuccess taskSuccess = new BooleanTaskSuccess(s: true);
		ULS.SendTraceTag(1704714u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: SetReadOnly: Finished. Success '{0}'. {1}", taskSuccess.GetSuccess(), TaskContext.Current.ToString());
		return taskSuccess;
	}

	public override TaskSuccess UnSetReadOnly()
	{
		ULS.SendTraceTag(1704715u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: UnSetReadOnly: Started. {0}", TaskContext.Current.ToString());
		TaskSuccess taskSuccess = new BooleanTaskSuccess(s: true);
		ULS.SendTraceTag(1704716u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: UnSetReadOnly: Finished. Success '{0}'. {1}", taskSuccess.GetSuccess(), TaskContext.Current.ToString());
		return taskSuccess;
	}

	public override TaskSuccess CreateCopy()
	{
		ULS.SendTraceTag(1704717u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: CreateCopy: Started. {0}", TaskContext.Current.ToString());
		TaskSuccess taskSuccess = CreateCopyInternal();
		ULS.SendTraceTag(1704718u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: CreateCopy: Finished. Success '{0}'. {1}", taskSuccess, TaskContext.Current.ToString());
		return taskSuccess;
	}

	private TaskSuccess CreateCopyInternal()
	{
		ConfigureClientAndAccount();
		VerifyAutoProvisionEnabled();
		string text = GenerateWebSiteName();
		SetAppInstallationProperty("UpgradeWebSiteName", text);
		PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_RemoteWebHost_Transient");
		Site site = null;
		if (UsePublicAzure)
		{
			string text2 = GeneratePublicAzureWebSiteHostName(text);
			SetAppInstallationProperty("UpgradeWebSiteHostName", text2);
			site = client.CreatePublicAzureWebSite(account.SubscriptionId, account.WebSpaceName, account.WebSpaceRegion, text, new string[1] { text2 });
		}
		else
		{
			string text3 = GenerateWebSiteHostNameForUpgrade();
			SetAppInstallationProperty("UpgradeWebSiteHostName", text3);
			site = client.CreateWebSite(account.SubscriptionId, account.WebSpaceName, text, new string[1] { text3 });
		}
		PopErrorFromContext();
		SetWorkerInstanceCount(text);
		ULS.SendTraceTag(1979606u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: CreateCopyInternal: Created upgradeSite with name '{0}' hostname '{1}'. {2}", site.Name, site.HostNames.First(), TaskContext.Current.ToString());
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess UpgradeCopy()
	{
		ULS.SendTraceTag(1704722u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: UpgradeCopy: Started. {0}", TaskContext.Current.ToString());
		TaskSuccess taskSuccess = UpgradeCopyInternal();
		ULS.SendTraceTag(1704723u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: UpgradeCopy: Finished. Success '{0}'. {1}", taskSuccess, TaskContext.Current.ToString());
		return taskSuccess;
	}

	private TaskSuccess UpgradeCopyInternal()
	{
		ConfigureClientAndAccount();
		string appInstallationProperty = GetAppInstallationProperty("WebSiteName");
		string appInstallationProperty2 = GetAppInstallationProperty("UpgradeWebSiteName");
		Site site = null;
		PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_RemoteWebHost_Transient");
		client.TryGetWebSite(account.SubscriptionId, account.WebSpaceName, appInstallationProperty, out site);
		Site site2 = null;
		client.TryGetWebSite(account.SubscriptionId, account.WebSpaceName, appInstallationProperty2, out site2);
		PopErrorFromContext();
		OpenPackageAndPublishToSite(site2);
		if (IsAutoDeployedPrincipal())
		{
			UpdateAppPrincipalSettingsInWebConfig(site, site2);
		}
		else
		{
			ULS.SendTraceTag(2159956u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: UpgradeCopyInternal: Not updating app principal info because this app's principal is internal. {0}", TaskContext.Current.ToString());
		}
		return new BooleanTaskSuccess(s: true);
	}

	private void OpenPackageAndPublishToSite(Site webSite)
	{
		SPRemoteWebSiteDeploymentGroupTaskData sPRemoteWebSiteDeploymentGroupTaskData = (SPRemoteWebSiteDeploymentGroupTaskData)TaskState;
		KeyValuePair<Uri, string> keyValuePair = sPRemoteWebSiteDeploymentGroupTaskData.AppParts.First();
		using SPAppPackage sPAppPackage = (SPAppPackage)SPPackageFactory.CreatePackage(GetAppPackageStream(), extract: false);
		SPAppPart sPAppPart = (SPRemoteWebSiteAppPart)sPAppPackage.GetPart(keyValuePair.Key);
		SPRemoteWebSiteAppPart sPRemoteWebSiteAppPart = sPAppPart as SPRemoteWebSiteAppPart;
		PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Common_FileSystem");
		sPRemoteWebSiteAppPart.Extract(sPAppPackage.TempDirPath);
		PopErrorFromContext();
		PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_RemoteWebHost_Publish");
		PublishToSite(webSite, sPRemoteWebSiteAppPart, client, account);
		PopErrorFromContext();
	}

	public override TaskSuccess RollbackCreateOrUpgradeCopy()
	{
		ULS.SendTraceTag(1704729u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackCreateOrUpgradeCopy: Started. {0}", TaskContext.Current.ToString());
		TaskSuccess taskSuccess = RollbackCreateOrUpgradeCopyInternal();
		ULS.SendTraceTag(1704730u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackCreateOrUpgradeCopy: Finished. Success '{0}'. {1}", taskSuccess, TaskContext.Current.ToString());
		return taskSuccess;
	}

	private TaskSuccess RollbackCreateOrUpgradeCopyInternal()
	{
		ConfigureClientAndAccount();
		string appInstallationProperty = GetAppInstallationProperty("UpgradeWebSiteName");
		ULS.SendTraceTag(1704732u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackCreateOrUpgradeCopyInternal: upgradeSiteName is '{0}'. {1}", appInstallationProperty, TaskContext.Current.ToString());
		if (!string.IsNullOrEmpty(appInstallationProperty))
		{
			Site site = null;
			if (client.TryGetWebSite(account.SubscriptionId, account.WebSpaceName, appInstallationProperty, out site))
			{
				ULS.SendTraceTag(1704734u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackCreateOrUpgradeCopyInternal: Deleting site '{0}' on webspace '{1}'. {2}", appInstallationProperty, account.WebSpaceName, TaskContext.Current.ToString());
				PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_RemoteWebHost_Transient");
				client.DeleteWebSite(account.SubscriptionId, account.WebSpaceName, appInstallationProperty);
				PopErrorFromContext();
				SetAppInstallationProperty("UpgradeWebSiteName", null);
				SetAppInstallationProperty("UpgradeWebSiteHostName", null);
			}
			else
			{
				ULS.SendTraceTag(1704735u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackCreateOrUpgradeCopyInternal: upgradeSiteName was set in app installation properties but the site does not exist. Not deleting a site. {0}", TaskContext.Current.ToString());
			}
		}
		else
		{
			ULS.SendTraceTag(1704736u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackCreateOrUpgradeCopyInternal: upgradeSiteName was null, no work to do. {0}", TaskContext.Current.ToString());
		}
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess Swap()
	{
		ULS.SendTraceTag(1704737u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: Swap: Started. {0}", TaskContext.Current.ToString());
		TaskSuccess taskSuccess = SwapInternal();
		ULS.SendTraceTag(1704738u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: Swap: Finished. Success '{0}'. {1}", taskSuccess, TaskContext.Current.ToString());
		return taskSuccess;
	}

	private TaskSuccess SwapInternal()
	{
		ConfigureClientAndAccount();
		string appInstallationProperty = GetAppInstallationProperty("WebSiteName");
		string appInstallationProperty2 = GetAppInstallationProperty("UpgradeWebSiteName");
		Site site = null;
		Site site2 = null;
		PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_RemoteWebHost_Transient");
		client.TryGetWebSite(account.SubscriptionId, account.WebSpaceName, appInstallationProperty, out site);
		client.TryGetWebSite(account.SubscriptionId, account.WebSpaceName, appInstallationProperty2, out site2);
		ULS.SendTraceTag(1704772u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: SwapInternal: swapping original site '{0}' with upgrade site '{1}'. {2}", appInstallationProperty, appInstallationProperty2, TaskContext.Current.ToString());
		client.Swap(account.SubscriptionId, account.WebSpaceName, site, site2);
		ULS.SendTraceTag(1704773u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: SwapInternal: successfully swapped original site '{0}' with upgrade site '{1}'. {2}", appInstallationProperty, appInstallationProperty2, TaskContext.Current.ToString());
		PopErrorFromContext();
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess RollbackSwap()
	{
		ULS.SendTraceTag(1704774u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackSwap: Started. {0}", TaskContext.Current.ToString());
		TaskSuccess result = RollbackSwapInternal();
		ULS.SendTraceTag(1704775u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackSwap: Finished. Success '{0}'.", TaskContext.Current.ToString());
		return result;
	}

	private TaskSuccess RollbackSwapInternal()
	{
		ConfigureClientAndAccount();
		string appInstallationProperty = GetAppInstallationProperty("WebSiteName");
		Site site = null;
		client.TryGetWebSite(account.SubscriptionId, account.WebSpaceName, appInstallationProperty, out site);
		string appInstallationProperty2 = GetAppInstallationProperty("UpgradeWebSiteName");
		Site site2 = null;
		client.TryGetWebSite(account.SubscriptionId, account.WebSpaceName, appInstallationProperty2, out site2);
		string text = site2.HostNames.FirstOrDefault();
		string appInstallationProperty3 = GetAppInstallationProperty("UpgradeWebSiteHostName");
		if (text.Equals(appInstallationProperty3, StringComparison.Ordinal))
		{
			ULS.SendTraceTag(1704781u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackSwapInternal: upgradeWebSite '{0}' has Url '{1}', swap did not occur. {2}", appInstallationProperty2, text, TaskContext.Current.ToString());
		}
		else
		{
			ULS.SendTraceTag(1704782u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackSwapInternal: upgradeWebSite '{0}' has Url '{1}', swap did occur. Re-swapping. {2}", appInstallationProperty2, text, TaskContext.Current.ToString());
			if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.PublicAzureAutohostedApps) && text.StartsWith("temp-", StringComparison.OrdinalIgnoreCase))
			{
				site2.HostNames[0] = GeneratePublicAzureWebSiteHostName(site.Name);
				site.HostNames[0] = GeneratePublicAzureWebSiteHostName(site2.Name);
			}
			PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_RemoteWebHost_Transient");
			client.Swap(account.SubscriptionId, account.WebSpaceName, site, site2);
			PopErrorFromContext();
			ULS.SendTraceTag(1704783u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackSwapInternal: finished re-swapping upgradeSite and originalSite. {0}", TaskContext.Current.ToString());
		}
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess DeprovisionOriginal()
	{
		ULS.SendTraceTag(1704784u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: DeprovisionOriginal: Started. {0}", TaskContext.Current.ToString());
		TaskSuccess taskSuccess = DeprovisionOriginalInternal();
		ULS.SendTraceTag(1704785u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: DeprovisionOriginal: Finished. Success '{0}'. {1}", taskSuccess, TaskContext.Current.ToString());
		return taskSuccess;
	}

	private TaskSuccess DeprovisionOriginalInternal()
	{
		ConfigureClientAndAccount();
		string appInstallationProperty = GetAppInstallationProperty("WebSiteName");
		string appInstallationProperty2 = GetAppInstallationProperty("UpgradeWebSiteName");
		ULS.SendTraceTag(1704789u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: DeprovisionOriginalInternal: replacing installation property WebSiteName '{0}' with upgradeWebSiteName '{1}'. {2}", appInstallationProperty, appInstallationProperty2, TaskContext.Current.ToString());
		SetAppInstallationProperty("WebSiteName", appInstallationProperty2);
		ULS.SendTraceTag(1704790u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: DeprovisionOriginalInternal: deleting webSite '{0}'. {1}", appInstallationProperty, TaskContext.Current.ToString());
		PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_RemoteWebHost_Transient");
		client.DeleteWebSite(account.SubscriptionId, account.WebSpaceName, appInstallationProperty);
		PopErrorFromContext();
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess Restore()
	{
		ULS.SendTraceTag(1704791u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: Restore: Started. {0}", TaskContext.Current.ToString());
		ConfigureClientAndAccount();
		string appInstallationProperty = GetAppInstallationProperty("WebSiteName");
		if (client.TryGetWebSite(account.SubscriptionId, account.WebSpaceName, appInstallationProperty, out var _))
		{
			if (client.SetWebSiteEnabled(account.SubscriptionId, account.WebSpaceName, appInstallationProperty, enabled: true))
			{
				ULS.SendTraceTag(2242696u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackRestore: Enabled the site. {0}", TaskContext.Current.ToString());
			}
			else
			{
				ULS.SendTraceTag(2242697u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackRestore: Site was already enabled. {0}", TaskContext.Current.ToString());
			}
		}
		else
		{
			ULS.SendTraceTag(2242698u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPRemoteWebSiteDeploymentGroup: RollbackRestore: Site doesn't exist. Not performing any operations. {0}", TaskContext.Current.ToString());
		}
		ULS.SendTraceTag(1704792u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: Restore: Finished. {0}", TaskContext.Current.ToString());
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess RollbackRestore()
	{
		ULS.SendTraceTag(1704793u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackRestore: Started. {0}", TaskContext.Current.ToString());
		ConfigureClientAndAccount();
		string appInstallationProperty = GetAppInstallationProperty("WebSiteName");
		if (client.TryGetWebSite(account.SubscriptionId, account.WebSpaceName, appInstallationProperty, out var _))
		{
			if (client.SetWebSiteEnabled(account.SubscriptionId, account.WebSpaceName, appInstallationProperty, enabled: false))
			{
				ULS.SendTraceTag(2242699u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackRestore: Disabled the site. {0}", TaskContext.Current.ToString());
			}
			else
			{
				ULS.SendTraceTag(2242700u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPRemoteWebSiteDeploymentGroup: RollbackRestore: Site was already disabled. {0}", TaskContext.Current.ToString());
			}
		}
		else
		{
			ULS.SendTraceTag(2242701u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackRestore: Site doesn't exist. Not performing any operations. {0}", TaskContext.Current.ToString());
		}
		ULS.SendTraceTag(1704794u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackRestore: Finished. {0}", TaskContext.Current.ToString());
		return new BooleanTaskSuccess(s: true);
	}

	public void FinalDeploy()
	{
		ULS.SendTraceTag(1704795u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: FinalDeploy: Started. {0}", TaskContext.Current.ToString());
		try
		{
			using (new SPMonitoredScope("SPRemoteWebSiteDeploymentGroup: FinalDeploy"))
			{
				FinalDeployInternal();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2115715u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPRemoteWebSiteDeploymentGroup: FinalDeploy:  Failed to complete the fixup. Exception: {0} {1}", ex, TaskContext.Current.ToString());
			throw;
		}
		ULS.SendTraceTag(1704796u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: FinalDeploy: Finished. {0}", TaskContext.Current.ToString());
	}

	public void FinalRollback()
	{
		ULS.SendTraceTag(2466635u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: FinalDeployRollback: Nothing to do. {0}", TaskContext.Current.ToString());
	}

	private void FinalDeployInternal()
	{
		ConfigureClientAndAccount();
		string appInstallationProperty = GetAppInstallationProperty("UpgradeWebSiteName");
		if (string.IsNullOrEmpty(appInstallationProperty))
		{
			ULS.SendTraceTag(1704798u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: FinalDeployInternal: UpgradeWebSiteName was null, retrieving WebSiteName. {0}", TaskContext.Current.ToString());
			appInstallationProperty = GetAppInstallationProperty("WebSiteName");
		}
		else
		{
			ULS.SendTraceTag(1704799u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: FinalDeployInternal: UpgradeWebSiteName was not null, using it. {0}", TaskContext.Current.ToString());
		}
		ULS.SendTraceTag(1704800u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: FinalDeployInternal: webSiteName is '{0}'. {1}", appInstallationProperty, TaskContext.Current.ToString());
		PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_RemoteWebHost_Transient");
		client.TryGetWebSite(account.SubscriptionId, account.WebSpaceName, appInstallationProperty, out var site);
		PopErrorFromContext();
		ULS.SendTraceTag(1704803u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: FinalDeploy: Updating the web.config file. {0}", TaskContext.Current.ToString());
		UpdateConnectionStringSettingsInWebConfig(site);
		ULS.SendTraceTag(1704832u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: FinalDeploy: Done updating the web.config file. {0}", TaskContext.Current.ToString());
	}

	private void UpdateAppPrincipalSettingsInWebConfig(Site webSite)
	{
		GetAppPrincipalInfo(out var appPrincipalIdentifier, out var realm);
		DateTime notBefore;
		DateTime notAfter;
		SecureString secureString = ResetAppSecret(appPrincipalIdentifier, out notBefore, out notAfter);
		string clientSecret = SPSecureString.ToString(secureString);
		RemoteWebHostConfigurationSettings configSettings = new RemoteWebHostConfigurationSettings(appPrincipalIdentifier, clientSecret, null, notBefore.ToString(CultureInfo.InvariantCulture), notAfter.ToString(CultureInfo.InvariantCulture), realm, null);
		UpdateWebConfigFile(webSite, configSettings);
	}

	private void UpdateConnectionStringSettingsInWebConfig(Site webSite)
	{
		string connectionStringForConfigFile = GetConnectionStringForConfigFile();
		RemoteWebHostConfigurationSettings configSettings = new RemoteWebHostConfigurationSettings(null, null, null, null, null, null, connectionStringForConfigFile);
		UpdateWebConfigFile(webSite, configSettings);
	}

	private void UpdateAppPrincipalSettingsInWebConfig(Site oldWebSite, Site newWebSite)
	{
		GetAppPrincipalInfo(out var appPrincipalIdentifier, out var realm);
		GetAppSecretsFromSite(oldWebSite, out var primarySecret, out var secondarySecret, out var lastClientSecretUpdate, out var clientSecretExpirationDate);
		RemoteWebHostConfigurationSettings configSettings = new RemoteWebHostConfigurationSettings(appPrincipalIdentifier, primarySecret, secondarySecret, lastClientSecretUpdate, clientSecretExpirationDate, realm, null);
		UpdateWebConfigFile(newWebSite, configSettings);
	}

	private void GetAppSecretsFromSite(Site webSite, out string primarySecret, out string secondarySecret, out string lastClientSecretUpdate, out string clientSecretExpirationDate)
	{
		using TemporaryDirectory temporaryDirectory = new TemporaryDirectory();
		temporaryDirectory.EnsureDirectoryExists();
		string text = Path.Combine(temporaryDirectory.FullPath, "extractedWebDeployConfig.xml");
		GetWebSiteConfiguration(client, account, webSite, text);
		RemoteWebSiteConfigurationFile remoteWebSiteConfigurationFile = new RemoteWebSiteConfigurationFile(text);
		primarySecret = "";
		secondarySecret = null;
		lastClientSecretUpdate = "";
		clientSecretExpirationDate = "";
		bool flag = remoteWebSiteConfigurationFile.TryGetAppSettingsValue("ClientSecret", out primarySecret);
		if (!flag)
		{
			flag = remoteWebSiteConfigurationFile.TryGetAppSettingsValue("HostedAppSigningKey", out primarySecret);
		}
		if (!flag)
		{
			PushErrorToContext(SPAppInstanceErrorType.App, "AppLifecycleError_RemoteWebHost_Config");
			string text2 = webSite.HostNames.FirstOrDefault();
			ULS.SendTraceTag(2159958u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "SPRemoteWebSiteDeploymentGroup: GetAppSecretFromSite: No secret found for Site Name='{0}', WebSpace='{1}', State='{2}', Url='{4}'. {5}", webSite.Name, webSite.WebSpace, webSite.State, text2, TaskContext.Current.ToString());
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "RemoteWebHostMissingSecret", text2));
		}
		if (remoteWebSiteConfigurationFile.TryGetAppSettingsValue("SecondaryClientSecret", out secondarySecret))
		{
			ULS.SendTraceTag(3445967u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: GetAppSecretsFromSite: successfully got secondary secret. {0}", TaskContext.Current.ToString());
		}
		else
		{
			ULS.SendTraceTag(3445968u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: GetAppSecretsFromSite: failed to get secondary secret. {0}", TaskContext.Current.ToString());
		}
		if (!remoteWebSiteConfigurationFile.TryGetAppSettingsValue("LastClientSecretUpdate", out lastClientSecretUpdate))
		{
			ULS.SendTraceTag(3445969u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: GetAppSecretsFromSite: failed to get last client secret update date. {0}", TaskContext.Current.ToString());
		}
		if (!remoteWebSiteConfigurationFile.TryGetAppSettingsValue("ClientSecretExpirationDate", out clientSecretExpirationDate))
		{
			ULS.SendTraceTag(3445970u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: GetAppSecretsFromSite: failed to get client secret expiration date. {0}", TaskContext.Current.ToString());
		}
	}

	private void UpdateWebConfigFile(Site webSite, RemoteWebHostConfigurationSettings configSettings)
	{
		using (new SPMonitoredScope("SPRemoteWebSiteDeploymentGroup: UpdateWebConfigFile"))
		{
			ULS.SendTraceTag(1704835u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: UpdateWebConfigFile: Writing values to the config file. ClientId='{0}', ClientSecret='{1}', SecondaryClientSecret='{2}', Realm='{3}', SqlAzureConnectionString='{4}'. {5}", configSettings.ClientId, string.IsNullOrEmpty(configSettings.ClientSecret) ? "Null" : "NotNull", string.IsNullOrEmpty(configSettings.SecondaryClientSecret) ? "Null" : "NotNull", configSettings.Realm, string.IsNullOrEmpty(configSettings.SqlAzureConnectionString) ? "Null" : "NotNull", TaskContext.Current.ToString());
			using TemporaryDirectory temporaryDirectory = new TemporaryDirectory();
			temporaryDirectory.EnsureDirectoryExists();
			string text = Path.Combine(temporaryDirectory.FullPath, "extractedWebDeployConfig.xml");
			GetWebSiteConfiguration(client, account, webSite, text);
			RemoteWebSiteConfigurationFile remoteWebSiteConfigurationFile = new RemoteWebSiteConfigurationFile(text);
			if (configSettings.ClientId != null)
			{
				remoteWebSiteConfigurationFile.AddOrUpdateAppSettingsValue("ClientId", configSettings.ClientId);
			}
			if (configSettings.ClientSecret != null)
			{
				remoteWebSiteConfigurationFile.AddOrUpdateAppSettingsValue("ClientSecret", configSettings.ClientSecret);
			}
			if (configSettings.SecondaryClientSecret != null)
			{
				remoteWebSiteConfigurationFile.AddOrUpdateAppSettingsValue("SecondaryClientSecret", configSettings.SecondaryClientSecret);
			}
			if (configSettings.LastClientSecretUpdate != null)
			{
				remoteWebSiteConfigurationFile.AddOrUpdateAppSettingsValue("LastClientSecretUpdate", configSettings.LastClientSecretUpdate);
			}
			if (configSettings.ClientSecretExpirationDate != null)
			{
				remoteWebSiteConfigurationFile.AddOrUpdateAppSettingsValue("ClientSecretExpirationDate", configSettings.ClientSecretExpirationDate);
			}
			if (configSettings.Realm != null)
			{
				remoteWebSiteConfigurationFile.AddOrUpdateAppSettingsValue("Realm", configSettings.Realm);
			}
			if (configSettings.SqlAzureConnectionString != null)
			{
				remoteWebSiteConfigurationFile.AddOrUpdateAppSettingsValue("SqlAzureConnectionString", configSettings.SqlAzureConnectionString);
			}
			remoteWebSiteConfigurationFile.Save();
			SetWebSiteConfiguration(client, account, webSite, text);
		}
	}

	private string GetConnectionStringForConfigFile()
	{
		string connectionString = null;
		if (TryGetDatabaseConnectionString(out connectionString))
		{
			ULS.SendTraceTag(1704833u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: UpdateWebConfigFile: Successfully retrieved a connection string. Adding one to the config file. {0}", TaskContext.Current.ToString());
		}
		else
		{
			ULS.SendTraceTag(1704834u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: UpdateWebConfigFile: Failed to retrieve a connection string. Adding an empty value to the config file. {0}", TaskContext.Current.ToString());
			connectionString = "";
		}
		return connectionString;
	}

	private void GetAppPrincipalInfo(out string appPrincipalIdentifier, out string realm)
	{
		appPrincipalIdentifier = GetUnEncodedOAuthAppId();
		realm = SPSecurityTokenServiceDiscoveryManager.AuthenticationRealmForContext(SPServiceContext.Current);
	}

	private static SecureString ResetAppSecret(string appPrincipalIdentifier, out DateTime notBefore, out DateTime notAfter)
	{
		using (new SPMonitoredScope("SPRemoteWebSiteDeploymentGroup: ResetAppSecret"))
		{
			SPAppInstanceErrorTracker.PushErrorContext(SPAppInstanceErrorType.Configuration, typeof(SPRemoteWebSiteDeploymentGroup), "AppLifecycleError_RemoteWebHost_Principal");
			SPAppPrincipalManager manager = SPAppPrincipalManager.GetManager(SPServiceContext.Current);
			SPAppPrincipal appPrincipal = manager.LookupAppPrincipal(SPAppPrincipalIdentityProvider.External, SPAppPrincipalName.CreateFromAppPrincipalIdentifier(appPrincipalIdentifier));
			IEnumerable<SPAppPrincipalCredentialReference> appPrincipalCredentials = manager.GetAppPrincipalCredentials(appPrincipal);
			SecureString secureString = SPApplicationSecretManager.GenerateSecret(32);
			RegisterAppSecret(secureString, manager, appPrincipal, out notBefore, out notAfter);
			foreach (SPAppPrincipalCredentialReference item in appPrincipalCredentials)
			{
				ULS.SendTraceTag(2159960u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: ResetAppSecret: Deleting credential Id='{0}'. {1}", item.ID.ToString(), TaskContext.Current.ToString());
				manager.DeleteAppPrincipalCredential(item);
			}
			SPAppInstanceErrorTracker.PopErrorContext();
			return secureString;
		}
	}

	private static void RegisterAppSecret(SecureString secret, SPAppPrincipalManager manager, SPAppPrincipal appPrincipal, out DateTime notBefore, out DateTime notAfter)
	{
		notBefore = DateTime.UtcNow;
		notAfter = DateTime.UtcNow.AddYears(3);
		SPAppPrincipalCredential credential = SPAppPrincipalCredential.CreateFromSymmetricKey(secret, notBefore, notAfter);
		manager.AddAppPrincipalCredential(appPrincipal, credential);
	}

	private string GetUnEncodedOAuthAppId()
	{
		string text = GetAppInstallationProperty("UnencodedOAuthAppId");
		if (string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(3445971u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: GetUnEncodedOAuthAppId: no app principal id was stored in installation properties, getting it off the app instance. {0}", TaskContext.Current.ToString());
			SPAppInstance byId = SPAppInstance.GetById(base.SiteId, base.WebId, base.AppInstanceId);
			ULS.SendTraceTag(1712384u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: GetUnEncodedOAuthAppId: Decoding OAuthAppId '{0}'. {1}", byId.AppPrincipalId, TaskContext.Current.ToString());
			text = SPAppPrincipalInfo.GetClientIdFromAppPrincipalEncodedClaim(byId.AppPrincipalId);
			SetAppInstallationProperty("UnencodedOAuthAppId", text);
		}
		else
		{
			ULS.SendTraceTag(3445972u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: GetUnEncodedOAuthAppId: pulled '{0}' from installation properties. {1}", text, TaskContext.Current.ToString());
		}
		return text;
	}

	public void SetConnectionStringParts(string sssTargetAppId, string databaseName, Guid serverReferenceId)
	{
		SetAppInstallationProperty("DatabaseCredentialsTargetAppId", sssTargetAppId);
		SetAppInstallationProperty("DatabaseName", databaseName);
		SetAppInstallationProperty("ServerReferenceId", serverReferenceId.ToString());
	}

	internal static void GetWebSiteConfigurationInternal(AntaresDeploymentClient client, RemoteWebSiteAccount account, Site webSite, string configFilePath)
	{
		SPAppInstanceErrorTracker.PushErrorContext(SPAppInstanceErrorType.Transient, typeof(SPRemoteWebSiteDeploymentGroup), "AppLifecycleError_RemoteWebHost_Transient");
		client.GetSiteWebConfiguration(account.SubscriptionId, webSite, configFilePath);
		SPAppInstanceErrorTracker.PopErrorContext();
	}

	internal static void SetWebSiteConfigurationInternal(AntaresDeploymentClient client, RemoteWebSiteAccount account, Site webSite, string configFilePath)
	{
		SPAppInstanceErrorTracker.PushErrorContext(SPAppInstanceErrorType.Transient, typeof(SPRemoteWebSiteDeploymentGroup), "AppLifecycleError_RemoteWebHost_Transient");
		client.SetSiteWebConfiguration(account.SubscriptionId, webSite, configFilePath);
		SPAppInstanceErrorTracker.PopErrorContext();
	}

	public Dictionary<string, ITokenValue> GetTokens()
	{
		string appInstallationProperty = GetAppInstallationProperty("RemoteWebUrl");
		Dictionary<string, ITokenValue> dictionary = new Dictionary<string, ITokenValue>();
		dictionary.Add("remoteAppUrl", new StringTokenValue(appInstallationProperty));
		return dictionary;
	}

	private Version GetAppPackageVersion()
	{
		return ((SPRemoteWebSiteDeploymentGroupTaskData)TaskState).PackageVersion;
	}

	private bool IsAutoDeployedPrincipal()
	{
		return ((SPRemoteWebSiteDeploymentGroupTaskData)TaskState).IsAutoDeployedPrincipal;
	}

	private string GetAppIdentifier()
	{
		return GetUnEncodedOAuthAppId();
	}

	internal string GenerateWebSiteName()
	{
		if (!DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.PublicAzureAutohostedApps))
		{
			return EncodeName(base.SiteId, base.AppInstanceId, GetAppPackageVersion());
		}
		using (SPAppPackage sPAppPackage = (SPAppPackage)SPPackageFactory.CreatePackage(GetAppPackageStream(), extract: false))
		{
			string text = ConvertAppNameToFriendlyUrl(sPAppPackage.AppManifest.Name);
			if (!string.IsNullOrEmpty(text))
			{
				return GeneratePublicAzureWebSiteName(text, base.AppInstanceId, GetAppPackageVersion());
			}
		}
		return EncodeName(base.SiteId, base.AppInstanceId, GetAppPackageVersion());
	}

	internal static string GeneratePublicAzureWebSiteName(string appName, Guid instanceId, Version version)
	{
		string text = version.ToString().Replace(".", "-");
		string text2 = instanceId.ToString("D");
		int num = 60 - text.Length - text2.Length - 2;
		if (appName.Length > num)
		{
			appName = appName.Substring(0, num);
		}
		return $"{appName}-{text2}-{text}";
	}

	internal static string ConvertAppNameToFriendlyUrl(string appName)
	{
		if (string.IsNullOrEmpty(appName))
		{
			return null;
		}
		appName = appName.Replace(" ", "-");
		appName = Regex.Replace(appName, "[^A-Za-z0-9-]", "");
		appName = appName.Trim('-');
		return appName;
	}

	internal static string EncodeName(Guid siteId, Guid appInstanceId, Version version)
	{
		if (version == null)
		{
			throw new ArgumentNullException("version");
		}
		byte[] array = siteId.ToByteArray();
		byte[] array2 = appInstanceId.ToByteArray();
		byte[] array3 = new byte[array.Length + array2.Length];
		Buffer.BlockCopy(array, 0, array3, 0, 16);
		Buffer.BlockCopy(array2, 0, array3, 16, 16);
		string text = Convert.ToBase64String(array3);
		ULS.SendTraceTag(1979612u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPRemoteWebSiteDeploymentGroup: EncodeName: base64 string before removing illegal characters is '{0}'. {1}", text, TaskContext.Current.ToString());
		string text2 = version.ToString();
		string text3 = text.Replace("/", "").Replace('+', '-').TrimEnd('=');
		text2 = text2.Replace('.', '-');
		ULS.SendTraceTag(1979613u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPRemoteWebSiteDeploymentGroup: EncodeName: base64 string after removing illegal characters is '{0}'. {1}", text3, TaskContext.Current.ToString());
		string text4 = text3 + text2;
		ULS.SendTraceTag(1979614u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: GenerateWebSiteNameName: generated website name is '{0}'. {1}", text4, TaskContext.Current.ToString());
		return text4;
	}

	private string GenerateWebSiteHostName()
	{
		string appIdentifier = GetAppIdentifier();
		ULS.SendTraceTag(1979619u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: GenerateWebSiteHostName: generated website hostname is '{0}'. {1}", appIdentifier, TaskContext.Current.ToString());
		return appIdentifier;
	}

	private string GeneratePublicAzureWebSiteHostName(string webSiteName)
	{
		return string.Format(CultureInfo.InvariantCulture, account.HostNameFormat, new object[1] { webSiteName });
	}

	private string GenerateWebSiteHostNameForUpgrade()
	{
		string appIdentifier = GetAppIdentifier();
		string text = GetAppPackageVersion().ToString().Replace(".", "-");
		string text2 = appIdentifier + "-" + text;
		ULS.SendTraceTag(1979648u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: GenerateWebSiteHostNameForUpgrade: generated website hostname for upgrade is '{0}'. {1}", text2, TaskContext.Current.ToString());
		return text2;
	}

	internal void SetTaskState(Version version, bool isAutoDeployedPrincipal)
	{
		if (version == null)
		{
			throw new ArgumentNullException("version");
		}
		((SPRemoteWebSiteDeploymentGroupTaskData)TaskState).PackageVersion = version;
		((SPRemoteWebSiteDeploymentGroupTaskData)TaskState).IsAutoDeployedPrincipal = isAutoDeployedPrincipal;
	}

	private bool TryGetDatabaseConnectionString(out string connectionString)
	{
		string appInstallationProperty = GetAppInstallationProperty("DatabaseCredentialsTargetAppId");
		if (string.IsNullOrEmpty(appInstallationProperty))
		{
			connectionString = null;
			return false;
		}
		string appInstallationProperty2 = GetAppInstallationProperty("DatabaseName");
		Guid serverReferenceId = Guid.Parse(GetAppInstallationProperty("ServerReferenceId"));
		connectionString = SPDatabaseDeploymentGroup.GetConnectionStringForApp(appInstallationProperty, base.SiteId, appInstallationProperty2, serverReferenceId);
		return true;
	}

	public TaskSuccess SecretRoll()
	{
		throw new NotImplementedException();
	}

	public TaskSuccess RollbackSecretRoll(bool overwrite)
	{
		ConfigureClientAndAccount();
		string appInstallationProperty = GetAppInstallationProperty("WebSiteName");
		Site site = null;
		if (!client.TryGetWebSite(account.SubscriptionId, account.WebSpaceName, appInstallationProperty, out site))
		{
			ULS.SendTraceTag(3445974u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "SPRemoteWebSiteDeploymentGroup: RollbackSecretRoll: Unable to get website '{0}' on webspace '{1}' on subscription '{2}' and endpoint '{3}'. {4}", appInstallationProperty, account.WebSpaceName, account.SubscriptionId, account.ServiceEndpoint, TaskContext.Current.ToString());
			return new BooleanTaskSuccess(s: false);
		}
		ULS.SendTraceTag(3445975u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackSecretRoll: starting secret roll for website '{0}' on webspace '{1}' on subscription '{2}' and endpoint '{3}'. {4}", site.Name, account.WebSpaceName, account.SubscriptionId, account.ServiceEndpoint, TaskContext.Current.ToString());
		if (!overwrite)
		{
			ULS.SendTraceTag(3962972u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackSecretRoll: Checking last secret roll time to make sure it wasn't within 24 hours.");
			DateTime lastSecretRollTime = GetLastSecretRollTime(site);
			ULS.SendTraceTag(3962973u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackSecretRoll: Last secret roll time: {0}", lastSecretRollTime.ToString());
			if (DateTime.UtcNow < lastSecretRollTime.AddHours(24.0))
			{
				ULS.SendTraceTag(3962974u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackSecretRoll: Last secret roll time was within 24 hours. Skipping secret roll.");
				return new BooleanTaskSuccess(s: true);
			}
		}
		return RollbackSecretRollInternal(site, overwrite);
	}

	private TaskSuccess RollbackSecretRollInternal(Site webSite, bool overwrite)
	{
		int num = 0;
		int num2 = 4;
		string appInstallationProperty = GetAppInstallationProperty("SecretState");
		SecureString secret = null;
		bool flag = false;
		try
		{
			while (!flag && num < num2)
			{
				ULS.SendTraceTag(3445977u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackSecretRoll: currentIteration '{0}', maxIteration '{1}'. {2}", num, num2, TaskContext.Current.ToString());
				switch (appInstallationProperty)
				{
				case null:
				case "":
					CreateSecretAndStoreInWebConfig(webSite, out secret);
					break;
				case "CreatedSecret":
					RegisterSecretWithBec(GetUnEncodedOAuthAppId(), secret, webSite);
					break;
				case "RegisteredSecret":
					SwapSecrets(webSite, overwrite);
					break;
				case "SwappedSecret":
					if (overwrite)
					{
						RemoveOldSecretsFromBec(GetUnEncodedOAuthAppId());
					}
					SetAppInstallationProperty("SecretState", null);
					flag = true;
					break;
				}
				num++;
				appInstallationProperty = GetAppInstallationProperty("SecretState");
			}
		}
		finally
		{
			secret?.Dispose();
		}
		if (flag)
		{
			ULS.SendTraceTag(3445978u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackSecretRollInternal: secret roll complete. {0}", TaskContext.Current.ToString());
			return new BooleanTaskSuccess(s: true);
		}
		ULS.SendTraceTag(3445979u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackSecretRollInternal: secret roll is not complete. returning false. workcomplete '{0}', currentIterations '{1}'", flag, num, TaskContext.Current.ToString());
		return new BooleanTaskSuccess(s: false);
	}

	internal void CreateSecretAndStoreInWebConfig(Site webSite, out SecureString secret)
	{
		SecureString secureString = SPApplicationSecretManager.GenerateSecret(32);
		using TemporaryDirectory temporaryDirectory = new TemporaryDirectory();
		temporaryDirectory.EnsureDirectoryExists();
		string text = Path.Combine(temporaryDirectory.FullPath, "extractedWebDeployConfig.xml");
		GetWebSiteConfiguration(client, account, webSite, text);
		RemoteWebSiteConfigurationFile remoteWebSiteConfigurationFile = new RemoteWebSiteConfigurationFile(text);
		remoteWebSiteConfigurationFile.AddOrUpdateAppSettingsValue("SecondaryClientSecret", SPSecureString.ToString(secureString));
		remoteWebSiteConfigurationFile.Save();
		SetWebSiteConfiguration(client, account, webSite, text);
		SetAppInstallationProperty("SecretState", "CreatedSecret");
		ULS.SendTraceTag(3445980u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: CreateSecret: successfully created & stored the new secret in the web.config. {0}", TaskContext.Current.ToString());
		secret = secureString.Copy();
	}

	internal void SwapSecrets(Site webSite, bool overwrite)
	{
		using TemporaryDirectory temporaryDirectory = new TemporaryDirectory();
		temporaryDirectory.EnsureDirectoryExists();
		string text = Path.Combine(temporaryDirectory.FullPath, "extractedWebDeployConfig.xml");
		GetWebSiteConfiguration(client, account, webSite, text);
		RemoteWebSiteConfigurationFile remoteWebSiteConfigurationFile = new RemoteWebSiteConfigurationFile(text);
		string value = "";
		if (!remoteWebSiteConfigurationFile.TryGetAppSettingsValue("SecondaryClientSecret", out value))
		{
			ULS.SendTraceTag(3445981u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: SwapSecretsIfNeeded: no secondary secret exists, nothing to swap. {0}", TaskContext.Current.ToString());
			SetAppInstallationProperty("SecretState", null);
			return;
		}
		string value2 = "";
		if (!remoteWebSiteConfigurationFile.TryGetAppSettingsValue("ClientSecret", out value2))
		{
			ULS.ShipAssertTag(3445982u, ULSCat.msoulscat_WSS_AppDeployment, false, "SPRemoteWebSiteDeploymentGroup: SwapSecretsIfNeeded: there was no primary secret found in the webconfig for website '{0}' on webspace '{1}' on subscription '{2}' and endpoint '{3}'", webSite.Name, account.WebSpaceName, account.SubscriptionId, account.ServiceEndpoint);
			ULS.SendTraceTag(3445983u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "SPRemoteWebSiteDeploymentGroup: SwapSecretsIfNeeded: there was no primary secret found in the webconfig for website '{0}' on webspace '{1}' on subscription '{2}' and endpoint '{3}'. {4}", webSite.Name, account.WebSpaceName, account.SubscriptionId, account.ServiceEndpoint, TaskContext.Current.ToString());
			throw new InvalidOperationException("primary secret not found in app web.config");
		}
		remoteWebSiteConfigurationFile.AddOrUpdateAppSettingsValue("ClientSecret", value);
		if (overwrite)
		{
			remoteWebSiteConfigurationFile.AddOrUpdateAppSettingsValue("SecondaryClientSecret", string.Empty);
		}
		else
		{
			remoteWebSiteConfigurationFile.AddOrUpdateAppSettingsValue("SecondaryClientSecret", value2);
		}
		remoteWebSiteConfigurationFile.Save();
		SetWebSiteConfiguration(client, account, webSite, text);
		SetAppInstallationProperty("SecretState", "SwappedSecret");
		ULS.SendTraceTag(3445984u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: SwapSecretsIfNeeded: successfully swapped secret. {0}", TaskContext.Current.ToString());
	}

	internal void RemoveOldSecretsFromBec(string appPrincipalIdentifier)
	{
		try
		{
			SPAppPrincipalManager manager = SPAppPrincipalManager.GetManager(SPServiceContext.Current);
			SPAppPrincipal appPrincipal = manager.LookupAppPrincipal(SPAppPrincipalIdentityProvider.External, SPAppPrincipalName.CreateFromAppPrincipalIdentifier(appPrincipalIdentifier));
			IEnumerable<SPAppPrincipalCredentialReference> appPrincipalCredentials = manager.GetAppPrincipalCredentials(appPrincipal);
			SPAppPrincipalCredentialReference sPAppPrincipalCredentialReference = null;
			foreach (SPAppPrincipalCredentialReference item in appPrincipalCredentials)
			{
				if (sPAppPrincipalCredentialReference == null)
				{
					sPAppPrincipalCredentialReference = item;
				}
				else if (item.NotBefore > sPAppPrincipalCredentialReference.NotBefore)
				{
					sPAppPrincipalCredentialReference = item;
				}
			}
			if (sPAppPrincipalCredentialReference == null)
			{
				return;
			}
			foreach (SPAppPrincipalCredentialReference item2 in appPrincipalCredentials)
			{
				if (item2.NotBefore < sPAppPrincipalCredentialReference.NotBefore)
				{
					ULS.SendTraceTag(3445986u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: ResetAppSecret: Deleting expired credential Id='{0}'. {1}", item2.ID.ToString(), TaskContext.Current.ToString());
					manager.DeleteAppPrincipalCredential(item2);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(3445987u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPRemoteWebSiteDeploymentGroup: RemoveExpiredSecretsFromBec: Caught an exception while trying to remove expired secrets. This will not cause secret roll to fail. {0}", ex.ToString());
		}
	}

	internal void RegisterSecretWithBec(string appPrincipalIdentifier, SecureString secret, Site webSite)
	{
		if (secret == null)
		{
			string secondarySecret = null;
			GetAppSecretsFromSite(webSite, out var _, out secondarySecret, out var _, out var _);
			if (string.IsNullOrEmpty(secondarySecret))
			{
				ULS.SendTraceTag(3446017u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPRemoteWebSiteDeploymentGroup: RegisterSecretWithBec: could not get secret from web.config. going back a step. {0}", TaskContext.Current.ToString());
				SetAppInstallationProperty("SecretState", null);
				throw new InvalidOperationException("secondary secret is not in the web.config");
			}
			secret = SPSecureString.FromString(secondarySecret);
			ULS.SendTraceTag(3446016u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RegisterSecretWithBec: got secret from web.config of length '{0}'. {1}", secret.Length, TaskContext.Current.ToString());
		}
		SPAppInstanceErrorTracker.PushErrorContext(SPAppInstanceErrorType.Configuration, typeof(SPRemoteWebSiteDeploymentGroup), "AppLifecycleError_RemoteWebHost_Principal");
		SPAppPrincipalManager manager = SPAppPrincipalManager.GetManager(SPServiceContext.Current);
		SPAppPrincipal appPrincipal = manager.LookupAppPrincipal(SPAppPrincipalIdentityProvider.External, SPAppPrincipalName.CreateFromAppPrincipalIdentifier(appPrincipalIdentifier));
		RegisterAppSecret(secret, manager, appPrincipal, out var notBefore, out var notAfter);
		SPAppInstanceErrorTracker.PopErrorContext();
		RemoteWebHostConfigurationSettings configSettings = new RemoteWebHostConfigurationSettings(null, null, null, notBefore.ToString(CultureInfo.InvariantCulture), notAfter.ToString(CultureInfo.InvariantCulture), null, null);
		UpdateWebConfigFile(webSite, configSettings);
		SetAppInstallationProperty("SecretState", "RegisteredSecret");
		ULS.SendTraceTag(3446019u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RegisterSecretWithBec: successfully registered the new secret with BEC for app principal '{0}'. {1}", appPrincipalIdentifier, TaskContext.Current.ToString());
	}

	internal DateTime GetLastSecretRollTime(Site webSite)
	{
		using TemporaryDirectory temporaryDirectory = new TemporaryDirectory();
		temporaryDirectory.EnsureDirectoryExists();
		string text = Path.Combine(temporaryDirectory.FullPath, "extractedWebDeployConfig.xml");
		GetWebSiteConfiguration(client, account, webSite, text);
		RemoteWebSiteConfigurationFile remoteWebSiteConfigurationFile = new RemoteWebSiteConfigurationFile(text);
		if (!remoteWebSiteConfigurationFile.TryGetAppSettingsValue("LastClientSecretUpdate", out var value))
		{
			return DateTime.MinValue;
		}
		return DateTime.Parse(value, CultureInfo.InvariantCulture);
	}

	public override TaskSuccess Recycle()
	{
		ULS.SendTraceTag(4216017u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: Recycle: Disabling the web site provisioned in the remote web host. {0}", TaskContext.Current.ToString());
		return ChangeWebSiteEnabledState(enable: false);
	}

	public override TaskSuccess RestoreFromRecycleBin()
	{
		ULS.SendTraceTag(4216018u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RestoreFromRecycleBin: Enabling the web site provisioned in the remote web host. {0}", TaskContext.Current.ToString());
		return ChangeWebSiteEnabledState(enable: true);
	}

	internal TaskSuccess ChangeWebSiteEnabledState(bool enable)
	{
		bool flag = false;
		try
		{
			ConfigureClientAndAccount();
			flag = true;
		}
		catch (SecureStoreTargetApplicationNotFoundException)
		{
			ULS.SendTraceTag(4216019u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: Recycle/Restore: No target app exists, which means recycle/restore will not attempt to enable/disable anything provisioned in the remote web host. {0}", TaskContext.Current.ToString());
		}
		if (flag)
		{
			VerifyAutoProvisionEnabled();
			string appInstallationProperty = GetAppInstallationProperty("WebSiteName");
			if (!string.IsNullOrEmpty(appInstallationProperty))
			{
				if (client.TryGetWebSite(account.SubscriptionId, account.WebSpaceName, appInstallationProperty, out var site) && site != null)
				{
					ULS.SendTraceTag(4216020u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: Recycle/Restore: webSite '{0}' exists. Enabling/Disabling it. {1}", site.Name, TaskContext.Current.ToString());
					PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_RemoteWebHost_Transient");
					client.SetWebSiteEnabled(account.SubscriptionId, account.WebSpaceName, appInstallationProperty, enable);
					PopErrorFromContext();
				}
				else
				{
					ULS.SendTraceTag(4216021u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: Recycle/Restore: No webSite exists. Not calling enable/disable. {0}", TaskContext.Current.ToString());
				}
			}
		}
		return new BooleanTaskSuccess(s: true);
	}
}
