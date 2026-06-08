using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Security;
using System.Security.Cryptography.X509Certificates;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.AppDeployment;

internal class RemoteWebSiteAccount
{
	private string username;

	private SecureString password;

	private Uri serviceEndpoint;

	private Uri databaseManagementEndpoint;

	private bool isEnabled;

	private Guid subscriptionId;

	private string webSpaceRegion;

	private string webSpaceName;

	private string hostNameFormat;

	private IEnumerable<IPAddressRange> databaseFirewallIpAddressRanges;

	private X509Certificate2 certificate;

	private bool isInitialzied;

	private SPServiceContext serviceContext;

	private string ccgSharedWebSpaceName = "CCGShared";

	public string UserName
	{
		get
		{
			if (!isInitialzied)
			{
				Initialize();
			}
			return username;
		}
	}

	public SecureString Password
	{
		get
		{
			if (!isInitialzied)
			{
				Initialize();
			}
			return password;
		}
	}

	public Uri ServiceEndpoint
	{
		get
		{
			if (!isInitialzied)
			{
				Initialize();
			}
			return serviceEndpoint;
		}
	}

	public Uri DatabaseManagementEndpoint
	{
		get
		{
			if (!isInitialzied)
			{
				Initialize();
			}
			return databaseManagementEndpoint;
		}
	}

	public IEnumerable<IPAddressRange> DatabaseFirewallIpAddressRanges
	{
		get
		{
			if (!isInitialzied)
			{
				Initialize();
			}
			return databaseFirewallIpAddressRanges;
		}
	}

