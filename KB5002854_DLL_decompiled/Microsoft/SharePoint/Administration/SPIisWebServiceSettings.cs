using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.AccessControl;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;
using System.Security.Principal;
using System.Web.Configuration;
using Microsoft.IdentityModel.Configuration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("05D3A8B8-2DAC-4141-B51F-38809A5C9B7A")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPIisWebServiceSettings : SPPersistedObject
{
	internal const string DefaultName = "SharePoint Web Services";

	private const string RootApplicationPoolName = "SharePoint Web Services Root";

	private const string DefaultHttpBindingName = "http";

	private const string DefaultHttpsBindingName = "https";

	private const string DefaultNetTcpBindingName = "net.tcp";

	private const string DefaultNetPipeBindingName = "net.pipe";

	private const int DefaultPort = 32843;

	private const int DefaultSecurePort = 32844;

	private const int DefaultNetTcpPort = 32845;

	internal const string DefaultSslCertificateStoreName = "SharePoint";

	private const string DefaultSslCertificateSubjectName = "CN=SharePoint Services, OU=SharePoint, O=Microsoft, C=US";

	[Persisted]
	private int m_HttpPort;

	[Persisted]
	private int m_HttpsPort;

	[Persisted]
	private int m_NetTcpPort;

	[Persisted]
	private TimeSpan m_CertificateValidatorCacheEntryLifetime;

	[Persisted]
	private string m_SslCertificateStoreName;

	[Persisted]
	private X509FindType m_SslCertificateFindType;

	[Persisted]
	private string m_SslCertificateFindValue;

	[Persisted]
	private bool m_ManageSslCertificate;

	[Persisted]
	private SPEncryptedString m_ManagedSslCertificateBlob;

	private Dictionary<string, SPIisBinding> m_Bindings;

	private X509Certificate2 m_CachedSslCertificate;

	private object m_CachedSslCertificateLock = new object();

	public static SPIisWebServiceSettings Default
	{
		get
		{
			SPFarm local = SPFarm.Local;
			if (null == local)
			{
				return null;
			}
			return GetOrCreateDefault(local);
		}
	}

	internal SPIisWebServiceApplicationPoolCollection ApplicationPools => new SPIisWebServiceApplicationPoolCollection(this);

	public string IisSiteName => Name;

	internal string IisRootApplicationPoolName => "SharePoint Web Services Root";

	public int HttpPort
	{
		get
		{
			return m_HttpPort;
		}
		set
		{
			m_HttpPort = value;
		}
	}

	public int HttpsPort
	{
		get
		{
			return m_HttpsPort;
		}
		set
		{
			m_HttpsPort = value;
		}
	}

	public int NetTcpPort
	{
		get
		{
			return m_NetTcpPort;
		}
		set
		{
			m_NetTcpPort = value;
		}
	}

	public string SslCertificateStoreName => m_SslCertificateStoreName;

	public X509FindType SslCertificateFindType => m_SslCertificateFindType;

	public string SslCertificateFindValue => m_SslCertificateFindValue;

	public TimeSpan CertificateValidatorCacheEntryLifetime
	{
		get
		{
			return m_CertificateValidatorCacheEntryLifetime;
		}
		set
		{
			if (value <= TimeSpan.Zero)
			{
				throw new ArgumentException(null, "value");
			}
			m_CertificateValidatorCacheEntryLifetime = value;
		}
	}

	internal X509Certificate2 LocalSslCertificate
	{
		get
		{
			if (m_CachedSslCertificate == null)
			{
				lock (m_CachedSslCertificateLock)
				{
					if (m_CachedSslCertificate == null)
					{
						try
						{
							using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
							{
								m_CachedSslCertificate = CertificateManager.GetCertificate(SslCertificateStoreName, StoreLocation.LocalMachine, SslCertificateFindType, SslCertificateFindValue);
							}
						}
						catch
						{
							throw;
						}
					}
				}
			}
			return m_CachedSslCertificate;
		}
	}

	internal Dictionary<string, SPIisBinding> Bindings
	{
		get
		{
			if (m_Bindings == null)
			{
				m_Bindings = CreateDefaultBindings();
			}
			return m_Bindings;
		}
	}

	public SPIisWebServiceSettings()
	{
	}

	private SPIisWebServiceSettings(string name, SPFarm parent)
		: base(name, parent)
	{
		m_HttpPort = 32843;
		m_HttpsPort = 32844;
		m_NetTcpPort = 32845;
		m_ManageSslCertificate = true;
		m_SslCertificateStoreName = "SharePoint";
		m_SslCertificateFindType = X509FindType.FindBySubjectDistinguishedName;
		m_SslCertificateFindValue = "CN=SharePoint Services, OU=SharePoint, O=Microsoft, C=US";
		m_CertificateValidatorCacheEntryLifetime = TimeSpan.FromMinutes(1.0);
	}

	internal static SPIisWebServiceSettings GetDefault(SPFarm farm)
	{
		if (null == farm)
		{
			throw new ArgumentNullException("farm");
		}
		return (SPIisWebServiceSettings)farm.GetObject("SharePoint Web Services", farm.Id, typeof(SPIisWebServiceSettings));
	}

	internal static SPIisWebServiceSettings GetOrCreateDefault(SPFarm farm)
	{
		SPIisWebServiceSettings sPIisWebServiceSettings = GetDefault(farm);
		if (null == sPIisWebServiceSettings)
		{
			sPIisWebServiceSettings = new SPIisWebServiceSettings("SharePoint Web Services", farm);
		}
		if (sPIisWebServiceSettings.m_HttpPort == 0)
		{
			sPIisWebServiceSettings.m_HttpPort = 32843;
		}
		if (sPIisWebServiceSettings.m_HttpsPort == 0)
		{
			sPIisWebServiceSettings.m_HttpsPort = 32844;
		}
		if (sPIisWebServiceSettings.m_NetTcpPort == 0)
		{
			sPIisWebServiceSettings.m_NetTcpPort = 32845;
		}
		return sPIisWebServiceSettings;
	}

	internal static SPIisWebServiceSettings EnsureDefault(SPFarm farm)
	{
		SPIisWebServiceSettings orCreateDefault = GetOrCreateDefault(farm);
		if (!orCreateDefault.WasCreated)
		{
			orCreateDefault.Update(ensure: true);
		}
		return orCreateDefault;
	}

	public void SetSslCertificateReference(string storeName, string thumbprint)
	{
		if (string.IsNullOrEmpty("storeName"))
		{
			throw new ArgumentNullException("storeName");
		}
		if (string.IsNullOrEmpty("thumbprint"))
		{
			throw new ArgumentNullException("thumbprint");
		}
		string sslCertificateFindValue = HexStringConverter.FromByteArray(HexStringConverter.ToByteArray(thumbprint));
		m_ManageSslCertificate = false;
		lock (m_CachedSslCertificateLock)
		{
			m_SslCertificateStoreName = storeName;
			m_SslCertificateFindType = X509FindType.FindByThumbprint;
			m_SslCertificateFindValue = sslCertificateFindValue;
			m_CachedSslCertificate = null;
		}
	}

	public void ImportSslCertificate(X509Certificate2 certificate)
	{
		if (certificate == null)
		{
			throw new ArgumentNullException("certificate");
		}
		if (!certificate.HasPrivateKey)
		{
			throw new InvalidOperationException(SPResource.GetString("Cert_CertificatePrivateKeyRequired"));
		}
		SecureString value = SPCertificateAuthority.ExportCertificateToSecureString(certificate);
		m_ManagedSslCertificateBlob = new SPEncryptedString(null, this);
		m_ManagedSslCertificateBlob.UpdateSecureStringValue(value);
		m_ManageSslCertificate = true;
		lock (m_CachedSslCertificateLock)
		{
			m_SslCertificateStoreName = "SharePoint";
			m_SslCertificateFindType = X509FindType.FindByThumbprint;
			m_SslCertificateFindValue = certificate.Thumbprint;
			m_CachedSslCertificate = null;
		}
	}

	private Dictionary<string, SPIisBinding> CreateDefaultBindings()
	{
		Dictionary<string, SPIisBinding> dictionary = new Dictionary<string, SPIisBinding>();
		dictionary["http"] = SPIisBinding.CreateHttpBinding(HttpPort);
		dictionary["https"] = SPIisBinding.CreateHttpsBinding(HttpsPort, SslCertificateStoreName, SslCertificateFindType, SslCertificateFindValue);
		dictionary["net.tcp"] = SPIisBinding.CreateNetTcpBinding(NetTcpPort);
		dictionary["net.pipe"] = SPIisBinding.CreateNetPipeBinding();
		return dictionary;
	}

	internal static string GetBindingName(SPIisWebServiceBindingType bindingType)
	{
		return bindingType switch
		{
			SPIisWebServiceBindingType.Http => "http", 
			SPIisWebServiceBindingType.Https => "https", 
			SPIisWebServiceBindingType.NetTcp => "net.tcp", 
			SPIisWebServiceBindingType.NetPipe => "net.pipe", 
			_ => null, 
		};
	}

	protected override void OnDeserialization()
	{
		lock (m_CachedSslCertificateLock)
		{
			m_CachedSslCertificate = null;
		}
		base.OnDeserialization();
	}

	internal void BeginProvision()
	{
		SPIisWebServiceSettingsJobDefinition.ScheduleNow(this);
	}

	public override void Provision()
	{
		if (SPServerRole.SingleServerFarm == SPServer.LocalServerRole || SPServerRole.SingleServer == SPServer.LocalServerRole)
		{
			if (SPServerRole.SingleServer == SPServer.LocalServerRole)
			{
				ULS.SendTraceTag(7905499u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
			}
			SPIisWebServiceSettingsJobDefinition.ExecuteLocal(this);
		}
		else
		{
			SPIisWebServiceSettingsJobDefinition.ScheduleNowAndWait(this);
		}
		base.Provision();
	}

	internal void ProvisionLocal()
	{
		ProvisionLocal(SPIisWebServiceSettingsProvisioningOptions.None);
	}

	internal void UpdateLocal()
	{
		ProvisionLocal(SPIisWebServiceSettingsProvisioningOptions.UpdateOnly);
	}

	internal void UnprovisionLocal()
	{
		if (!SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			throw new SecurityException();
		}
		UnprovisionSslCertificates();
		UnprovisionWebSite();
	}

	internal void ProvisionLocalApplicationPools(SPIisWebServiceApplicationPoolProvisioningOptions provisioningOptions)
	{
		foreach (SPIisWebServiceApplicationPool applicationPool in ApplicationPools)
		{
			if (null != applicationPool)
			{
				applicationPool.ProvisionLocal(provisioningOptions);
			}
		}
	}

	private void ProvisionLocal(SPIisWebServiceSettingsProvisioningOptions options)
	{
		if (m_ManageSslCertificate)
		{
			ProvisionLocalSslCertificate();
		}
		ProvisionWebSite(options);
		ProvisionWebSiteSettings();
	}

	private void ProvisionWebSite(SPIisWebServiceSettingsProvisioningOptions options)
	{
		string webSiteInstallPath = GetWebSiteInstallPath();
		SPIisApplicationPoolSettings sPIisApplicationPoolSettings = new SPIisApplicationPoolSettings();
		sPIisApplicationPoolSettings.AutoStart = false;
		sPIisApplicationPoolSettings.IdleTimeout = TimeSpan.Zero;
		sPIisApplicationPoolSettings.PeriodicRestartTime = TimeSpan.Zero;
		SPIisSiteSettings sPIisSiteSettings = new SPIisSiteSettings(Bindings.Values);
		sPIisSiteSettings.Handlers.Add(new SPIisHandler("svc-Integrated", "*.svc", "*", "System.ServiceModel.Activation.ServiceHttpHandlerFactory, System.ServiceModel.Activation, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", "integratedMode"));
		sPIisSiteSettings.Modules.Add(new SPIisModule("ServiceModel", "System.ServiceModel.Activation.ServiceHttpModule, System.ServiceModel.Activation, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", "managedHandler"));
		sPIisSiteSettings.Modules.Add(new SPIisModule("AnonymousAuthenticationModule", null, null));
		if (SPIisWebServiceSettingsProvisioningOptions.UpdateOnly == options)
		{
			sPIisSiteSettings.UpdateOnly = true;
		}
		SPIisManager.ProvisionApplicationPool(IisRootApplicationPoolName, IdentityType.LocalService, sPIisApplicationPoolSettings);
		SPIisManager.ProvisionSite(IisSiteName, webSiteInstallPath, IisRootApplicationPoolName, sPIisSiteSettings);
	}

	private void UnprovisionWebSite()
	{
		SPIisManager.UnprovisionSite(IisSiteName, removeApplicationPools: true);
	}

	private static CryptoKeySecurity GetSslPrivateKeySecurity()
	{
		CryptoKeySecurity cryptoKeySecurity = new CryptoKeySecurity();
		cryptoKeySecurity.AddAccessRule(new CryptoKeyAccessRule(new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null), CryptoKeyRights.FullControl, AccessControlType.Allow));
		cryptoKeySecurity.AddAccessRule(new CryptoKeyAccessRule(new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null), CryptoKeyRights.FullControl, AccessControlType.Allow));
		cryptoKeySecurity.AddAccessRule(new CryptoKeyAccessRule(new NTAccount(SPConstants.WorkerProcessGroupName), CryptoKeyRights.GenericRead | CryptoKeyRights.ReadData, AccessControlType.Allow));
		cryptoKeySecurity.AddAccessRule(new CryptoKeyAccessRule(new SecurityIdentifier(WellKnownSidType.NetworkServiceSid, null), CryptoKeyRights.GenericRead | CryptoKeyRights.ReadData, AccessControlType.Allow));
		return cryptoKeySecurity;
	}

	private void ProvisionLocalSslCertificate()
	{
		if (null == m_ManagedSslCertificateBlob)
		{
			X509Certificate2 x509Certificate = null;
			bool flag = false;
			try
			{
				x509Certificate = CertificateManager.GetCertificate("SharePoint", StoreLocation.LocalMachine, X509FindType.FindBySubjectDistinguishedName, "CN=SharePoint Services, OU=SharePoint, O=Microsoft, C=US");
			}
			catch (ArgumentException)
			{
				flag = true;
			}
			if (x509Certificate != null)
			{
				string address = SPServer.LocalOrThrow.Address;
				bool flag2 = false;
				X509ExtensionEnumerator enumerator = x509Certificate.Extensions.GetEnumerator();
				while (enumerator.MoveNext())
				{
					X509Extension current = enumerator.Current;
					if (!(current.Oid.Value == "2.5.29.17"))
					{
						continue;
					}
					X509SubjectAlternativeNameExtension x509SubjectAlternativeNameExtension = new X509SubjectAlternativeNameExtension(current);
					foreach (string dnsName in x509SubjectAlternativeNameExtension.DnsNames)
					{
						if (string.Compare(dnsName, address, StringComparison.OrdinalIgnoreCase) == 0)
						{
							flag2 = true;
							break;
						}
					}
				}
				if (!flag2)
				{
					flag = true;
				}
			}
			if (flag)
			{
				SPCertificateAuthority.UnprovisionCertificates("SharePoint", StoreLocation.LocalMachine, X509FindType.FindBySubjectDistinguishedName, "CN=SharePoint Services, OU=SharePoint, O=Microsoft, C=US");
				x509Certificate = null;
			}
			if (x509Certificate == null)
			{
				ULS.SendTraceTag(1718039656u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Issuing a new managed ssl certificate for '{0}' '{1}' ({2})", GetType().Name, Name, base.Id);
				X509ExtensionCollection x509ExtensionCollection = new X509ExtensionCollection();
				x509ExtensionCollection.Add(new X509SubjectAlternativeNameExtension(new X509AlternativeName[2]
				{
					X509AlternativeName.CreateDnsName("localhost"),
					X509AlternativeName.CreateDnsName(SPServer.LocalOrThrow.Address.ToLowerInvariant())
				}));
				SPCertificateAuthority localOrThrow = SPCertificateAuthority.LocalOrThrow;
				X509Certificate2 certificate = localOrThrow.Issue("CN=SharePoint Services, OU=SharePoint, O=Microsoft, C=US", x509ExtensionCollection);
				try
				{
					ULS.SendTraceTag(1718039657u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Successfully issued a new managed ssl certificate for '{0}' '{1}' ({2})", GetType().Name, Name, base.Id);
					SecureString exportedCertificate = SPCertificateAuthority.ExportCertificateToSecureString(certificate);
					CryptoKeySecurity sslPrivateKeySecurity = GetSslPrivateKeySecurity();
					SPCertificateAuthority.ProvisionCertificate("SharePoint", StoreLocation.LocalMachine, exportedCertificate, sslPrivateKeySecurity);
				}
				finally
				{
					CertificateManager.ReleaseCertificate(certificate);
				}
			}
		}
		else if (!CertificateManager.CertificateExists("SharePoint", StoreLocation.LocalMachine, SslCertificateFindType, SslCertificateFindValue))
		{
			ULS.SendTraceTag(1718039658u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Adding the managed ssl certificate to the default local machine certificate store for '{0}' '{1}' ({2})", GetType().Name, Name, base.Id);
			CryptoKeySecurity sslPrivateKeySecurity2 = GetSslPrivateKeySecurity();
			SPCertificateAuthority.ProvisionCertificate("SharePoint", StoreLocation.LocalMachine, m_ManagedSslCertificateBlob.GetSecureStringValue(), sslPrivateKeySecurity2);
			ULS.SendTraceTag(1718039659u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully added the managed ssl certificate to the default local machine certificate store for '{0}' '{1}' ({2})", GetType().Name, Name, base.Id);
		}
	}

	private void UnprovisionSslCertificates()
	{
		ULS.SendTraceTag(1731343409u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Removing default ssl certificates from the default local machine certificate store for '{0}' '{1}' ({2})", GetType().Name, Name, base.Id);
		if (!string.IsNullOrEmpty(SslCertificateFindValue))
		{
			SPCertificateAuthority.UnprovisionCertificates("SharePoint", StoreLocation.LocalMachine, SslCertificateFindType, SslCertificateFindValue);
		}
		SPCertificateAuthority.UnprovisionCertificates("SharePoint", StoreLocation.LocalMachine, X509FindType.FindBySubjectDistinguishedName, "CN=SharePoint Services, OU=SharePoint, O=Microsoft, C=US");
		ULS.SendTraceTag(1731343410u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully removed default ssl certificates from the default local machine certificate store for '{0}' '{1}' ({2})", GetType().Name, Name, base.Id);
	}

	private bool ProvisionAuthenticationProviders(Configuration webConfig)
	{
		ULS.SendTraceTag(1718039660u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Provisioning authentication providers for '{0}' '{1}' ({2})", GetType().Name, Name, base.Id);
		bool result = false;
		SystemWebSectionGroup systemWebSectionGroup = webConfig.SectionGroups["system.web"] as SystemWebSectionGroup;
		if (systemWebSectionGroup == null)
		{
			ULS.SendTraceTag(1718039661u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Adding system.web configuration section.");
			systemWebSectionGroup = new SystemWebSectionGroup();
			webConfig.SectionGroups.Add("system.web", systemWebSectionGroup);
			systemWebSectionGroup.ForceDeclaration(force: true);
			result = true;
		}
		if (!systemWebSectionGroup.IsDeclared)
		{
			ULS.SendTraceTag(1718039662u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Ensuring that the system.web configuration section is declared.");
			systemWebSectionGroup.ForceDeclaration(force: true);
			result = true;
		}
		ConfigurationSectionGroup configurationSectionGroup = systemWebSectionGroup;
		RoleManagerSection roleManagerSection = systemWebSectionGroup.RoleManager;
		if (roleManagerSection == null)
		{
			ULS.SendTraceTag(1718039663u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Adding roleManager configuration section.");
			roleManagerSection = new RoleManagerSection();
			configurationSectionGroup.Sections.Add("roleManager", roleManagerSection);
			result = true;
		}
		if (roleManagerSection.Providers != null)
		{
			ULS.SendTraceTag(1718039664u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Adding claims authentication role provider.");
			roleManagerSection.Providers.Clear();
			ProviderSettings provider = new ProviderSettings("c", typeof(SPClaimsAuthRoleProvider).AssemblyQualifiedName);
			roleManagerSection.Providers.Add(provider);
			roleManagerSection.DefaultProvider = "c";
			roleManagerSection.Enabled = true;
			result = true;
		}
		MembershipSection membershipSection = systemWebSectionGroup.Membership;
		if (membershipSection == null)
		{
			ULS.SendTraceTag(1718039665u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Adding membership configuration section.");
			membershipSection = new MembershipSection();
			configurationSectionGroup.Sections.Add("membership", membershipSection);
			result = true;
		}
		if (membershipSection.Providers != null)
		{
			ULS.SendTraceTag(1718039666u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Adding claims authentication membership provider.");
			membershipSection.Providers.Clear();
			ProviderSettings provider2 = new ProviderSettings("i", typeof(SPClaimsAuthMembershipProvider).AssemblyQualifiedName);
			membershipSection.Providers.Add(provider2);
			membershipSection.DefaultProvider = "i";
			result = true;
		}
		ULS.SendTraceTag(1681078073u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Provisioned authentication providers for '{0}' '{1}' ({2})", GetType().Name, Name, base.Id);
		return result;
	}

	private void ProvisionWebSiteSettings()
	{
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Expected O, but got Unknown
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Expected O, but got Unknown
		ULS.SendTraceTag(1681078067u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Provisioning web site settings for '{0}' '{1}' ({2})", GetType().Name, Name, base.Id);
		Configuration configuration = OpenConfiguration(null);
		if (configuration == null)
		{
			throw new InvalidOperationException("SPResource.GetString(Strings.WebServiceConfigurationNotFound)");
		}
		ULS.SendTraceTag(1681078069u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Opened web.config at '{0}'.", configuration.FilePath);
		bool flag = false;
		if (configuration.AppSettings.Settings["aspnet:UseTaskFriendlySynchronizationContext"] == null)
		{
			ULS.SendTraceTag(35991956u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Adding UseTaskFriendlySynchronizationContext configuration setting.");
			configuration.AppSettings.Settings.Add("aspnet:UseTaskFriendlySynchronizationContext", "true");
			flag = true;
		}
		SPServiceApplicationConfigurationSectionGroup sPServiceApplicationConfigurationSectionGroup = (SPServiceApplicationConfigurationSectionGroup)configuration.SectionGroups["microsoft.sharepoint"];
		if (sPServiceApplicationConfigurationSectionGroup == null)
		{
			ULS.SendTraceTag(1681078070u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Adding SharePoint web services configuration section.");
			sPServiceApplicationConfigurationSectionGroup = new SPServiceApplicationConfigurationSectionGroup();
			configuration.SectionGroups.Add("microsoft.sharepoint", sPServiceApplicationConfigurationSectionGroup);
			flag = true;
		}
		SPServiceApplicationConfigurationSection sPServiceApplicationConfigurationSection = (SPServiceApplicationConfigurationSection)sPServiceApplicationConfigurationSectionGroup.Sections["serviceApplications"];
		if (sPServiceApplicationConfigurationSection == null)
		{
			ULS.SendTraceTag(1681078071u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Adding SharePoint web services configuration section.");
			sPServiceApplicationConfigurationSection = new SPServiceApplicationConfigurationSection();
			sPServiceApplicationConfigurationSectionGroup.Sections.Add("serviceApplications", sPServiceApplicationConfigurationSection);
			flag = true;
		}
		MicrosoftIdentityModelSection val = (MicrosoftIdentityModelSection)configuration.Sections["microsoft.identityModel"];
		if (val != null)
		{
			ServiceElement element = val.ServiceElements.GetElement(string.Empty);
			if (element != null)
			{
				CustomTypeElement val2 = new CustomTypeElement();
				string assemblyString = Assembly.GetExecutingAssembly().FullName.Replace("Microsoft.SharePoint", "Microsoft.SharePoint.IdentityModel");
				Assembly assembly = Assembly.Load(assemblyString);
				val2.TypeName = assembly.GetType("Microsoft.SharePoint.IdentityModel.SPClaimsAuthenticationManager");
				element.ClaimsAuthenticationManager = val2;
				element.FederatedAuthentication = null;
				element.MaximumClockSkew = null;
				flag = true;
			}
		}
		if (ProvisionAuthenticationProviders(configuration))
		{
			ULS.SendTraceTag(1681078072u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Updating SharePoint web services configuration at '{0}'.", configuration.FilePath);
			configuration.Save();
		}
		ULS.SendTraceTag(1718039667u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Provisioned web site settings for '{0}' '{1}' ({2})", GetType().Name, Name, base.Id);
	}

	internal Configuration OpenConfiguration(string locationSubPath)
	{
		string webSiteInstallPath = GetWebSiteInstallPath();
		FileInfo fileInfo = new FileInfo(Path.Combine(webSiteInstallPath, "web.config"));
		if (FileAttributes.ReparsePoint == (fileInfo.Attributes & FileAttributes.ReparsePoint))
		{
			string symLinkTarget = SPUtility.GetSymLinkTarget(fileInfo.FullName);
			ULS.SendTraceTag(3508432u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Convert symbolic link {0} to its target {1} ", fileInfo.FullName, symLinkTarget);
			if (!string.IsNullOrEmpty(symLinkTarget))
			{
				symLinkTarget = symLinkTarget.Replace("\\\\?\\", string.Empty);
				fileInfo = new FileInfo(symLinkTarget);
			}
		}
		if (fileInfo.IsReadOnly)
		{
			ULS.SendTraceTag(3508433u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Ensure the {0} can be modified ", fileInfo.FullName);
			fileInfo.IsReadOnly = false;
		}
		WebConfigurationFileMap webConfigurationFileMap = new WebConfigurationFileMap();
		webConfigurationFileMap.VirtualDirectories.Add("/", new VirtualDirectoryMapping(webSiteInstallPath, isAppRoot: true));
		return WebConfigurationManager.OpenMappedWebConfiguration(webConfigurationFileMap, "/", IisSiteName, locationSubPath);
	}

	private static string GetWebSiteInstallPath()
	{
		string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath("WebServices\\Root");
		if (string.IsNullOrEmpty(currentGenericSetupPath))
		{
			throw new InvalidOperationException("SPResource.GetString(Strings.WebServicesInstallPathNotFoundErrorText)");
		}
		return currentGenericSetupPath;
	}
}
