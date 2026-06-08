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

namespace Microsoft.SharePoint.Packaging
{
	// Token: 0x02001DA4 RID: 7588
	[UrlSource]
	internal sealed class SPRemoteWebSiteDeploymentGroup : SPCopyUpgradeAppDeploymentGroup, IConnectionStringDestination, IFinalDeploy, ITokenSource, ISecretRoll
	{
		// Token: 0x06012BE4 RID: 76772 RVA: 0x0072CDB5 File Offset: 0x0072AFB5
		public SPRemoteWebSiteDeploymentGroup()
		{
		}

		// Token: 0x06012BE5 RID: 76773 RVA: 0x0072CDBD File Offset: 0x0072AFBD
		internal SPRemoteWebSiteDeploymentGroup(IEnumerable<SPAppPart> appParts)
			: base(appParts, new SPRemoteWebSiteDeploymentGroupTaskData())
		{
		}

		// Token: 0x17005AC9 RID: 23241
		// (get) Token: 0x06012BE6 RID: 76774 RVA: 0x0072CDCB File Offset: 0x0072AFCB
		// (set) Token: 0x06012BE7 RID: 76775 RVA: 0x0072CDD3 File Offset: 0x0072AFD3
		internal AntaresDeploymentClient DeploymentClient
		{
			get
			{
				return this.client;
			}
			set
			{
				this.client = value;
			}
		}

		// Token: 0x17005ACA RID: 23242
		// (get) Token: 0x06012BE8 RID: 76776 RVA: 0x0072CDDC File Offset: 0x0072AFDC
		// (set) Token: 0x06012BE9 RID: 76777 RVA: 0x0072CDE4 File Offset: 0x0072AFE4
		internal RemoteWebSiteAccount Account
		{
			get
			{
				return this.account;
			}
			set
			{
				this.account = value;
			}
		}

		// Token: 0x17005ACB RID: 23243
		// (get) Token: 0x06012BEA RID: 76778 RVA: 0x0072CDED File Offset: 0x0072AFED
		internal bool UsePublicAzure
		{
			get
			{
				return this.usePublicAzure;
			}
		}

