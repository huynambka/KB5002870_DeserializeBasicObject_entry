using System;
using System.Collections.Generic;
using System.Security;
using System.Security.Cryptography.X509Certificates;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.AppDeployment
{
	// Token: 0x02000D1A RID: 3354
	internal class RemoteWebSiteAccount
	{
		// Token: 0x06008F43 RID: 36675 RVA: 0x003E347C File Offset: 0x003E167C
		public RemoteWebSiteAccount(SPServiceContext serviceContext)
		{
			if (serviceContext == null)
			{
				throw new ArgumentNullException("serviceContext");
			}
			this.serviceContext = serviceContext;
		}

		// Token: 0x17002AE5 RID: 10981
		// (get) Token: 0x06008F44 RID: 36676 RVA: 0x003E34AA File Offset: 0x003E16AA
		public string UserName
		{
			get
			{
				if (!this.isInitialzied)
				{
					this.Initialize();
				}
				return this.username;
			}
		}

		// Token: 0x17002AE6 RID: 10982
		// (get) Token: 0x06008F45 RID: 36677 RVA: 0x003E34C0 File Offset: 0x003E16C0
		public SecureString Password
		{
			get
			{
				if (!this.isInitialzied)
				{
					this.Initialize();
				}
				return this.password;
			}
		}

		// Token: 0x17002AE7 RID: 10983
		// (get) Token: 0x06008F46 RID: 36678 RVA: 0x003E34D6 File Offset: 0x003E16D6
		public Uri ServiceEndpoint
		{
			get
			{
				if (!this.isInitialzied)
				{
					this.Initialize();
				}
				return this.serviceEndpoint;
			}
		}

		// Token: 0x17002AE8 RID: 10984
		// (get) Token: 0x06008F47 RID: 36679 RVA: 0x003E34EC File Offset: 0x003E16EC
		public Uri DatabaseManagementEndpoint
		{
			get
			{
				if (!this.isInitialzied)
				{
					this.Initialize();
				}
				return this.databaseManagementEndpoint;
			}
		}

		// Token: 0x17002AE9 RID: 10985
		// (get) Token: 0x06008F48 RID: 36680 RVA: 0x003E3502 File Offset: 0x003E1702
		public IEnumerable<IPAddressRange> DatabaseFirewallIpAddressRanges
		{
			get
			{
				if (!this.isInitialzied)
				{
					this.Initialize();
				}
				return this.databaseFirewallIpAddressRanges;
			}
		}

		// Token: 0x17002AEA RID: 10986
		// (get) Token: 0x06008F49 RID: 36681 RVA: 0x003E3518 File Offset: 0x003E1718
		public string SubscriptionId
		{
			get
			{
				if (!this.isInitialzied)
				{
					this.Initialize();
				}
				if (!DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.PublicAzureAutohostedApps, null))
				{
					return this.serviceContext.SiteSubscriptionId.Id.ToString();
				}
				return this.subscriptionId.ToString();
			}
		}

		// Token: 0x17002AEB RID: 10987
		// (get) Token: 0x06008F4A RID: 36682 RVA: 0x003E356D File Offset: 0x003E176D
		public bool IsEnabled
		{
			get
			{
				if (!this.isInitialzied)
				{
					this.Initialize();
				}
				return this.isEnabled;
			}
		}

		// Token: 0x17002AEC RID: 10988
		// (get) Token: 0x06008F4B RID: 36683 RVA: 0x003E3583 File Offset: 0x003E1783
		public string WebSpaceRegion
		{
			get
			{
				if (!this.isInitialzied)
				{
					this.Initialize();
				}
				return this.webSpaceRegion;
			}
		}

		// Token: 0x17002AED RID: 10989
		// (get) Token: 0x06008F4C RID: 36684 RVA: 0x003E3599 File Offset: 0x003E1799
		public string WebSpaceName
		{
			get
			{
				if (!this.isInitialzied)
				{
					this.Initialize();
				}
				return this.webSpaceName;
			}
		}

		// Token: 0x17002AEE RID: 10990
		// (get) Token: 0x06008F4D RID: 36685 RVA: 0x003E35AF File Offset: 0x003E17AF
		public string HostNameFormat
		{
			get
			{
				if (!this.isInitialzied)
				{
					this.Initialize();
				}
				return this.hostNameFormat;
			}
		}

		// Token: 0x17002AEF RID: 10991
		// (get) Token: 0x06008F4E RID: 36686 RVA: 0x003E35C5 File Offset: 0x003E17C5
		public X509Certificate2 Certificate
		{
			get
			{
				if (!this.isInitialzied)
				{
					this.Initialize();
				}
				return this.certificate;
			}
		}

		// Token: 0x06008F4F RID: 36687 RVA: 0x003E35DC File Offset: 0x003E17DC
		public void Initialize()
		{
			if (!DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.PublicAzureAutohostedApps, null))
			{
				SecureStoreHelper secureStoreHelper = new SecureStoreHelper(this.serviceContext);
				try
				{
					using (SecureStoreCredentialCollection restrictedCredentials = secureStoreHelper.GetRestrictedCredentials("__RemoteAppManagementInfo__"))
					{
						if (restrictedCredentials != null)
						{
							if (restrictedCredentials.Count != 4)
							{
								ULS.SendTraceTag(1979555U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "RemoteWebSiteAccount: Initialize: Number of credentials in Target app is '{0}'.  Expected '{1}'.", new object[] { restrictedCredentials.Count, 4 });
								throw new SPException(SPResource.GetString("RemoteWebHostTargetApplicationMissingCredentials", new object[] { "__RemoteAppManagementInfo__", 4, restrictedCredentials.Count }));
							}
							this.username = RemoteWebSiteAccount.CopyCredentialToString(restrictedCredentials[0], SecureStoreCredentialType.UserName, 0);
							this.password = RemoteWebSiteAccount.CopyCredentialToSecureString(restrictedCredentials[1], SecureStoreCredentialType.Password, 1);
							string text = RemoteWebSiteAccount.CopyCredentialToString(restrictedCredentials[2], SecureStoreCredentialType.Generic, 2);
							if (!Uri.TryCreate(text, UriKind.Absolute, out this.serviceEndpoint))
							{
								throw new SPException(SPResource.GetString("UrlIsNotAbsolute", new object[] { text }));
							}
							string text2 = RemoteWebSiteAccount.CopyCredentialToString(restrictedCredentials[3], SecureStoreCredentialType.Generic, 3);
							if (!bool.TryParse(text2, out this.isEnabled))
							{
								throw new SPException(SPResource.GetString("CannotParseBool", new object[] { text2 }));
							}
							ULS.SendTraceTag(1979554U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "RemoteWebSiteAccount: Initialize: Credentials read from secure store: UserName='{0}', Password='{1}', ManagementEndPoint='{2}', IsEnabled'{3}' ", new object[]
							{
								this.username,
								(this.password != null && this.password.Length > 0) ? "not null" : "null",
								this.serviceEndpoint,
								this.isEnabled
							});
						}
						this.webSpaceName = this.ccgSharedWebSpaceName;
					}
					goto IL_0376;
				}
				catch (SecureStoreTargetApplicationNotFoundException ex)
				{
					ULS.SendTraceTag(1704611U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "RemoteWebSiteAccount - Target app for the tenant was not found (target app name={0}.  Exception: {1}).", new object[]
					{
						"__RemoteAppManagementInfo__",
						ex.ToString()
					});
					throw;
				}
				catch (SecureStoreCredentialsNotFoundException ex2)
				{
					ULS.SendTraceTag(1704640U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "RemoteWebSiteAccount - Target app for the tenant is not configured with the proper credentials (target app name={0}.  Exception: {1}).", new object[]
					{
						"__RemoteAppManagementInfo__",
						ex2.ToString()
					});
					throw;
				}
				catch (SecureStoreException ex3)
				{
					ULS.SendTraceTag(1704641U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "RemoteWebSiteAccount - Exception encountered while accessing target app for the tenant (target app name={0}.  Exception: {1}).", new object[]
					{
						"__RemoteAppManagementInfo__",
						ex3.ToString()
					});
					throw;
				}
			}
			WindowsAzureAppHostingEnvironment local = WindowsAzureAppHostingEnvironment.Local;
			if (local != null)
			{
				this.webSpaceRegion = local.WebSpaceGeoRegion;
				this.webSpaceName = local.WebSpaceName;
				this.serviceEndpoint = local.WebSiteManagementEndpointUri;
				this.hostNameFormat = local.WebSiteHostNameFormat;
				this.databaseManagementEndpoint = local.DatabaseManagementEndpointUri;
				this.databaseFirewallIpAddressRanges = local.DatabaseFirewallIpAddressRanges;
			}
			else
			{
				ULS.SendTraceTag(4507784U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Can't find the AzureAppDeploymentPersistedObject.");
			}
			this.isEnabled = true;
			this.certificate = this.ManagementCertificate;
			SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(this.serviceContext);
			if (settings == null)
			{
				ULS.SendTraceTag(4507785U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Can't retrieve site subscription settings for site subscription {0}.", new object[] { this.serviceContext.SiteSubscriptionId.Id });
			}
			else if (!settings.TryGetProperty("DefaultAzureSubscriptionId", out this.subscriptionId))
			{
				this.subscriptionId = Guid.Empty;
			}
			IL_0376:
			this.isInitialzied = true;
		}

		// Token: 0x17002AF0 RID: 10992
		// (get) Token: 0x06008F50 RID: 36688 RVA: 0x003E39CC File Offset: 0x003E1BCC
		private X509Certificate2 ManagementCertificate
		{
			get
			{
				StoreLocation[] array = new StoreLocation[]
				{
					StoreLocation.CurrentUser,
					StoreLocation.LocalMachine
				};
				foreach (StoreLocation storeLocation in array)
				{
					X509Store x509Store = new X509Store("My", storeLocation);
					try
					{
						x509Store.Open(OpenFlags.OpenExistingOnly);
						X509Certificate2Collection certificates = x509Store.Certificates;
						foreach (X509Certificate2 x509Certificate in certificates)
						{
							if (x509Certificate.Subject == "CN=pkmacctAzureCert")
							{
								return x509Certificate;
							}
						}
					}
					finally
					{
						x509Store.Close();
					}
				}
				return null;
			}
		}

		// Token: 0x06008F51 RID: 36689 RVA: 0x003E3A78 File Offset: 0x003E1C78
		private static SecureString CopyCredentialToSecureString(ISecureStoreCredential credential, SecureStoreCredentialType expectedType, int position)
		{
			RemoteWebSiteAccount.ValidateCredential(credential, expectedType, position);
			return credential.Credential.Copy();
		}

		// Token: 0x06008F52 RID: 36690 RVA: 0x003E3A8D File Offset: 0x003E1C8D
		private static string CopyCredentialToString(ISecureStoreCredential credential, SecureStoreCredentialType expectedType, int position)
		{
			RemoteWebSiteAccount.ValidateCredential(credential, expectedType, position);
			return SPSecureString.ToString(credential.Credential);
		}

		// Token: 0x06008F53 RID: 36691 RVA: 0x003E3AA4 File Offset: 0x003E1CA4
		private static void ValidateCredential(ISecureStoreCredential credential, SecureStoreCredentialType expectedType, int position)
		{
			if (credential == null)
			{
				throw new SPException(SPResource.GetString("CredentialIsNull", new object[] { position, "__RemoteAppManagementInfo__" }));
			}
			if (credential.CredentialType != expectedType)
			{
				throw new SPException(SPResource.GetString("CredentialIsNotExpectedType", new object[] { position, "__RemoteAppManagementInfo__", expectedType, credential.CredentialType }));
			}
		}

		// Token: 0x04004FEE RID: 20462
		private string username;

		// Token: 0x04004FEF RID: 20463
		private SecureString password;

		// Token: 0x04004FF0 RID: 20464
		private Uri serviceEndpoint;

		// Token: 0x04004FF1 RID: 20465
		private Uri databaseManagementEndpoint;

		// Token: 0x04004FF2 RID: 20466
		private bool isEnabled;

		// Token: 0x04004FF3 RID: 20467
		private Guid subscriptionId;

		// Token: 0x04004FF4 RID: 20468
		private string webSpaceRegion;

		// Token: 0x04004FF5 RID: 20469
		private string webSpaceName;

		// Token: 0x04004FF6 RID: 20470
		private string hostNameFormat;

		// Token: 0x04004FF7 RID: 20471
		private IEnumerable<IPAddressRange> databaseFirewallIpAddressRanges;

		// Token: 0x04004FF8 RID: 20472
		private X509Certificate2 certificate;

		// Token: 0x04004FF9 RID: 20473
		private bool isInitialzied;

		// Token: 0x04004FFA RID: 20474
		private SPServiceContext serviceContext;

		// Token: 0x04004FFB RID: 20475
		private string ccgSharedWebSpaceName = "CCGShared";
	}
}