	public string SubscriptionId
	{
		get
		{
			if (!isInitialzied)
			{
				Initialize();
			}
			if (!DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.PublicAzureAutohostedApps))
			{
				return serviceContext.SiteSubscriptionId.Id.ToString();
			}
			return subscriptionId.ToString();
		}
	}

	public bool IsEnabled
	{
		get
		{
			if (!isInitialzied)
			{
				Initialize();
			}
			return isEnabled;
		}
	}

	public string WebSpaceRegion
	{
		get
		{
			if (!isInitialzied)
			{
				Initialize();
			}
			return webSpaceRegion;
		}
	}

	public string WebSpaceName
	{
		get
		{
			if (!isInitialzied)
			{
				Initialize();
			}
			return webSpaceName;
		}
	}

	public string HostNameFormat
	{
		get
		{
			if (!isInitialzied)
			{
				Initialize();
			}
			return hostNameFormat;
		}
	}

	public X509Certificate2 Certificate
	{
		get
		{
			if (!isInitialzied)
			{
				Initialize();
			}
			return certificate;
		}
	}

	private X509Certificate2 ManagementCertificate
	{
		get
		{
			StoreLocation[] array = new StoreLocation[2]
			{
				StoreLocation.CurrentUser,
				StoreLocation.LocalMachine
			};
			StoreLocation[] array2 = array;
			foreach (StoreLocation storeLocation in array2)
			{
				X509Store x509Store = new X509Store("My", storeLocation);
				try
				{
					x509Store.Open(OpenFlags.OpenExistingOnly);
					X509Certificate2Collection certificates = x509Store.Certificates;
					X509Certificate2Enumerator enumerator = certificates.GetEnumerator();
					while (enumerator.MoveNext())
					{
						X509Certificate2 current = enumerator.Current;
						if (current.Subject == "CN=pkmacctAzureCert")
						{
							return current;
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

	public RemoteWebSiteAccount(SPServiceContext serviceContext)
	{
		if (serviceContext == null)
		{
			throw new ArgumentNullException("serviceContext");
		}
		this.serviceContext = serviceContext;
	}

	public void Initialize()
	{
		//IL_01db: Expected O, but got Unknown
		//IL_0213: Expected O, but got Unknown
		//IL_024b: Expected O, but got Unknown
		if (!DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.PublicAzureAutohostedApps))
		{
			SecureStoreHelper secureStoreHelper = new SecureStoreHelper(serviceContext);
			string text = null;
			string text2 = null;
			try
			{
				SecureStoreCredentialCollection restrictedCredentials = secureStoreHelper.GetRestrictedCredentials("__RemoteAppManagementInfo__");
				try
				{
					if (restrictedCredentials != null)
					{
						if (((ReadOnlyCollection<ISecureStoreCredential>)(object)restrictedCredentials).Count != 4)
						{
							ULS.SendTraceTag(1979555u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "RemoteWebSiteAccount: Initialize: Number of credentials in Target app is '{0}'.  Expected '{1}'.", ((ReadOnlyCollection<ISecureStoreCredential>)(object)restrictedCredentials).Count, 4);
							throw new SPException(SPResource.GetString("RemoteWebHostTargetApplicationMissingCredentials", "__RemoteAppManagementInfo__", 4, ((ReadOnlyCollection<ISecureStoreCredential>)(object)restrictedCredentials).Count));
						}
						username = CopyCredentialToString(((ReadOnlyCollection<ISecureStoreCredential>)(object)restrictedCredentials)[0], (SecureStoreCredentialType)0, 0);
						password = CopyCredentialToSecureString(((ReadOnlyCollection<ISecureStoreCredential>)(object)restrictedCredentials)[1], (SecureStoreCredentialType)1, 1);
						text = CopyCredentialToString(((ReadOnlyCollection<ISecureStoreCredential>)(object)restrictedCredentials)[2], (SecureStoreCredentialType)4, 2);
						if (!Uri.TryCreate(text, UriKind.Absolute, out serviceEndpoint))
						{
							throw new SPException(SPResource.GetString("UrlIsNotAbsolute", text));
						}
						text2 = CopyCredentialToString(((ReadOnlyCollection<ISecureStoreCredential>)(object)restrictedCredentials)[3], (SecureStoreCredentialType)4, 3);
						if (!bool.TryParse(text2, out isEnabled))
						{
							throw new SPException(SPResource.GetString("CannotParseBool", text2));
						}
						ULS.SendTraceTag(1979554u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "RemoteWebSiteAccount: Initialize: Credentials read from secure store: UserName='{0}', Password='{1}', ManagementEndPoint='{2}', IsEnabled'{3}' ", username, (password != null && password.Length > 0) ? "not null" : "null", serviceEndpoint, isEnabled);
					}
					webSpaceName = ccgSharedWebSpaceName;
				}
				finally
				{
					((IDisposable)restrictedCredentials)?.Dispose();
				}
			}
			catch (SecureStoreTargetApplicationNotFoundException ex)
			{
				SecureStoreTargetApplicationNotFoundException ex2 = ex;
				ULS.SendTraceTag(1704611u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "RemoteWebSiteAccount - Target app for the tenant was not found (target app name={0}.  Exception: {1}).", "__RemoteAppManagementInfo__", ((object)ex2).ToString());
				throw;
			}
			catch (SecureStoreCredentialsNotFoundException ex3)
			{
				SecureStoreCredentialsNotFoundException ex4 = ex3;
				ULS.SendTraceTag(1704640u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "RemoteWebSiteAccount - Target app for the tenant is not configured with the proper credentials (target app name={0}.  Exception: {1}).", "__RemoteAppManagementInfo__", ((object)ex4).ToString());
				throw;
			}
			catch (SecureStoreException ex5)
			{
				SecureStoreException ex6 = ex5;
				ULS.SendTraceTag(1704641u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "RemoteWebSiteAccount - Exception encountered while accessing target app for the tenant (target app name={0}.  Exception: {1}).", "__RemoteAppManagementInfo__", ((object)ex6).ToString());
				throw;
			}
		}
		else
		{
			WindowsAzureAppHostingEnvironment local = WindowsAzureAppHostingEnvironment.Local;
			if (local != null)
			{
				webSpaceRegion = local.WebSpaceGeoRegion;
				webSpaceName = local.WebSpaceName;
				serviceEndpoint = local.WebSiteManagementEndpointUri;
				hostNameFormat = local.WebSiteHostNameFormat;
				databaseManagementEndpoint = local.DatabaseManagementEndpointUri;
				databaseFirewallIpAddressRanges = local.DatabaseFirewallIpAddressRanges;
			}
			else
			{
				ULS.SendTraceTag(4507784u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Can't find the AzureAppDeploymentPersistedObject.");
			}
			isEnabled = true;
			certificate = ManagementCertificate;
			SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(serviceContext);
			if (settings == null)
			{
				ULS.SendTraceTag(4507785u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Can't retrieve site subscription settings for site subscription {0}.", serviceContext.SiteSubscriptionId.Id);
			}
			else if (!settings.TryGetProperty("DefaultAzureSubscriptionId", out subscriptionId))
			{
				subscriptionId = Guid.Empty;
			}
		}
		isInitialzied = true;
	}

	private static SecureString CopyCredentialToSecureString(ISecureStoreCredential credential, SecureStoreCredentialType expectedType, int position)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		ValidateCredential(credential, expectedType, position);
		return credential.Credential.Copy();
	}

	private static string CopyCredentialToString(ISecureStoreCredential credential, SecureStoreCredentialType expectedType, int position)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		ValidateCredential(credential, expectedType, position);
		return SPSecureString.ToString(credential.Credential);
	}

	private static void ValidateCredential(ISecureStoreCredential credential, SecureStoreCredentialType expectedType, int position)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		if (credential == null)
		{
			throw new SPException(SPResource.GetString("CredentialIsNull", position, "__RemoteAppManagementInfo__"));
		}
		if (credential.CredentialType != expectedType)
		{
			throw new SPException(SPResource.GetString("CredentialIsNotExpectedType", position, "__RemoteAppManagementInfo__", expectedType, credential.CredentialType));
		}
	}
}