		// Token: 0x06012BEB RID: 76779 RVA: 0x0072CDF8 File Offset: 0x0072AFF8
		internal void ConfigureClientAndAccount()
		{
			if (!this.clientAndAccountConfigured)
			{
				base.PushErrorToContext(SPAppInstanceErrorType.Configuration, "AppLifecycleError_RemoteWebHost_Setup");
				ULS.SendTraceTag(1704670U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: ConfigureClientAndAccount: Configuring client and account. {0}", new object[] { TaskContext.Current.ToString() });
				AntaresConfiguration antaresConfiguration;
				if (!DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.PublicAzureAutohostedApps, null))
				{
					this.account = new RemoteWebSiteAccount(SPServiceContext.Current);
					this.account.Initialize();
					Uri serviceEndpoint = this.account.ServiceEndpoint;
					string userName = this.account.UserName;
					SecureString password = this.account.Password;
					antaresConfiguration = new AntaresConfiguration(serviceEndpoint, userName, SPSecureString.ToString(password));
				}
				else
				{
					SPSite spsite = SPSite.TryGetSiteById(base.SiteId);
					AzureDeploymentManager azureDeploymentManager = new AzureDeploymentManager(spsite);
					this.account = azureDeploymentManager.GetAzureAccount();
					this.account.Initialize();
					ULS.SendTraceTag(4507803U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Initialized public azure account with subscription id: {0}", new object[] { this.account.SubscriptionId });
					Uri serviceEndpoint2 = this.account.ServiceEndpoint;
					X509Certificate2 certificate = this.account.Certificate;
					if (certificate == null)
					{
						ULS.SendTraceTag(4507804U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Could not find management certificate. Make sure it is in the personal cert store of the timer service account.");
					}
					else
					{
						ULS.SendTraceTag(4507805U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Found certificate. Includes private key: {0}", new object[] { certificate.HasPrivateKey });
					}
					antaresConfiguration = new AntaresConfiguration(serviceEndpoint2, certificate, this.account.HostNameFormat);
					this.usePublicAzure = true;
				}
				this.client = new AntaresDeploymentClient(antaresConfiguration);
				this.clientAndAccountConfigured = true;
				base.PopErrorFromContext();
			}
		}

		// Token: 0x17005ACC RID: 23244
		// (get) Token: 0x06012BEC RID: 76780 RVA: 0x0072CFA0 File Offset: 0x0072B1A0
		internal SPAppScaleProfilePersistedObject ScaleProfile
		{
			get
			{
				if (this.scaleProfile == null)
				{
					this.scaleProfile = SPAppScaleProfilePersistedObject.GetOrCreate();
				}
				return this.scaleProfile;
			}
		}

		// Token: 0x06012BED RID: 76781 RVA: 0x0072CFC1 File Offset: 0x0072B1C1
		public override int GetEstimatedDurationMinutes()
		{
			return 5;
		}

		// Token: 0x06012BEE RID: 76782 RVA: 0x0072CFC4 File Offset: 0x0072B1C4
		public override TaskSuccess Deploy()
		{
			ULS.SendTraceTag(1704672U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: Deploy: Started. {0}", new object[] { TaskContext.Current.ToString() });
			if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.ODPDepracateAutohostedApps, base.SiteSubscriptionId))
			{
				ULS.SendTraceTag(6034464U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Throwing Antares not supported exception.");
				base.PushErrorToContext(SPAppInstanceErrorType.Configuration, "AppLifecycleError_RemoteWebHost_Deprecated");
				throw new AntaresDeploymentException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleError_RemoteWebHost_Deprecated", new object[0]));
			}
			TaskSuccess taskSuccess;
			using (new SPMonitoredScope("SPRemoteWebSiteDeploymentGroup: Deploy"))
			{
				taskSuccess = this.DeployInternal();
			}
			ULS.SendTraceTag(1704673U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: Deploy: Finished. Success: '{0}'. {1}", new object[]
			{
				taskSuccess.GetSuccess(),
				TaskContext.Current.ToString()
			});
			return taskSuccess;
		}

		// Token: 0x06012BEF RID: 76783 RVA: 0x0072D0B4 File Offset: 0x0072B2B4
		private TaskSuccess DeployInternal()
		{
			this.ConfigureClientAndAccount();
			this.VerifyAutoProvisionEnabled();
			string text = this.GenerateWebSiteName();
			base.SetAppInstallationProperty("WebSiteName", text);
			base.PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_RemoteWebHost_Transient");
			Site site = null;
			if (this.UsePublicAzure)
			{
				string text2 = this.GeneratePublicAzureWebSiteHostName(text);
				ULS.SendTraceTag(4507806U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: DeployInternal: creating webSite '{0}' with hostname '{1}'. {2}", new object[]
				{
					text,
					text2,
					TaskContext.Current.ToString()
				});
				site = this.client.CreatePublicAzureWebSite(this.account.SubscriptionId, this.account.WebSpaceName, this.account.WebSpaceRegion, text, new string[] { text2 });
			}
			else
			{
				string text3 = this.GenerateWebSiteHostName();
				ULS.SendTraceTag(1704675U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: DeployInternal: creating webSite '{0}' with hostname '{1}'. {2}", new object[]
				{
					text,
					text3,
					TaskContext.Current.ToString()
				});
				try
				{
					site = this.client.CreateWebSite(this.account.SubscriptionId, this.account.WebSpaceName, text, new string[] { text3 });
				}
				catch (AntaresDeploymentException ex)
				{
					int extendedErrorCode = ex.ExtendedErrorCode;
					if (extendedErrorCode == 3001)
					{
						base.PushErrorToContext(SPAppInstanceErrorType.Configuration, "AppLifecycleError_RemoteWebHost_Publish");
						throw new AntaresDeploymentException("Sorry, you have reached the limit of apps you can install which use Access, Azure SQL Databases or Azure Web Sites. You can free up space by removing unused apps.");
					}
					throw ex;
				}
			}
			base.PopErrorFromContext();
			ULS.SendTraceTag(1704721U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: DeployInternal: Created webSite with name '{0}' hostname '{1}'. {2}", new object[]
			{
				site.Name,
				site.HostNames.First<string>(),
				TaskContext.Current.ToString()
			});
			this.OpenPackageAndPublishToSite(site);
			string text4 = site.HostNames.FirstOrDefault<string>();
			Uri uri = new Uri(string.Format(CultureInfo.InvariantCulture, "https://{0}", new object[] { text4 }), UriKind.Absolute);
			base.SetAppInstallationProperty("RemoteWebUrl", uri.OriginalString);
			SPAppInstance.SetRemoteAppUrlById(uri, base.SiteId, base.AppInstanceId);
			if (this.IsAutoDeployedPrincipal())
			{
				Uri uri2 = new Uri(string.Format(CultureInfo.InvariantCulture, "https://{0}/Redirect_uri.aspx", new object[] { text4 }), UriKind.Absolute);
				if (!SPRemoteWebSiteDeploymentGroup.UpdateAppPrincipalEndpointAuthorityAndRedirectUri(this.GetUnEncodedOAuthAppId(), new List<string>(1) { uri.Authority }, new List<Uri>(1) { uri2 }, base.IsLastRetry))
				{
					return new BooleanTaskSuccess(false);
				}
				this.UpdateAppPrincipalSettingsInWebConfig(site);
			}
			else
			{
				ULS.SendTraceTag(2159952U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: DeployInternal: Not updating app principal info because this app's principal is internal. {0}", new object[] { TaskContext.Current.ToString() });
			}
			this.SetWorkerInstanceCount(text);
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012BF0 RID: 76784 RVA: 0x0072D398 File Offset: 0x0072B598
		private void SetWorkerInstanceCount(string webSiteName)
		{
			base.PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_RemoteWebHost_Transient");
			SiteConfig webSiteConfig = this.client.GetWebSiteConfig(this.account.SubscriptionId, this.account.WebSpaceName, webSiteName);
			base.PopErrorFromContext();
			if (webSiteConfig.NumberOfWorkers == this.ScaleProfile.RemoteWebHostInstanceCount)
			{
				ULS.SendTraceTag(1979604U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: Deploy: the deployed website's NumberOfWorkers ('{0}') is already equal to the value defined in the scale profile. Not updating the config. {1}", new object[]
				{
					webSiteConfig.NumberOfWorkers,
					TaskContext.Current.ToString()
				});
				return;
			}
			ULS.SendTraceTag(1979605U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: Deploy: SiteConfig NumberOfWorkers ='{0}', ScaleProfile RemoteWebSiteInstanceCount = '{1}'. Updating SiteConfig NumberOfWorkers to '{1}'. {2}", new object[]
			{
				webSiteConfig.NumberOfWorkers,
				this.ScaleProfile.RemoteWebHostInstanceCount,
				TaskContext.Current.ToString()
			});
			webSiteConfig.NumberOfWorkers = new int?(this.ScaleProfile.RemoteWebHostInstanceCount);
			base.PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_RemoteWebHost_Transient");
			this.client.UpdateWebSiteConfig(this.account.SubscriptionId, this.account.WebSpaceName, webSiteName, webSiteConfig);
			base.PopErrorFromContext();
		}

		// Token: 0x06012BF1 RID: 76785 RVA: 0x0072D4DC File Offset: 0x0072B6DC
		private void VerifyAutoProvisionEnabled()
		{
			base.PushContentDBErrorToContext();
			SPSite spsite = SPSite.TryGetSiteById(base.SiteId);
			base.PopErrorFromContext();
			if (spsite == null)
			{
				ULS.SendTraceTag(2429334U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: VerifyAutoProvisionEnabled: Failed to get SPSite, continuing.");
				return;
			}
			bool flag;
			using (spsite)
			{
				flag = SPAppDeploymentUtility.ArePreviewFeaturesEnabled(spsite);
			}
			if (!this.ScaleProfile.IsEnabled || !this.account.IsEnabled || !flag)
			{
				base.PushErrorToContext(SPAppInstanceErrorType.Configuration, "AppLifecycleError_RemoteWebHost_Disabled");
				ULS.SendTraceTag(2155978U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: DeployInternal: Attempted app deployment when it was disabled Tenant Enabled: {0}, Farm Enabled: {1}, Preview Features Enabled: {2} . {3}", new object[]
				{
					this.ScaleProfile.IsEnabled,
					this.account.IsEnabled,
					flag,
					TaskContext.Current.ToString()
				});
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AutoProvisioningDisabled", new object[0]));
			}
		}

		// Token: 0x06012BF2 RID: 76786 RVA: 0x0072D5E4 File Offset: 0x0072B7E4
		private static bool UpdateAppPrincipalEndpointAuthorityAndRedirectUri(string appPrincipalIdentifier, List<string> newEndpointAuthorities, List<Uri> redirectUris, bool isLastRetry)
		{
			using (new SPMonitoredScope("SPRemoteWebSiteDeploymentGroup: UpdateAppPrincipalEndpointAuthorityAndRedirectUri"))
			{
				SPAppInstanceErrorTracker.PushErrorContext(SPAppInstanceErrorType.Configuration, typeof(SPRemoteWebSiteDeploymentGroup), "AppLifecycleError_RemoteWebHost_Principal");
				SPAppPrincipalManager manager = SPAppPrincipalManager.GetManager(SPServiceContext.Current);
				SPAppPrincipal spappPrincipal = manager.LookupAppPrincipal(SPAppPrincipalIdentityProvider.External, SPAppPrincipalName.CreateFromAppPrincipalIdentifier(appPrincipalIdentifier));
				SPAppPrincipalConfiguration appPrincipalConfiguration;
				try
				{
					appPrincipalConfiguration = manager.GetAppPrincipalConfiguration(spappPrincipal);
				}
				catch (Exception ex)
				{
					if (!isLastRetry && (ex is InvalidOperationException || ex is SPPrincipalManagementException))
					{
						ULS.SendTraceTag(3486664U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPRemoteWebSiteDeploymentGroup: UpdateAppPrincipalEndpointAuthority: Exception when trying to get the app principal configuration for appPrincipal '{0}'. {1}", new object[]
						{
							appPrincipalIdentifier,
							ex.ToString()
						});
						return false;
					}
					throw;
				}
				foreach (string text in appPrincipalConfiguration.ApplicationEndpointAuthorities)
				{
					ULS.SendTraceTag(2173074U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: UpdateAppPrincipalEndpointAuthorityAndRedirectUri: removing old endpoint authority '{0}'. {1}", new object[]
					{
						text,
						TaskContext.Current.ToString()
					});
				}
				appPrincipalConfiguration.ApplicationEndpointAuthorities.Clear();
				foreach (string text2 in newEndpointAuthorities)
				{
					ULS.SendTraceTag(2173075U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: UpdateAppPrincipalEndpointAuthorityAndRedirectUri: adding endpoint authority '{0}'. {1}", new object[]
					{
						text2,
						TaskContext.Current.ToString()
					});
					appPrincipalConfiguration.ApplicationEndpointAuthorities.Add(text2);
				}
				foreach (Uri uri in appPrincipalConfiguration.RedirectAddresses)
				{
					ULS.SendTraceTag(3463074U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: UpdateAppPrincipalEndpointAuthorityAndRedirectUri: removing old redirect uri '{0}'. {1}", new object[]
					{
						uri.OriginalString,
						TaskContext.Current.ToString()
					});
				}
				appPrincipalConfiguration.RedirectAddresses.Clear();
				foreach (Uri uri2 in redirectUris)
				{
					ULS.SendTraceTag(3463075U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: UpdateAppPrincipalEndpointAuthorityAndRedirectUri: adding redirect uri '{0}'. {1}", new object[]
					{
						(uri2 == null) ? string.Empty : uri2.OriginalString,
						TaskContext.Current.ToString()
					});
					appPrincipalConfiguration.RedirectAddresses.Add(uri2);
				}
				ULS.SendTraceTag(2173076U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: UpdateAppPrincipalEndpointAuthorityAndRedirectUri: updating app principal configuration. {0}", new object[] { TaskContext.Current.ToString() });
				try
				{
					manager.SetAppPrincipalConfiguration(appPrincipalConfiguration);
				}
				catch (SPPrincipalManagementException ex2)
				{
					if (!isLastRetry)
					{
						ULS.SendTraceTag(3486665U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPRemoteWebSiteDeploymentGroup: UpdateAppPrincipalEndpointAuthority: Exception when trying to set the app principal configuration for appPrincipal '{0}'. {1}", new object[]
						{
							appPrincipalIdentifier,
							ex2.ToString()
						});
						return false;
					}
					throw;
				}
				SPAppInstanceErrorTracker.PopErrorContext();
				ULS.SendTraceTag(2173077U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: UpdateAppPrincipalEndpointAuthorityAndRedirectUri: done updating app principal configuration. {0}", new object[] { TaskContext.Current.ToString() });
			}
			return true;
		}

		// Token: 0x06012BF3 RID: 76787 RVA: 0x0072D9C0 File Offset: 0x0072BBC0
		private static void PublishToSiteInternal(Site webSite, SPRemoteWebSiteAppPart fileBackedRemoteWebSiteAppPart, AntaresDeploymentClient client, RemoteWebSiteAccount account)
		{
			ULS.SendTraceTag(1704705U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: Deploy: Calling publish on website '{0}' with webDeployFilePath '{1}'. {2}", new object[]
			{
				webSite.Name,
				fileBackedRemoteWebSiteAppPart.ExtractedWebDeployFilePath,
				TaskContext.Current.ToString()
			});
			using (new SPMonitoredScope("SPRemoteWebSiteDeploymentGroup: Deploy: Publish"))
			{
				client.Publish(account.SubscriptionId, webSite, fileBackedRemoteWebSiteAppPart.ExtractedWebDeployFilePath);
			}
			ULS.SendTraceTag(1704706U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: Deploy: Done calling publish on website '{0}' with webDeployFilePath '{1}'. {2}", new object[]
			{
				webSite.Name,
				fileBackedRemoteWebSiteAppPart.ExtractedWebDeployFilePath,
				TaskContext.Current.ToString()
			});
		}

		// Token: 0x06012BF4 RID: 76788 RVA: 0x0072DA84 File Offset: 0x0072BC84
		public override TaskSuccess Rollback()
		{
			ULS.SendTraceTag(1704707U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: Rollback: Started. {0}", new object[] { TaskContext.Current.ToString() });
			TaskSuccess taskSuccess;
			using (new SPMonitoredScope("SPRemoteWebSiteDeploymentGroup: Rollback"))
			{
				taskSuccess = this.RollbackInternal();
			}
			ULS.SendTraceTag(1704708U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: Rollback: Finished. Success: '{0}'. {1}", new object[]
			{
				taskSuccess.GetSuccess(),
				TaskContext.Current.ToString()
			});
			return taskSuccess;
		}

		// Token: 0x06012BF5 RID: 76789 RVA: 0x0072DB24 File Offset: 0x0072BD24
		private TaskSuccess RollbackInternal()
		{
			bool flag = false;
			try
			{
				this.ConfigureClientAndAccount();
				flag = true;
			}
			catch (SecureStoreTargetApplicationNotFoundException)
			{
				ULS.SendTraceTag(2173078U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackInternal: No target app exists, which means rollback will not attempt to delete anything provisioned in the remote web host. {0}", new object[] { TaskContext.Current.ToString() });
			}
			if (flag)
			{
				this.VerifyAutoProvisionEnabled();
				string appInstallationProperty = base.GetAppInstallationProperty("WebSiteName");
				if (!string.IsNullOrEmpty(appInstallationProperty))
				{
					Site site;
					if (this.client.TryGetWebSite(this.account.SubscriptionId, this.account.WebSpaceName, appInstallationProperty, out site) && site != null)
					{
						ULS.SendTraceTag(1704709U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackInternal: webSite '{0}' exists. Deleting it. {1}", new object[]
						{
							site.Name,
							TaskContext.Current.ToString()
						});
						base.PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_RemoteWebHost_Transient");
						this.client.DeleteWebSite(this.account.SubscriptionId, this.account.WebSpaceName, appInstallationProperty);
						base.PopErrorFromContext();
					}
					else
					{
						ULS.SendTraceTag(1704710U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackInternal: No webSite exists. Not calling delete. {0}", new object[] { TaskContext.Current.ToString() });
					}
				}
			}
			SPAppInstance.SetRemoteAppUrlById(TaskContext.Current.Session, null, base.SiteId, base.AppInstanceId);
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012BF6 RID: 76790 RVA: 0x0072DC88 File Offset: 0x0072BE88
		public override TaskSuccess SetReadOnly()
		{
			ULS.SendTraceTag(1704713U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: SetReadOnly: Started. {0}", new object[] { TaskContext.Current.ToString() });
			TaskSuccess taskSuccess = new BooleanTaskSuccess(true);
			ULS.SendTraceTag(1704714U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: SetReadOnly: Finished. Success '{0}'. {1}", new object[]
			{
				taskSuccess.GetSuccess(),
				TaskContext.Current.ToString()
			});
			return taskSuccess;
		}

		// Token: 0x06012BF7 RID: 76791 RVA: 0x0072DD04 File Offset: 0x0072BF04
		public override TaskSuccess UnSetReadOnly()
		{
			ULS.SendTraceTag(1704715U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: UnSetReadOnly: Started. {0}", new object[] { TaskContext.Current.ToString() });
			TaskSuccess taskSuccess = new BooleanTaskSuccess(true);
			ULS.SendTraceTag(1704716U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: UnSetReadOnly: Finished. Success '{0}'. {1}", new object[]
			{
				taskSuccess.GetSuccess(),
				TaskContext.Current.ToString()
			});
			return taskSuccess;
		}

		// Token: 0x06012BF8 RID: 76792 RVA: 0x0072DD80 File Offset: 0x0072BF80
		public override TaskSuccess CreateCopy()
		{
			ULS.SendTraceTag(1704717U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: CreateCopy: Started. {0}", new object[] { TaskContext.Current.ToString() });
			TaskSuccess taskSuccess = this.CreateCopyInternal();
			ULS.SendTraceTag(1704718U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: CreateCopy: Finished. Success '{0}'. {1}", new object[]
			{
				taskSuccess,
				TaskContext.Current.ToString()
			});
			return taskSuccess;
		}

		// Token: 0x06012BF9 RID: 76793 RVA: 0x0072DDF0 File Offset: 0x0072BFF0
		private TaskSuccess CreateCopyInternal()
		{
			this.ConfigureClientAndAccount();
			this.VerifyAutoProvisionEnabled();
			string text = this.GenerateWebSiteName();
			base.SetAppInstallationProperty("UpgradeWebSiteName", text);
			base.PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_RemoteWebHost_Transient");
			Site site;
			if (this.UsePublicAzure)
			{
				string text2 = this.GeneratePublicAzureWebSiteHostName(text);
				base.SetAppInstallationProperty("UpgradeWebSiteHostName", text2);
				site = this.client.CreatePublicAzureWebSite(this.account.SubscriptionId, this.account.WebSpaceName, this.account.WebSpaceRegion, text, new string[] { text2 });
			}
			else
			{
				string text3 = this.GenerateWebSiteHostNameForUpgrade();
				base.SetAppInstallationProperty("UpgradeWebSiteHostName", text3);
				site = this.client.CreateWebSite(this.account.SubscriptionId, this.account.WebSpaceName, text, new string[] { text3 });
			}
			base.PopErrorFromContext();
			this.SetWorkerInstanceCount(text);
			ULS.SendTraceTag(1979606U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: CreateCopyInternal: Created upgradeSite with name '{0}' hostname '{1}'. {2}", new object[]
			{
				site.Name,
				site.HostNames.First<string>(),
				TaskContext.Current.ToString()
			});
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012BFA RID: 76794 RVA: 0x0072DF24 File Offset: 0x0072C124
		public override TaskSuccess UpgradeCopy()
		{
			ULS.SendTraceTag(1704722U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: UpgradeCopy: Started. {0}", new object[] { TaskContext.Current.ToString() });
			TaskSuccess taskSuccess = this.UpgradeCopyInternal();
			ULS.SendTraceTag(1704723U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: UpgradeCopy: Finished. Success '{0}'. {1}", new object[]
			{
				taskSuccess,
				TaskContext.Current.ToString()
			});
			return taskSuccess;
		}

		// Token: 0x06012BFB RID: 76795 RVA: 0x0072DF94 File Offset: 0x0072C194
		private TaskSuccess UpgradeCopyInternal()
		{
			this.ConfigureClientAndAccount();
			string appInstallationProperty = base.GetAppInstallationProperty("WebSiteName");
			string appInstallationProperty2 = base.GetAppInstallationProperty("UpgradeWebSiteName");
			Site site = null;
			base.PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_RemoteWebHost_Transient");
			this.client.TryGetWebSite(this.account.SubscriptionId, this.account.WebSpaceName, appInstallationProperty, out site);
			Site site2 = null;
			this.client.TryGetWebSite(this.account.SubscriptionId, this.account.WebSpaceName, appInstallationProperty2, out site2);
			base.PopErrorFromContext();
			this.OpenPackageAndPublishToSite(site2);
			if (this.IsAutoDeployedPrincipal())
			{
				this.UpdateAppPrincipalSettingsInWebConfig(site, site2);
			}
			else
			{
				ULS.SendTraceTag(2159956U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: UpgradeCopyInternal: Not updating app principal info because this app's principal is internal. {0}", new object[] { TaskContext.Current.ToString() });
			}
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012BFC RID: 76796 RVA: 0x0072E06C File Offset: 0x0072C26C
		private void OpenPackageAndPublishToSite(Site webSite)
		{
			SPRemoteWebSiteDeploymentGroupTaskData spremoteWebSiteDeploymentGroupTaskData = (SPRemoteWebSiteDeploymentGroupTaskData)this.TaskState;
			KeyValuePair<Uri, string> keyValuePair = spremoteWebSiteDeploymentGroupTaskData.AppParts.First<KeyValuePair<Uri, string>>();
			using (SPAppPackage spappPackage = (SPAppPackage)SPPackageFactory.CreatePackage(base.GetAppPackageStream(), false))
			{
				SPAppPart spappPart = (SPRemoteWebSiteAppPart)spappPackage.GetPart(keyValuePair.Key);
				SPRemoteWebSiteAppPart spremoteWebSiteAppPart = spappPart as SPRemoteWebSiteAppPart;
				base.PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Common_FileSystem");
				spremoteWebSiteAppPart.Extract(spappPackage.TempDirPath);
				base.PopErrorFromContext();
				base.PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_RemoteWebHost_Publish");
				SPRemoteWebSiteDeploymentGroup.PublishToSite(webSite, spremoteWebSiteAppPart, this.client, this.account);
				base.PopErrorFromContext();
			}
		}

		// Token: 0x06012BFD RID: 76797 RVA: 0x0072E124 File Offset: 0x0072C324
		public override TaskSuccess RollbackCreateOrUpgradeCopy()
		{
			ULS.SendTraceTag(1704729U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackCreateOrUpgradeCopy: Started. {0}", new object[] { TaskContext.Current.ToString() });
			TaskSuccess taskSuccess = this.RollbackCreateOrUpgradeCopyInternal();
			ULS.SendTraceTag(1704730U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackCreateOrUpgradeCopy: Finished. Success '{0}'. {1}", new object[]
			{
				taskSuccess,
				TaskContext.Current.ToString()
			});
			return taskSuccess;
		}

		// Token: 0x06012BFE RID: 76798 RVA: 0x0072E194 File Offset: 0x0072C394
		private TaskSuccess RollbackCreateOrUpgradeCopyInternal()
		{
			this.ConfigureClientAndAccount();
			string appInstallationProperty = base.GetAppInstallationProperty("UpgradeWebSiteName");
			ULS.SendTraceTag(1704732U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackCreateOrUpgradeCopyInternal: upgradeSiteName is '{0}'. {1}", new object[]
			{
				appInstallationProperty,
				TaskContext.Current.ToString()
			});
			if (!string.IsNullOrEmpty(appInstallationProperty))
			{
				Site site = null;
				if (this.client.TryGetWebSite(this.account.SubscriptionId, this.account.WebSpaceName, appInstallationProperty, out site))
				{
					ULS.SendTraceTag(1704734U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackCreateOrUpgradeCopyInternal: Deleting site '{0}' on webspace '{1}'. {2}", new object[]
					{
						appInstallationProperty,
						this.account.WebSpaceName,
						TaskContext.Current.ToString()
					});
					base.PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_RemoteWebHost_Transient");
					this.client.DeleteWebSite(this.account.SubscriptionId, this.account.WebSpaceName, appInstallationProperty);
					base.PopErrorFromContext();
					base.SetAppInstallationProperty("UpgradeWebSiteName", null);
					base.SetAppInstallationProperty("UpgradeWebSiteHostName", null);
				}
				else
				{
					ULS.SendTraceTag(1704735U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackCreateOrUpgradeCopyInternal: upgradeSiteName was set in app installation properties but the site does not exist. Not deleting a site. {0}", new object[] { TaskContext.Current.ToString() });
				}
			}
			else
			{
				ULS.SendTraceTag(1704736U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackCreateOrUpgradeCopyInternal: upgradeSiteName was null, no work to do. {0}", new object[] { TaskContext.Current.ToString() });
			}
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012BFF RID: 76799 RVA: 0x0072E308 File Offset: 0x0072C508
		public override TaskSuccess Swap()
		{
			ULS.SendTraceTag(1704737U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: Swap: Started. {0}", new object[] { TaskContext.Current.ToString() });
			TaskSuccess taskSuccess = this.SwapInternal();
			ULS.SendTraceTag(1704738U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: Swap: Finished. Success '{0}'. {1}", new object[]
			{
				taskSuccess,
				TaskContext.Current.ToString()
			});
			return taskSuccess;
		}

		// Token: 0x06012C00 RID: 76800 RVA: 0x0072E378 File Offset: 0x0072C578
		private TaskSuccess SwapInternal()
		{
			this.ConfigureClientAndAccount();
			string appInstallationProperty = base.GetAppInstallationProperty("WebSiteName");
			string appInstallationProperty2 = base.GetAppInstallationProperty("UpgradeWebSiteName");
			Site site = null;
			Site site2 = null;
			base.PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_RemoteWebHost_Transient");
			this.client.TryGetWebSite(this.account.SubscriptionId, this.account.WebSpaceName, appInstallationProperty, out site);
			this.client.TryGetWebSite(this.account.SubscriptionId, this.account.WebSpaceName, appInstallationProperty2, out site2);
			ULS.SendTraceTag(1704772U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: SwapInternal: swapping original site '{0}' with upgrade site '{1}'. {2}", new object[]
			{
				appInstallationProperty,
				appInstallationProperty2,
				TaskContext.Current.ToString()
			});
			this.client.Swap(this.account.SubscriptionId, this.account.WebSpaceName, site, site2);
			ULS.SendTraceTag(1704773U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: SwapInternal: successfully swapped original site '{0}' with upgrade site '{1}'. {2}", new object[]
			{
				appInstallationProperty,
				appInstallationProperty2,
				TaskContext.Current.ToString()
			});
			base.PopErrorFromContext();
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012C01 RID: 76801 RVA: 0x0072E49C File Offset: 0x0072C69C
		public override TaskSuccess RollbackSwap()
		{
			ULS.SendTraceTag(1704774U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackSwap: Started. {0}", new object[] { TaskContext.Current.ToString() });
			TaskSuccess taskSuccess = this.RollbackSwapInternal();
			ULS.SendTraceTag(1704775U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackSwap: Finished. Success '{0}'.", new object[] { TaskContext.Current.ToString() });
			return taskSuccess;
		}

		// Token: 0x06012C02 RID: 76802 RVA: 0x0072E508 File Offset: 0x0072C708
		private TaskSuccess RollbackSwapInternal()
		{
			this.ConfigureClientAndAccount();
			string appInstallationProperty = base.GetAppInstallationProperty("WebSiteName");
			Site site = null;
			this.client.TryGetWebSite(this.account.SubscriptionId, this.account.WebSpaceName, appInstallationProperty, out site);
			string appInstallationProperty2 = base.GetAppInstallationProperty("UpgradeWebSiteName");
			Site site2 = null;
			this.client.TryGetWebSite(this.account.SubscriptionId, this.account.WebSpaceName, appInstallationProperty2, out site2);
			string text = site2.HostNames.FirstOrDefault<string>();
			string appInstallationProperty3 = base.GetAppInstallationProperty("UpgradeWebSiteHostName");
			if (text.Equals(appInstallationProperty3, StringComparison.Ordinal))
			{
				ULS.SendTraceTag(1704781U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackSwapInternal: upgradeWebSite '{0}' has Url '{1}', swap did not occur. {2}", new object[]
				{
					appInstallationProperty2,
					text,
					TaskContext.Current.ToString()
				});
			}
			else
			{
				ULS.SendTraceTag(1704782U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackSwapInternal: upgradeWebSite '{0}' has Url '{1}', swap did occur. Re-swapping. {2}", new object[]
				{
					appInstallationProperty2,
					text,
					TaskContext.Current.ToString()
				});
				if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.PublicAzureAutohostedApps, null) && text.StartsWith("temp-", StringComparison.OrdinalIgnoreCase))
				{
					site2.HostNames[0] = this.GeneratePublicAzureWebSiteHostName(site.Name);
					site.HostNames[0] = this.GeneratePublicAzureWebSiteHostName(site2.Name);
				}
				base.PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_RemoteWebHost_Transient");
				this.client.Swap(this.account.SubscriptionId, this.account.WebSpaceName, site, site2);
				base.PopErrorFromContext();
				ULS.SendTraceTag(1704783U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackSwapInternal: finished re-swapping upgradeSite and originalSite. {0}", new object[] { TaskContext.Current.ToString() });
			}
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012C03 RID: 76803 RVA: 0x0072E6C8 File Offset: 0x0072C8C8
		public override TaskSuccess DeprovisionOriginal()
		{
			ULS.SendTraceTag(1704784U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: DeprovisionOriginal: Started. {0}", new object[] { TaskContext.Current.ToString() });
			TaskSuccess taskSuccess = this.DeprovisionOriginalInternal();
			ULS.SendTraceTag(1704785U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: DeprovisionOriginal: Finished. Success '{0}'. {1}", new object[]
			{
				taskSuccess,
				TaskContext.Current.ToString()
			});
			return taskSuccess;
		}

		// Token: 0x06012C04 RID: 76804 RVA: 0x0072E738 File Offset: 0x0072C938
		private TaskSuccess DeprovisionOriginalInternal()
		{
			this.ConfigureClientAndAccount();
			string appInstallationProperty = base.GetAppInstallationProperty("WebSiteName");
			string appInstallationProperty2 = base.GetAppInstallationProperty("UpgradeWebSiteName");
			ULS.SendTraceTag(1704789U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: DeprovisionOriginalInternal: replacing installation property WebSiteName '{0}' with upgradeWebSiteName '{1}'. {2}", new object[]
			{
				appInstallationProperty,
				appInstallationProperty2,
				TaskContext.Current.ToString()
			});
			base.SetAppInstallationProperty("WebSiteName", appInstallationProperty2);
			ULS.SendTraceTag(1704790U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: DeprovisionOriginalInternal: deleting webSite '{0}'. {1}", new object[]
			{
				appInstallationProperty,
				TaskContext.Current.ToString()
			});
			base.PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_RemoteWebHost_Transient");
			this.client.DeleteWebSite(this.account.SubscriptionId, this.account.WebSpaceName, appInstallationProperty);
			base.PopErrorFromContext();
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012C05 RID: 76805 RVA: 0x0072E80C File Offset: 0x0072CA0C
		public override TaskSuccess Restore()
		{
			ULS.SendTraceTag(1704791U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: Restore: Started. {0}", new object[] { TaskContext.Current.ToString() });
			this.ConfigureClientAndAccount();
			string appInstallationProperty = base.GetAppInstallationProperty("WebSiteName");
			Site site;
			bool flag = this.client.TryGetWebSite(this.account.SubscriptionId, this.account.WebSpaceName, appInstallationProperty, out site);
			if (flag)
			{
				bool flag2 = this.client.SetWebSiteEnabled(this.account.SubscriptionId, this.account.WebSpaceName, appInstallationProperty, true);
				if (flag2)
				{
					ULS.SendTraceTag(2242696U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackRestore: Enabled the site. {0}", new object[] { TaskContext.Current.ToString() });
				}
				else
				{
					ULS.SendTraceTag(2242697U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackRestore: Site was already enabled. {0}", new object[] { TaskContext.Current.ToString() });
				}
			}
			else
			{
				ULS.SendTraceTag(2242698U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPRemoteWebSiteDeploymentGroup: RollbackRestore: Site doesn't exist. Not performing any operations. {0}", new object[] { TaskContext.Current.ToString() });
			}
			ULS.SendTraceTag(1704792U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: Restore: Finished. {0}", new object[] { TaskContext.Current.ToString() });
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012C06 RID: 76806 RVA: 0x0072E970 File Offset: 0x0072CB70
		public override TaskSuccess RollbackRestore()
		{
			ULS.SendTraceTag(1704793U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackRestore: Started. {0}", new object[] { TaskContext.Current.ToString() });
			this.ConfigureClientAndAccount();
			string appInstallationProperty = base.GetAppInstallationProperty("WebSiteName");
			Site site;
			bool flag = this.client.TryGetWebSite(this.account.SubscriptionId, this.account.WebSpaceName, appInstallationProperty, out site);
			if (flag)
			{
				bool flag2 = this.client.SetWebSiteEnabled(this.account.SubscriptionId, this.account.WebSpaceName, appInstallationProperty, false);
				if (flag2)
				{
					ULS.SendTraceTag(2242699U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackRestore: Disabled the site. {0}", new object[] { TaskContext.Current.ToString() });
				}
				else
				{
					ULS.SendTraceTag(2242700U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPRemoteWebSiteDeploymentGroup: RollbackRestore: Site was already disabled. {0}", new object[] { TaskContext.Current.ToString() });
				}
			}
			else
			{
				ULS.SendTraceTag(2242701U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackRestore: Site doesn't exist. Not performing any operations. {0}", new object[] { TaskContext.Current.ToString() });
			}
			ULS.SendTraceTag(1704794U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackRestore: Finished. {0}", new object[] { TaskContext.Current.ToString() });
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012C07 RID: 76807 RVA: 0x0072EAD4 File Offset: 0x0072CCD4
		public void FinalDeploy()
		{
			ULS.SendTraceTag(1704795U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: FinalDeploy: Started. {0}", new object[] { TaskContext.Current.ToString() });
			try
			{
				using (new SPMonitoredScope("SPRemoteWebSiteDeploymentGroup: FinalDeploy"))
				{
					this.FinalDeployInternal();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2115715U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPRemoteWebSiteDeploymentGroup: FinalDeploy:  Failed to complete the fixup. Exception: {0} {1}", new object[]
				{
					ex,
					TaskContext.Current.ToString()
				});
				throw;
			}
			ULS.SendTraceTag(1704796U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: FinalDeploy: Finished. {0}", new object[] { TaskContext.Current.ToString() });
		}

		// Token: 0x06012C08 RID: 76808 RVA: 0x0072EBA8 File Offset: 0x0072CDA8
		public void FinalRollback()
		{
			ULS.SendTraceTag(2466635U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: FinalDeployRollback: Nothing to do. {0}", new object[] { TaskContext.Current.ToString() });
		}

		// Token: 0x06012C09 RID: 76809 RVA: 0x0072EBE0 File Offset: 0x0072CDE0
		private void FinalDeployInternal()
		{
			this.ConfigureClientAndAccount();
			string text = base.GetAppInstallationProperty("UpgradeWebSiteName");
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(1704798U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: FinalDeployInternal: UpgradeWebSiteName was null, retrieving WebSiteName. {0}", new object[] { TaskContext.Current.ToString() });
				text = base.GetAppInstallationProperty("WebSiteName");
			}
			else
			{
				ULS.SendTraceTag(1704799U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: FinalDeployInternal: UpgradeWebSiteName was not null, using it. {0}", new object[] { TaskContext.Current.ToString() });
			}
			ULS.SendTraceTag(1704800U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: FinalDeployInternal: webSiteName is '{0}'. {1}", new object[]
			{
				text,
				TaskContext.Current.ToString()
			});
			base.PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_RemoteWebHost_Transient");
			Site site;
			this.client.TryGetWebSite(this.account.SubscriptionId, this.account.WebSpaceName, text, out site);
			base.PopErrorFromContext();
			ULS.SendTraceTag(1704803U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: FinalDeploy: Updating the web.config file. {0}", new object[] { TaskContext.Current.ToString() });
			this.UpdateConnectionStringSettingsInWebConfig(site);
			ULS.SendTraceTag(1704832U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: FinalDeploy: Done updating the web.config file. {0}", new object[] { TaskContext.Current.ToString() });
		}

		// Token: 0x06012C0A RID: 76810 RVA: 0x0072ED38 File Offset: 0x0072CF38
		private void UpdateAppPrincipalSettingsInWebConfig(Site webSite)
		{
			string text;
			string text2;
			this.GetAppPrincipalInfo(out text, out text2);
			DateTime dateTime;
			DateTime dateTime2;
			SecureString secureString = SPRemoteWebSiteDeploymentGroup.ResetAppSecret(text, out dateTime, out dateTime2);
			string text3 = SPSecureString.ToString(secureString);
			RemoteWebHostConfigurationSettings remoteWebHostConfigurationSettings = new RemoteWebHostConfigurationSettings(text, text3, null, dateTime.ToString(CultureInfo.InvariantCulture), dateTime2.ToString(CultureInfo.InvariantCulture), text2, null);
			this.UpdateWebConfigFile(webSite, remoteWebHostConfigurationSettings);
		}

		// Token: 0x06012C0B RID: 76811 RVA: 0x0072ED90 File Offset: 0x0072CF90
		private void UpdateConnectionStringSettingsInWebConfig(Site webSite)
		{
			string connectionStringForConfigFile = this.GetConnectionStringForConfigFile();
			RemoteWebHostConfigurationSettings remoteWebHostConfigurationSettings = new RemoteWebHostConfigurationSettings(null, null, null, null, null, null, connectionStringForConfigFile);
			this.UpdateWebConfigFile(webSite, remoteWebHostConfigurationSettings);
		}

		// Token: 0x06012C0C RID: 76812 RVA: 0x0072EDBC File Offset: 0x0072CFBC
		private void UpdateAppPrincipalSettingsInWebConfig(Site oldWebSite, Site newWebSite)
		{
			string text;
			string text2;
			this.GetAppPrincipalInfo(out text, out text2);
			string text3;
			string text4;
			string text5;
			string text6;
			this.GetAppSecretsFromSite(oldWebSite, out text3, out text4, out text5, out text6);
			RemoteWebHostConfigurationSettings remoteWebHostConfigurationSettings = new RemoteWebHostConfigurationSettings(text, text3, text4, text5, text6, text2, null);
			this.UpdateWebConfigFile(newWebSite, remoteWebHostConfigurationSettings);
		}

		// Token: 0x06012C0D RID: 76813 RVA: 0x0072EDFC File Offset: 0x0072CFFC
		private void GetAppSecretsFromSite(Site webSite, out string primarySecret, out string secondarySecret, out string lastClientSecretUpdate, out string clientSecretExpirationDate)
		{
			using (TemporaryDirectory temporaryDirectory = new TemporaryDirectory())
			{
				temporaryDirectory.EnsureDirectoryExists();
				string text = Path.Combine(temporaryDirectory.FullPath, "extractedWebDeployConfig.xml");
				SPRemoteWebSiteDeploymentGroup.GetWebSiteConfiguration(this.client, this.account, webSite, text);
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
					base.PushErrorToContext(SPAppInstanceErrorType.App, "AppLifecycleError_RemoteWebHost_Config");
					string text2 = webSite.HostNames.FirstOrDefault<string>();
					ULS.SendTraceTag(2159958U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "SPRemoteWebSiteDeploymentGroup: GetAppSecretFromSite: No secret found for Site Name='{0}', WebSpace='{1}', State='{2}', Url='{4}'. {5}", new object[]
					{
						webSite.Name,
						webSite.WebSpace,
						webSite.State,
						text2,
						TaskContext.Current.ToString()
					});
					throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "RemoteWebHostMissingSecret", new object[] { text2 }));
				}
				if (remoteWebSiteConfigurationFile.TryGetAppSettingsValue("SecondaryClientSecret", out secondarySecret))
				{
					ULS.SendTraceTag(3445967U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: GetAppSecretsFromSite: successfully got secondary secret. {0}", new object[] { TaskContext.Current.ToString() });
				}
				else
				{
					ULS.SendTraceTag(3445968U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: GetAppSecretsFromSite: failed to get secondary secret. {0}", new object[] { TaskContext.Current.ToString() });
				}
				if (!remoteWebSiteConfigurationFile.TryGetAppSettingsValue("LastClientSecretUpdate", out lastClientSecretUpdate))
				{
					ULS.SendTraceTag(3445969U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: GetAppSecretsFromSite: failed to get last client secret update date. {0}", new object[] { TaskContext.Current.ToString() });
				}
				if (!remoteWebSiteConfigurationFile.TryGetAppSettingsValue("ClientSecretExpirationDate", out clientSecretExpirationDate))
				{
					ULS.SendTraceTag(3445970U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: GetAppSecretsFromSite: failed to get client secret expiration date. {0}", new object[] { TaskContext.Current.ToString() });
				}
			}
		}

		// Token: 0x06012C0E RID: 76814 RVA: 0x0072F020 File Offset: 0x0072D220
		private void UpdateWebConfigFile(Site webSite, RemoteWebHostConfigurationSettings configSettings)
		{
			using (new SPMonitoredScope("SPRemoteWebSiteDeploymentGroup: UpdateWebConfigFile"))
			{
				ULS.SendTraceTag(1704835U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: UpdateWebConfigFile: Writing values to the config file. ClientId='{0}', ClientSecret='{1}', SecondaryClientSecret='{2}', Realm='{3}', SqlAzureConnectionString='{4}'. {5}", new object[]
				{
					configSettings.ClientId,
					string.IsNullOrEmpty(configSettings.ClientSecret) ? "Null" : "NotNull",
					string.IsNullOrEmpty(configSettings.SecondaryClientSecret) ? "Null" : "NotNull",
					configSettings.Realm,
					string.IsNullOrEmpty(configSettings.SqlAzureConnectionString) ? "Null" : "NotNull",
					TaskContext.Current.ToString()
				});
				using (TemporaryDirectory temporaryDirectory = new TemporaryDirectory())
				{
					temporaryDirectory.EnsureDirectoryExists();
					string text = Path.Combine(temporaryDirectory.FullPath, "extractedWebDeployConfig.xml");
					SPRemoteWebSiteDeploymentGroup.GetWebSiteConfiguration(this.client, this.account, webSite, text);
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
					SPRemoteWebSiteDeploymentGroup.SetWebSiteConfiguration(this.client, this.account, webSite, text);
				}
			}
		}

		// Token: 0x06012C0F RID: 76815 RVA: 0x0072F228 File Offset: 0x0072D428
		private string GetConnectionStringForConfigFile()
		{
			string text = null;
			if (this.TryGetDatabaseConnectionString(out text))
			{
				ULS.SendTraceTag(1704833U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: UpdateWebConfigFile: Successfully retrieved a connection string. Adding one to the config file. {0}", new object[] { TaskContext.Current.ToString() });
			}
			else
			{
				ULS.SendTraceTag(1704834U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: UpdateWebConfigFile: Failed to retrieve a connection string. Adding an empty value to the config file. {0}", new object[] { TaskContext.Current.ToString() });
				text = "";
			}
			return text;
		}

		// Token: 0x06012C10 RID: 76816 RVA: 0x0072F2A0 File Offset: 0x0072D4A0
		private void GetAppPrincipalInfo(out string appPrincipalIdentifier, out string realm)
		{
			appPrincipalIdentifier = this.GetUnEncodedOAuthAppId();
			realm = SPSecurityTokenServiceDiscoveryManager.AuthenticationRealmForContext(SPServiceContext.Current);
		}

		// Token: 0x06012C11 RID: 76817 RVA: 0x0072F2B8 File Offset: 0x0072D4B8
		private static SecureString ResetAppSecret(string appPrincipalIdentifier, out DateTime notBefore, out DateTime notAfter)
		{
			SecureString secureString2;
			using (new SPMonitoredScope("SPRemoteWebSiteDeploymentGroup: ResetAppSecret"))
			{
				SPAppInstanceErrorTracker.PushErrorContext(SPAppInstanceErrorType.Configuration, typeof(SPRemoteWebSiteDeploymentGroup), "AppLifecycleError_RemoteWebHost_Principal");
				SPAppPrincipalManager manager = SPAppPrincipalManager.GetManager(SPServiceContext.Current);
				SPAppPrincipal spappPrincipal = manager.LookupAppPrincipal(SPAppPrincipalIdentityProvider.External, SPAppPrincipalName.CreateFromAppPrincipalIdentifier(appPrincipalIdentifier));
				IEnumerable<SPAppPrincipalCredentialReference> appPrincipalCredentials = manager.GetAppPrincipalCredentials(spappPrincipal);
				SecureString secureString = SPApplicationSecretManager.GenerateSecret(32);
				SPRemoteWebSiteDeploymentGroup.RegisterAppSecret(secureString, manager, spappPrincipal, out notBefore, out notAfter);
				foreach (SPAppPrincipalCredentialReference spappPrincipalCredentialReference in appPrincipalCredentials)
				{
					ULS.SendTraceTag(2159960U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: ResetAppSecret: Deleting credential Id='{0}'. {1}", new object[]
					{
						spappPrincipalCredentialReference.ID.ToString(),
						TaskContext.Current.ToString()
					});
					manager.DeleteAppPrincipalCredential(spappPrincipalCredentialReference);
				}
				SPAppInstanceErrorTracker.PopErrorContext();
				secureString2 = secureString;
			}
			return secureString2;
		}

		// Token: 0x06012C12 RID: 76818 RVA: 0x0072F3CC File Offset: 0x0072D5CC
		private static void RegisterAppSecret(SecureString secret, SPAppPrincipalManager manager, SPAppPrincipal appPrincipal, out DateTime notBefore, out DateTime notAfter)
		{
			notBefore = DateTime.UtcNow;
			notAfter = DateTime.UtcNow.AddYears(3);
			SPAppPrincipalCredential spappPrincipalCredential = SPAppPrincipalCredential.CreateFromSymmetricKey(secret, notBefore, notAfter);
			manager.AddAppPrincipalCredential(appPrincipal, spappPrincipalCredential);
		}

		// Token: 0x06012C13 RID: 76819 RVA: 0x0072F418 File Offset: 0x0072D618
		private string GetUnEncodedOAuthAppId()
		{
			string text = base.GetAppInstallationProperty("UnencodedOAuthAppId");
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(3445971U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: GetUnEncodedOAuthAppId: no app principal id was stored in installation properties, getting it off the app instance. {0}", new object[] { TaskContext.Current.ToString() });
				SPAppInstance byId = SPAppInstance.GetById(base.SiteId, base.WebId, base.AppInstanceId);
				ULS.SendTraceTag(1712384U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: GetUnEncodedOAuthAppId: Decoding OAuthAppId '{0}'. {1}", new object[]
				{
					byId.AppPrincipalId,
					TaskContext.Current.ToString()
				});
				text = SPAppPrincipalInfo.GetClientIdFromAppPrincipalEncodedClaim(byId.AppPrincipalId);
				base.SetAppInstallationProperty("UnencodedOAuthAppId", text);
			}
			else
			{
				ULS.SendTraceTag(3445972U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: GetUnEncodedOAuthAppId: pulled '{0}' from installation properties. {1}", new object[]
				{
					text,
					TaskContext.Current.ToString()
				});
			}
			return text;
		}

		// Token: 0x06012C14 RID: 76820 RVA: 0x0072F501 File Offset: 0x0072D701
		public void SetConnectionStringParts(string sssTargetAppId, string databaseName, Guid serverReferenceId)
		{
			base.SetAppInstallationProperty("DatabaseCredentialsTargetAppId", sssTargetAppId);
			base.SetAppInstallationProperty("DatabaseName", databaseName);
			base.SetAppInstallationProperty("ServerReferenceId", serverReferenceId.ToString());
		}

		// Token: 0x06012C15 RID: 76821 RVA: 0x0072F533 File Offset: 0x0072D733
		internal static void GetWebSiteConfigurationInternal(AntaresDeploymentClient client, RemoteWebSiteAccount account, Site webSite, string configFilePath)
		{
			SPAppInstanceErrorTracker.PushErrorContext(SPAppInstanceErrorType.Transient, typeof(SPRemoteWebSiteDeploymentGroup), "AppLifecycleError_RemoteWebHost_Transient");
			client.GetSiteWebConfiguration(account.SubscriptionId, webSite, configFilePath);
			SPAppInstanceErrorTracker.PopErrorContext();
		}

		// Token: 0x06012C16 RID: 76822 RVA: 0x0072F55D File Offset: 0x0072D75D
		internal static void SetWebSiteConfigurationInternal(AntaresDeploymentClient client, RemoteWebSiteAccount account, Site webSite, string configFilePath)
		{
			SPAppInstanceErrorTracker.PushErrorContext(SPAppInstanceErrorType.Transient, typeof(SPRemoteWebSiteDeploymentGroup), "AppLifecycleError_RemoteWebHost_Transient");
			client.SetSiteWebConfiguration(account.SubscriptionId, webSite, configFilePath);
			SPAppInstanceErrorTracker.PopErrorContext();
		}

		// Token: 0x06012C17 RID: 76823 RVA: 0x0072F588 File Offset: 0x0072D788
		public Dictionary<string, ITokenValue> GetTokens()
		{
			string appInstallationProperty = base.GetAppInstallationProperty("RemoteWebUrl");
			return new Dictionary<string, ITokenValue> { 
			{
				"remoteAppUrl",
				new StringTokenValue(appInstallationProperty)
			} };
		}

		// Token: 0x06012C18 RID: 76824 RVA: 0x0072F5BC File Offset: 0x0072D7BC
		private Version GetAppPackageVersion()
		{
			return ((SPRemoteWebSiteDeploymentGroupTaskData)this.TaskState).PackageVersion;
		}

		// Token: 0x06012C19 RID: 76825 RVA: 0x0072F5DB File Offset: 0x0072D7DB
		private bool IsAutoDeployedPrincipal()
		{
			return ((SPRemoteWebSiteDeploymentGroupTaskData)this.TaskState).IsAutoDeployedPrincipal;
		}

		// Token: 0x06012C1A RID: 76826 RVA: 0x0072F5ED File Offset: 0x0072D7ED
		private string GetAppIdentifier()
		{
			return this.GetUnEncodedOAuthAppId();
		}

		// Token: 0x06012C1B RID: 76827 RVA: 0x0072F5F8 File Offset: 0x0072D7F8
		internal string GenerateWebSiteName()
		{
			if (!DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.PublicAzureAutohostedApps, null))
			{
				return SPRemoteWebSiteDeploymentGroup.EncodeName(base.SiteId, base.AppInstanceId, this.GetAppPackageVersion());
			}
			using (SPAppPackage spappPackage = (SPAppPackage)SPPackageFactory.CreatePackage(base.GetAppPackageStream(), false))
			{
				string text = SPRemoteWebSiteDeploymentGroup.ConvertAppNameToFriendlyUrl(spappPackage.AppManifest.Name);
				if (!string.IsNullOrEmpty(text))
				{
					return SPRemoteWebSiteDeploymentGroup.GeneratePublicAzureWebSiteName(text, base.AppInstanceId, this.GetAppPackageVersion());
				}
			}
			return SPRemoteWebSiteDeploymentGroup.EncodeName(base.SiteId, base.AppInstanceId, this.GetAppPackageVersion());
		}

		// Token: 0x06012C1C RID: 76828 RVA: 0x0072F69C File Offset: 0x0072D89C
		internal static string GeneratePublicAzureWebSiteName(string appName, Guid instanceId, Version version)
		{
			string text = version.ToString().Replace(".", "-");
			string text2 = instanceId.ToString("D");
			int num = 60 - text.Length - text2.Length - 2;
			if (appName.Length > num)
			{
				appName = appName.Substring(0, num);
			}
			return string.Format("{0}-{1}-{2}", appName, text2, text);
		}

		// Token: 0x06012C1D RID: 76829 RVA: 0x0072F700 File Offset: 0x0072D900
		internal static string ConvertAppNameToFriendlyUrl(string appName)
		{
			if (string.IsNullOrEmpty(appName))
			{
				return null;
			}
			appName = appName.Replace(" ", "-");
			appName = Regex.Replace(appName, "[^A-Za-z0-9-]", "");
			appName = appName.Trim(new char[] { '-' });
			return appName;
		}

		// Token: 0x06012C1E RID: 76830 RVA: 0x0072F754 File Offset: 0x0072D954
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
			ULS.SendTraceTag(1979612U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPRemoteWebSiteDeploymentGroup: EncodeName: base64 string before removing illegal characters is '{0}'. {1}", new object[]
			{
				text,
				TaskContext.Current.ToString()
			});
			string text2 = version.ToString();
			string text3 = text.Replace("/", "").Replace('+', '-').TrimEnd(new char[] { '=' });
			text2 = text2.Replace('.', '-');
			ULS.SendTraceTag(1979613U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPRemoteWebSiteDeploymentGroup: EncodeName: base64 string after removing illegal characters is '{0}'. {1}", new object[]
			{
				text3,
				TaskContext.Current.ToString()
			});
			string text4 = text3 + text2;
			ULS.SendTraceTag(1979614U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: GenerateWebSiteNameName: generated website name is '{0}'. {1}", new object[]
			{
				text4,
				TaskContext.Current.ToString()
			});
			return text4;
		}

		// Token: 0x06012C1F RID: 76831 RVA: 0x0072F8A0 File Offset: 0x0072DAA0
		private string GenerateWebSiteHostName()
		{
			string appIdentifier = this.GetAppIdentifier();
			ULS.SendTraceTag(1979619U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: GenerateWebSiteHostName: generated website hostname is '{0}'. {1}", new object[]
			{
				appIdentifier,
				TaskContext.Current.ToString()
			});
			return appIdentifier;
		}

		// Token: 0x06012C20 RID: 76832 RVA: 0x0072F8E4 File Offset: 0x0072DAE4
		private string GeneratePublicAzureWebSiteHostName(string webSiteName)
		{
			return string.Format(CultureInfo.InvariantCulture, this.account.HostNameFormat, new object[] { webSiteName });
		}

		// Token: 0x06012C21 RID: 76833 RVA: 0x0072F914 File Offset: 0x0072DB14
		private string GenerateWebSiteHostNameForUpgrade()
		{
			string appIdentifier = this.GetAppIdentifier();
			string text = this.GetAppPackageVersion().ToString().Replace(".", "-");
			string text2 = appIdentifier + "-" + text;
			ULS.SendTraceTag(1979648U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: GenerateWebSiteHostNameForUpgrade: generated website hostname for upgrade is '{0}'. {1}", new object[]
			{
				text2,
				TaskContext.Current.ToString()
			});
			return text2;
		}

		// Token: 0x06012C22 RID: 76834 RVA: 0x0072F980 File Offset: 0x0072DB80
		internal void SetTaskState(Version version, bool isAutoDeployedPrincipal)
		{
			if (version == null)
			{
				throw new ArgumentNullException("version");
			}
			((SPRemoteWebSiteDeploymentGroupTaskData)this.TaskState).PackageVersion = version;
			((SPRemoteWebSiteDeploymentGroupTaskData)this.TaskState).IsAutoDeployedPrincipal = isAutoDeployedPrincipal;
		}

		// Token: 0x06012C23 RID: 76835 RVA: 0x0072F9B8 File Offset: 0x0072DBB8
		private bool TryGetDatabaseConnectionString(out string connectionString)
		{
			string appInstallationProperty = base.GetAppInstallationProperty("DatabaseCredentialsTargetAppId");
			if (string.IsNullOrEmpty(appInstallationProperty))
			{
				connectionString = null;
				return false;
			}
			string appInstallationProperty2 = base.GetAppInstallationProperty("DatabaseName");
			Guid guid = Guid.Parse(base.GetAppInstallationProperty("ServerReferenceId"));
			connectionString = SPDatabaseDeploymentGroup.GetConnectionStringForApp(appInstallationProperty, base.SiteId, appInstallationProperty2, guid);
			return true;
		}

		// Token: 0x17005ACD RID: 23245
		// (get) Token: 0x06012C24 RID: 76836 RVA: 0x0072FA0C File Offset: 0x0072DC0C
		internal override Guid DeploymentId
		{
			get
			{
				return new Guid("{F97A8C9B-9293-41B7-AEFE-0DA381A40A8D}");
			}
		}

		// Token: 0x06012C25 RID: 76837 RVA: 0x0072FA18 File Offset: 0x0072DC18
		public TaskSuccess SecretRoll()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06012C26 RID: 76838 RVA: 0x0072FA20 File Offset: 0x0072DC20
		public TaskSuccess RollbackSecretRoll(bool overwrite)
		{
			this.ConfigureClientAndAccount();
			string appInstallationProperty = base.GetAppInstallationProperty("WebSiteName");
			Site site = null;
			if (!this.client.TryGetWebSite(this.account.SubscriptionId, this.account.WebSpaceName, appInstallationProperty, out site))
			{
				ULS.SendTraceTag(3445974U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "SPRemoteWebSiteDeploymentGroup: RollbackSecretRoll: Unable to get website '{0}' on webspace '{1}' on subscription '{2}' and endpoint '{3}'. {4}", new object[]
				{
					appInstallationProperty,
					this.account.WebSpaceName,
					this.account.SubscriptionId,
					this.account.ServiceEndpoint,
					TaskContext.Current.ToString()
				});
				return new BooleanTaskSuccess(false);
			}
			ULS.SendTraceTag(3445975U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackSecretRoll: starting secret roll for website '{0}' on webspace '{1}' on subscription '{2}' and endpoint '{3}'. {4}", new object[]
			{
				site.Name,
				this.account.WebSpaceName,
				this.account.SubscriptionId,
				this.account.ServiceEndpoint,
				TaskContext.Current.ToString()
			});
			if (!overwrite)
			{
				ULS.SendTraceTag(3962972U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackSecretRoll: Checking last secret roll time to make sure it wasn't within 24 hours.");
				DateTime lastSecretRollTime = this.GetLastSecretRollTime(site);
				ULS.SendTraceTag(3962973U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackSecretRoll: Last secret roll time: {0}", new object[] { lastSecretRollTime.ToString() });
				if (DateTime.UtcNow < lastSecretRollTime.AddHours(24.0))
				{
					ULS.SendTraceTag(3962974U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackSecretRoll: Last secret roll time was within 24 hours. Skipping secret roll.");
					return new BooleanTaskSuccess(true);
				}
			}
			return this.RollbackSecretRollInternal(site, overwrite);
		}

		// Token: 0x06012C27 RID: 76839 RVA: 0x0072FBC4 File Offset: 0x0072DDC4
		private TaskSuccess RollbackSecretRollInternal(Site webSite, bool overwrite)
		{
			int num = 0;
			int num2 = 4;
			string text = base.GetAppInstallationProperty("SecretState");
			SecureString secureString = null;
			bool flag = false;
			try
			{
				while (!flag && num < num2)
				{
					ULS.SendTraceTag(3445977U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackSecretRoll: currentIteration '{0}', maxIteration '{1}'. {2}", new object[]
					{
						num,
						num2,
						TaskContext.Current.ToString()
					});
					string text2;
					if ((text2 = text) != null && !(text2 == ""))
					{
						if (!(text2 == "CreatedSecret"))
						{
							if (!(text2 == "RegisteredSecret"))
							{
								if (text2 == "SwappedSecret")
								{
									if (overwrite)
									{
										this.RemoveOldSecretsFromBec(this.GetUnEncodedOAuthAppId());
									}
									base.SetAppInstallationProperty("SecretState", null);
									flag = true;
								}
							}
							else
							{
								this.SwapSecrets(webSite, overwrite);
							}
						}
						else
						{
							this.RegisterSecretWithBec(this.GetUnEncodedOAuthAppId(), secureString, webSite);
						}
					}
					else
					{
						this.CreateSecretAndStoreInWebConfig(webSite, out secureString);
					}
					num++;
					text = base.GetAppInstallationProperty("SecretState");
				}
			}
			finally
			{
				if (secureString != null)
				{
					secureString.Dispose();
				}
			}
			if (flag)
			{
				ULS.SendTraceTag(3445978U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackSecretRollInternal: secret roll complete. {0}", new object[] { TaskContext.Current.ToString() });
				return new BooleanTaskSuccess(true);
			}
			ULS.SendTraceTag(3445979U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RollbackSecretRollInternal: secret roll is not complete. returning false. workcomplete '{0}', currentIterations '{1}'", new object[]
			{
				flag,
				num,
				TaskContext.Current.ToString()
			});
			return new BooleanTaskSuccess(false);
		}

		// Token: 0x06012C28 RID: 76840 RVA: 0x0072FD6C File Offset: 0x0072DF6C
		internal void CreateSecretAndStoreInWebConfig(Site webSite, out SecureString secret)
		{
			SecureString secureString = SPApplicationSecretManager.GenerateSecret(32);
			using (TemporaryDirectory temporaryDirectory = new TemporaryDirectory())
			{
				temporaryDirectory.EnsureDirectoryExists();
				string text = Path.Combine(temporaryDirectory.FullPath, "extractedWebDeployConfig.xml");
				SPRemoteWebSiteDeploymentGroup.GetWebSiteConfiguration(this.client, this.account, webSite, text);
				RemoteWebSiteConfigurationFile remoteWebSiteConfigurationFile = new RemoteWebSiteConfigurationFile(text);
				remoteWebSiteConfigurationFile.AddOrUpdateAppSettingsValue("SecondaryClientSecret", SPSecureString.ToString(secureString));
				remoteWebSiteConfigurationFile.Save();
				SPRemoteWebSiteDeploymentGroup.SetWebSiteConfiguration(this.client, this.account, webSite, text);
				base.SetAppInstallationProperty("SecretState", "CreatedSecret");
				ULS.SendTraceTag(3445980U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: CreateSecret: successfully created & stored the new secret in the web.config. {0}", new object[] { TaskContext.Current.ToString() });
				secret = secureString.Copy();
			}
		}

		// Token: 0x06012C29 RID: 76841 RVA: 0x0072FE50 File Offset: 0x0072E050
		internal void SwapSecrets(Site webSite, bool overwrite)
		{
			using (TemporaryDirectory temporaryDirectory = new TemporaryDirectory())
			{
				temporaryDirectory.EnsureDirectoryExists();
				string text = Path.Combine(temporaryDirectory.FullPath, "extractedWebDeployConfig.xml");
				SPRemoteWebSiteDeploymentGroup.GetWebSiteConfiguration(this.client, this.account, webSite, text);
				RemoteWebSiteConfigurationFile remoteWebSiteConfigurationFile = new RemoteWebSiteConfigurationFile(text);
				string text2 = "";
				if (!remoteWebSiteConfigurationFile.TryGetAppSettingsValue("SecondaryClientSecret", out text2))
				{
					ULS.SendTraceTag(3445981U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: SwapSecretsIfNeeded: no secondary secret exists, nothing to swap. {0}", new object[] { TaskContext.Current.ToString() });
					base.SetAppInstallationProperty("SecretState", null);
				}
				else
				{
					string text3 = "";
					if (!remoteWebSiteConfigurationFile.TryGetAppSettingsValue("ClientSecret", out text3))
					{
						ULS.ShipAssertTag(3445982U, ULSCat.msoulscat_WSS_AppDeployment, false, "SPRemoteWebSiteDeploymentGroup: SwapSecretsIfNeeded: there was no primary secret found in the webconfig for website '{0}' on webspace '{1}' on subscription '{2}' and endpoint '{3}'", new object[]
						{
							webSite.Name,
							this.account.WebSpaceName,
							this.account.SubscriptionId,
							this.account.ServiceEndpoint
						});
						ULS.SendTraceTag(3445983U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "SPRemoteWebSiteDeploymentGroup: SwapSecretsIfNeeded: there was no primary secret found in the webconfig for website '{0}' on webspace '{1}' on subscription '{2}' and endpoint '{3}'. {4}", new object[]
						{
							webSite.Name,
							this.account.WebSpaceName,
							this.account.SubscriptionId,
							this.account.ServiceEndpoint,
							TaskContext.Current.ToString()
						});
						throw new InvalidOperationException("primary secret not found in app web.config");
					}
					remoteWebSiteConfigurationFile.AddOrUpdateAppSettingsValue("ClientSecret", text2);
					if (overwrite)
					{
						remoteWebSiteConfigurationFile.AddOrUpdateAppSettingsValue("SecondaryClientSecret", string.Empty);
					}
					else
					{
						remoteWebSiteConfigurationFile.AddOrUpdateAppSettingsValue("SecondaryClientSecret", text3);
					}
					remoteWebSiteConfigurationFile.Save();
					SPRemoteWebSiteDeploymentGroup.SetWebSiteConfiguration(this.client, this.account, webSite, text);
					base.SetAppInstallationProperty("SecretState", "SwappedSecret");
					ULS.SendTraceTag(3445984U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: SwapSecretsIfNeeded: successfully swapped secret. {0}", new object[] { TaskContext.Current.ToString() });
				}
			}
		}

		// Token: 0x06012C2A RID: 76842 RVA: 0x00730080 File Offset: 0x0072E280
		internal void RemoveOldSecretsFromBec(string appPrincipalIdentifier)
		{
			try
			{
				SPAppPrincipalManager manager = SPAppPrincipalManager.GetManager(SPServiceContext.Current);
				SPAppPrincipal spappPrincipal = manager.LookupAppPrincipal(SPAppPrincipalIdentityProvider.External, SPAppPrincipalName.CreateFromAppPrincipalIdentifier(appPrincipalIdentifier));
				IEnumerable<SPAppPrincipalCredentialReference> appPrincipalCredentials = manager.GetAppPrincipalCredentials(spappPrincipal);
				SPAppPrincipalCredentialReference spappPrincipalCredentialReference = null;
				foreach (SPAppPrincipalCredentialReference spappPrincipalCredentialReference2 in appPrincipalCredentials)
				{
					if (spappPrincipalCredentialReference == null)
					{
						spappPrincipalCredentialReference = spappPrincipalCredentialReference2;
					}
					else if (spappPrincipalCredentialReference2.NotBefore > spappPrincipalCredentialReference.NotBefore)
					{
						spappPrincipalCredentialReference = spappPrincipalCredentialReference2;
					}
				}
				if (spappPrincipalCredentialReference != null)
				{
					foreach (SPAppPrincipalCredentialReference spappPrincipalCredentialReference3 in appPrincipalCredentials)
					{
						if (spappPrincipalCredentialReference3.NotBefore < spappPrincipalCredentialReference.NotBefore)
						{
							ULS.SendTraceTag(3445986U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: ResetAppSecret: Deleting expired credential Id='{0}'. {1}", new object[]
							{
								spappPrincipalCredentialReference3.ID.ToString(),
								TaskContext.Current.ToString()
							});
							manager.DeleteAppPrincipalCredential(spappPrincipalCredentialReference3);
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(3445987U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPRemoteWebSiteDeploymentGroup: RemoveExpiredSecretsFromBec: Caught an exception while trying to remove expired secrets. This will not cause secret roll to fail. {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x06012C2B RID: 76843 RVA: 0x00730210 File Offset: 0x0072E410
		internal void RegisterSecretWithBec(string appPrincipalIdentifier, SecureString secret, Site webSite)
		{
			if (secret == null)
			{
				string text = null;
				string text2;
				string text3;
				string text4;
				this.GetAppSecretsFromSite(webSite, out text2, out text, out text3, out text4);
				if (string.IsNullOrEmpty(text))
				{
					ULS.SendTraceTag(3446017U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPRemoteWebSiteDeploymentGroup: RegisterSecretWithBec: could not get secret from web.config. going back a step. {0}", new object[] { TaskContext.Current.ToString() });
					base.SetAppInstallationProperty("SecretState", null);
					throw new InvalidOperationException("secondary secret is not in the web.config");
				}
				secret = SPSecureString.FromString(text);
				ULS.SendTraceTag(3446016U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RegisterSecretWithBec: got secret from web.config of length '{0}'. {1}", new object[]
				{
					secret.Length,
					TaskContext.Current.ToString()
				});
			}
			SPAppInstanceErrorTracker.PushErrorContext(SPAppInstanceErrorType.Configuration, typeof(SPRemoteWebSiteDeploymentGroup), "AppLifecycleError_RemoteWebHost_Principal");
			SPAppPrincipalManager manager = SPAppPrincipalManager.GetManager(SPServiceContext.Current);
			SPAppPrincipal spappPrincipal = manager.LookupAppPrincipal(SPAppPrincipalIdentityProvider.External, SPAppPrincipalName.CreateFromAppPrincipalIdentifier(appPrincipalIdentifier));
			DateTime dateTime;
			DateTime dateTime2;
			SPRemoteWebSiteDeploymentGroup.RegisterAppSecret(secret, manager, spappPrincipal, out dateTime, out dateTime2);
			SPAppInstanceErrorTracker.PopErrorContext();
			RemoteWebHostConfigurationSettings remoteWebHostConfigurationSettings = new RemoteWebHostConfigurationSettings(null, null, null, dateTime.ToString(CultureInfo.InvariantCulture), dateTime2.ToString(CultureInfo.InvariantCulture), null, null);
			this.UpdateWebConfigFile(webSite, remoteWebHostConfigurationSettings);
			base.SetAppInstallationProperty("SecretState", "RegisteredSecret");
			ULS.SendTraceTag(3446019U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RegisterSecretWithBec: successfully registered the new secret with BEC for app principal '{0}'. {1}", new object[]
			{
				appPrincipalIdentifier,
				TaskContext.Current.ToString()
			});
		}

		// Token: 0x06012C2C RID: 76844 RVA: 0x00730380 File Offset: 0x0072E580
		internal DateTime GetLastSecretRollTime(Site webSite)
		{
			DateTime dateTime;
			using (TemporaryDirectory temporaryDirectory = new TemporaryDirectory())
			{
				temporaryDirectory.EnsureDirectoryExists();
				string text = Path.Combine(temporaryDirectory.FullPath, "extractedWebDeployConfig.xml");
				SPRemoteWebSiteDeploymentGroup.GetWebSiteConfiguration(this.client, this.account, webSite, text);
				RemoteWebSiteConfigurationFile remoteWebSiteConfigurationFile = new RemoteWebSiteConfigurationFile(text);
				string text2;
				if (!remoteWebSiteConfigurationFile.TryGetAppSettingsValue("LastClientSecretUpdate", out text2))
				{
					dateTime = DateTime.MinValue;
				}
				else
				{
					dateTime = DateTime.Parse(text2, CultureInfo.InvariantCulture);
				}
			}
			return dateTime;
		}

		// Token: 0x06012C2D RID: 76845 RVA: 0x0073040C File Offset: 0x0072E60C
		public override TaskSuccess Recycle()
		{
			ULS.SendTraceTag(4216017U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: Recycle: Disabling the web site provisioned in the remote web host. {0}", new object[] { TaskContext.Current.ToString() });
			return this.ChangeWebSiteEnabledState(false);
		}

		// Token: 0x06012C2E RID: 76846 RVA: 0x0073044C File Offset: 0x0072E64C
		public override TaskSuccess RestoreFromRecycleBin()
		{
			ULS.SendTraceTag(4216018U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: RestoreFromRecycleBin: Enabling the web site provisioned in the remote web host. {0}", new object[] { TaskContext.Current.ToString() });
			return this.ChangeWebSiteEnabledState(true);
		}

		// Token: 0x06012C2F RID: 76847 RVA: 0x0073048C File Offset: 0x0072E68C
		internal TaskSuccess ChangeWebSiteEnabledState(bool enable)
		{
			bool flag = false;
			try
			{
				this.ConfigureClientAndAccount();
				flag = true;
			}
			catch (SecureStoreTargetApplicationNotFoundException)
			{
				ULS.SendTraceTag(4216019U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: Recycle/Restore: No target app exists, which means recycle/restore will not attempt to enable/disable anything provisioned in the remote web host. {0}", new object[] { TaskContext.Current.ToString() });
			}
			if (flag)
			{
				this.VerifyAutoProvisionEnabled();
				string appInstallationProperty = base.GetAppInstallationProperty("WebSiteName");
				if (!string.IsNullOrEmpty(appInstallationProperty))
				{
					Site site;
					if (this.client.TryGetWebSite(this.account.SubscriptionId, this.account.WebSpaceName, appInstallationProperty, out site) && site != null)
					{
						ULS.SendTraceTag(4216020U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: Recycle/Restore: webSite '{0}' exists. Enabling/Disabling it. {1}", new object[]
						{
							site.Name,
							TaskContext.Current.ToString()
						});
						base.PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_RemoteWebHost_Transient");
						this.client.SetWebSiteEnabled(this.account.SubscriptionId, this.account.WebSpaceName, appInstallationProperty, enable);
						base.PopErrorFromContext();
					}
					else
					{
						ULS.SendTraceTag(4216021U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPRemoteWebSiteDeploymentGroup: Recycle/Restore: No webSite exists. Not calling enable/disable. {0}", new object[] { TaskContext.Current.ToString() });
					}
				}
			}
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x0400C562 RID: 50530
		private AntaresDeploymentClient client;

		// Token: 0x0400C563 RID: 50531
		private RemoteWebSiteAccount account;

		// Token: 0x0400C564 RID: 50532
		private bool clientAndAccountConfigured;

		// Token: 0x0400C565 RID: 50533
		private bool usePublicAzure;

		// Token: 0x0400C566 RID: 50534
		private SPAppScaleProfilePersistedObject scaleProfile;

		// Token: 0x0400C567 RID: 50535
		internal static SPRemoteWebSiteDeploymentGroup.PublishToSiteDelegate PublishToSite = new SPRemoteWebSiteDeploymentGroup.PublishToSiteDelegate(SPRemoteWebSiteDeploymentGroup.PublishToSiteInternal);

		// Token: 0x0400C568 RID: 50536
		internal static SPRemoteWebSiteDeploymentGroup.GetWebSiteConfigurationDelegate GetWebSiteConfiguration = new SPRemoteWebSiteDeploymentGroup.GetWebSiteConfigurationDelegate(SPRemoteWebSiteDeploymentGroup.GetWebSiteConfigurationInternal);

		// Token: 0x0400C569 RID: 50537
		internal static SPRemoteWebSiteDeploymentGroup.SetWebSiteConfigurationDelegate SetWebSiteConfiguration = new SPRemoteWebSiteDeploymentGroup.SetWebSiteConfigurationDelegate(SPRemoteWebSiteDeploymentGroup.SetWebSiteConfigurationInternal);

		// Token: 0x02001DA5 RID: 7589
		// (Invoke) Token: 0x06012C32 RID: 76850
		internal delegate void PublishToSiteDelegate(Site webSite, SPRemoteWebSiteAppPart fileBackedRemoteWebSiteAppPart, AntaresDeploymentClient client, RemoteWebSiteAccount account);

		// Token: 0x02001DA6 RID: 7590
		// (Invoke) Token: 0x06012C36 RID: 76854
		internal delegate void GetWebSiteConfigurationDelegate(AntaresDeploymentClient client, RemoteWebSiteAccount account, Site webSite, string configFilePath);

		// Token: 0x02001DA7 RID: 7591
		// (Invoke) Token: 0x06012C3A RID: 76858
		internal delegate void SetWebSiteConfigurationDelegate(AntaresDeploymentClient client, RemoteWebSiteAccount account, Site webSite, string configFilePath);
	}
}
