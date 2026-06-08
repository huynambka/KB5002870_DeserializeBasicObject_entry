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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B4A RID: 2890
	[Guid("05D3A8B8-2DAC-4141-B51F-38809A5C9B7A")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class SPIisWebServiceSettings : SPPersistedObject
	{
		// Token: 0x06007B87 RID: 31623 RVA: 0x0038C358 File Offset: 0x0038A558
		public SPIisWebServiceSettings()
		{
		}

		// Token: 0x06007B88 RID: 31624 RVA: 0x0038C36C File Offset: 0x0038A56C
		private SPIisWebServiceSettings(string name, SPFarm parent)
			: base(name, parent)
		{
			this.m_HttpPort = 32843;
			this.m_HttpsPort = 32844;
			this.m_NetTcpPort = 32845;
			this.m_ManageSslCertificate = true;
			this.m_SslCertificateStoreName = "SharePoint";
			this.m_SslCertificateFindType = X509FindType.FindBySubjectDistinguishedName;
			this.m_SslCertificateFindValue = "CN=SharePoint Services, OU=SharePoint, O=Microsoft, C=US";
			this.m_CertificateValidatorCacheEntryLifetime = TimeSpan.FromMinutes(1.0);
		}

		// Token: 0x170023EE RID: 9198
		// (get) Token: 0x06007B89 RID: 31625 RVA: 0x0038C3E8 File Offset: 0x0038A5E8
		public static SPIisWebServiceSettings Default
		{
			get
			{
				SPFarm local = SPFarm.Local;
				if (null == local)
				{
					return null;
				}
				return SPIisWebServiceSettings.GetOrCreateDefault(local);
			}
		}

		// Token: 0x06007B8A RID: 31626 RVA: 0x0038C40C File Offset: 0x0038A60C
		internal static SPIisWebServiceSettings GetDefault(SPFarm farm)
		{
			if (null == farm)
			{
				throw new ArgumentNullException("farm");
			}
			return (SPIisWebServiceSettings)farm.GetObject("SharePoint Web Services", farm.Id, typeof(SPIisWebServiceSettings));
		}

		// Token: 0x06007B8B RID: 31627 RVA: 0x0038C444 File Offset: 0x0038A644
		internal static SPIisWebServiceSettings GetOrCreateDefault(SPFarm farm)
		{
			SPIisWebServiceSettings spiisWebServiceSettings = SPIisWebServiceSettings.GetDefault(farm);
			if (null == spiisWebServiceSettings)
			{
				spiisWebServiceSettings = new SPIisWebServiceSettings("SharePoint Web Services", farm);
			}
			if (spiisWebServiceSettings.m_HttpPort == 0)
			{
				spiisWebServiceSettings.m_HttpPort = 32843;
			}
			if (spiisWebServiceSettings.m_HttpsPort == 0)
			{
				spiisWebServiceSettings.m_HttpsPort = 32844;
			}
			if (spiisWebServiceSettings.m_NetTcpPort == 0)
			{
				spiisWebServiceSettings.m_NetTcpPort = 32845;
			}
			return spiisWebServiceSettings;
		}

		// Token: 0x06007B8C RID: 31628 RVA: 0x0038C4A8 File Offset: 0x0038A6A8
		internal static SPIisWebServiceSettings EnsureDefault(SPFarm farm)
		{
			SPIisWebServiceSettings orCreateDefault = SPIisWebServiceSettings.GetOrCreateDefault(farm);
			if (!orCreateDefault.WasCreated)
			{
				orCreateDefault.Update(true);
			}
			return orCreateDefault;
		}

		// Token: 0x170023EF RID: 9199
		// (get) Token: 0x06007B8D RID: 31629 RVA: 0x0038C4CC File Offset: 0x0038A6CC
		internal SPIisWebServiceApplicationPoolCollection ApplicationPools
		{
			get
			{
				return new SPIisWebServiceApplicationPoolCollection(this);
			}
		}

		// Token: 0x170023F0 RID: 9200
		// (get) Token: 0x06007B8E RID: 31630 RVA: 0x0038C4D4 File Offset: 0x0038A6D4
		public string IisSiteName
		{
			get
			{
				return this.Name;
			}
		}

		// Token: 0x170023F1 RID: 9201
		// (get) Token: 0x06007B8F RID: 31631 RVA: 0x0038C4DC File Offset: 0x0038A6DC
		internal string IisRootApplicationPoolName
		{
			get
			{
				return "SharePoint Web Services Root";
			}
		}

		// Token: 0x170023F2 RID: 9202
		// (get) Token: 0x06007B90 RID: 31632 RVA: 0x0038C4E3 File Offset: 0x0038A6E3
		// (set) Token: 0x06007B91 RID: 31633 RVA: 0x0038C4EB File Offset: 0x0038A6EB
		public int HttpPort
		{
			get
			{
				return this.m_HttpPort;
			}
			set
			{
				this.m_HttpPort = value;
			}
		}

		// Token: 0x170023F3 RID: 9203
		// (get) Token: 0x06007B92 RID: 31634 RVA: 0x0038C4F4 File Offset: 0x0038A6F4
		// (set) Token: 0x06007B93 RID: 31635 RVA: 0x0038C4FC File Offset: 0x0038A6FC
		public int HttpsPort
		{
			get
			{
				return this.m_HttpsPort;
			}
			set
			{
				this.m_HttpsPort = value;
			}
		}

		// Token: 0x170023F4 RID: 9204
		// (get) Token: 0x06007B94 RID: 31636 RVA: 0x0038C505 File Offset: 0x0038A705
		// (set) Token: 0x06007B95 RID: 31637 RVA: 0x0038C50D File Offset: 0x0038A70D
		public int NetTcpPort
		{
			get
			{
				return this.m_NetTcpPort;
			}
			set
			{
				this.m_NetTcpPort = value;
			}
		}

		// Token: 0x170023F5 RID: 9205
		// (get) Token: 0x06007B96 RID: 31638 RVA: 0x0038C516 File Offset: 0x0038A716
		public string SslCertificateStoreName
		{
			get
			{
				return this.m_SslCertificateStoreName;
			}
		}

		// Token: 0x170023F6 RID: 9206
		// (get) Token: 0x06007B97 RID: 31639 RVA: 0x0038C51E File Offset: 0x0038A71E
		public X509FindType SslCertificateFindType
		{
			get
			{
				return this.m_SslCertificateFindType;
			}
		}

		// Token: 0x170023F7 RID: 9207
		// (get) Token: 0x06007B98 RID: 31640 RVA: 0x0038C526 File Offset: 0x0038A726
		public string SslCertificateFindValue
		{
			get
			{
				return this.m_SslCertificateFindValue;
			}
		}

		// Token: 0x170023F8 RID: 9208
		// (get) Token: 0x06007B99 RID: 31641 RVA: 0x0038C52E File Offset: 0x0038A72E
		// (set) Token: 0x06007B9A RID: 31642 RVA: 0x0038C536 File Offset: 0x0038A736
		public TimeSpan CertificateValidatorCacheEntryLifetime
		{
			get
			{
				return this.m_CertificateValidatorCacheEntryLifetime;
			}
			set
			{
				if (value <= TimeSpan.Zero)
				{
					throw new ArgumentException(null, "value");
				}
				this.m_CertificateValidatorCacheEntryLifetime = value;
			}
		}

		// Token: 0x170023F9 RID: 9209
		// (get) Token: 0x06007B9B RID: 31643 RVA: 0x0038C558 File Offset: 0x0038A758
		internal X509Certificate2 LocalSslCertificate
		{
			get
			{
				if (this.m_CachedSslCertificate == null)
				{
					lock (this.m_CachedSslCertificateLock)
					{
						if (this.m_CachedSslCertificate == null)
						{
							try
							{
								using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
								{
									this.m_CachedSslCertificate = CertificateManager.GetCertificate(this.SslCertificateStoreName, StoreLocation.LocalMachine, this.SslCertificateFindType, this.SslCertificateFindValue);
								}
							}
							catch
							{
								throw;
							}
						}
					}
				}
				return this.m_CachedSslCertificate;
			}
		}

		// Token: 0x06007B9C RID: 31644 RVA: 0x0038C5F8 File Offset: 0x0038A7F8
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
			string text = HexStringConverter.FromByteArray(HexStringConverter.ToByteArray(thumbprint));
			this.m_ManageSslCertificate = false;
			lock (this.m_CachedSslCertificateLock)
			{
				this.m_SslCertificateStoreName = storeName;
				this.m_SslCertificateFindType = X509FindType.FindByThumbprint;
				this.m_SslCertificateFindValue = text;
				this.m_CachedSslCertificate = null;
			}
		}

		// Token: 0x06007B9D RID: 31645 RVA: 0x0038C690 File Offset: 0x0038A890
		public void ImportSslCertificate(X509Certificate2 certificate)
		{
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			if (!certificate.HasPrivateKey)
			{
				throw new InvalidOperationException(SPResource.GetString("Cert_CertificatePrivateKeyRequired", new object[0]));
			}
			SecureString secureString = SPCertificateAuthority.ExportCertificateToSecureString(certificate);
			this.m_ManagedSslCertificateBlob = new SPEncryptedString(null, this);
			this.m_ManagedSslCertificateBlob.UpdateSecureStringValue(secureString);
			this.m_ManageSslCertificate = true;
			lock (this.m_CachedSslCertificateLock)
			{
				this.m_SslCertificateStoreName = "SharePoint";
				this.m_SslCertificateFindType = X509FindType.FindByThumbprint;
				this.m_SslCertificateFindValue = certificate.Thumbprint;
				this.m_CachedSslCertificate = null;
			}
		}

		// Token: 0x170023FA RID: 9210
		// (get) Token: 0x06007B9E RID: 31646 RVA: 0x0038C744 File Offset: 0x0038A944
		internal Dictionary<string, SPIisBinding> Bindings
		{
			get
			{
				if (this.m_Bindings == null)
				{
					this.m_Bindings = this.CreateDefaultBindings();
				}
				return this.m_Bindings;
			}
		}

		// Token: 0x06007B9F RID: 31647 RVA: 0x0038C760 File Offset: 0x0038A960
		private Dictionary<string, SPIisBinding> CreateDefaultBindings()
		{
			Dictionary<string, SPIisBinding> dictionary = new Dictionary<string, SPIisBinding>();
			dictionary["http"] = SPIisBinding.CreateHttpBinding(this.HttpPort);
			dictionary["https"] = SPIisBinding.CreateHttpsBinding(this.HttpsPort, this.SslCertificateStoreName, this.SslCertificateFindType, this.SslCertificateFindValue);
			dictionary["net.tcp"] = SPIisBinding.CreateNetTcpBinding(this.NetTcpPort);
			dictionary["net.pipe"] = SPIisBinding.CreateNetPipeBinding();
			return dictionary;
		}

		// Token: 0x06007BA0 RID: 31648 RVA: 0x0038C7D8 File Offset: 0x0038A9D8
		internal static string GetBindingName(SPIisWebServiceBindingType bindingType)
		{
			string text;
			switch (bindingType)
			{
			case SPIisWebServiceBindingType.Http:
				text = "http";
				break;
			case SPIisWebServiceBindingType.Https:
				text = "https";
				break;
			case SPIisWebServiceBindingType.NetTcp:
				text = "net.tcp";
				break;
			case SPIisWebServiceBindingType.NetPipe:
				text = "net.pipe";
				break;
			default:
				text = null;
				break;
			}
			return text;
		}

		// Token: 0x06007BA1 RID: 31649 RVA: 0x0038C824 File Offset: 0x0038AA24
		protected override void OnDeserialization()
		{
			lock (this.m_CachedSslCertificateLock)
			{
				this.m_CachedSslCertificate = null;
			}
			base.OnDeserialization();
		}

		// Token: 0x06007BA2 RID: 31650 RVA: 0x0038C86C File Offset: 0x0038AA6C
		internal void BeginProvision()
		{
			SPIisWebServiceSettingsJobDefinition.ScheduleNow(this);
		}

		// Token: 0x06007BA3 RID: 31651 RVA: 0x0038C878 File Offset: 0x0038AA78
		public override void Provision()
		{
			if (SPServerRole.SingleServerFarm == SPServer.LocalServerRole || SPServerRole.SingleServer == SPServer.LocalServerRole)
			{
				if (SPServerRole.SingleServer == SPServer.LocalServerRole)
				{
					ULS.SendTraceTag(7905499U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
				}
				SPIisWebServiceSettingsJobDefinition.ExecuteLocal(this);
			}
			else
			{
				SPIisWebServiceSettingsJobDefinition.ScheduleNowAndWait(this);
			}
			base.Provision();
		}

		// Token: 0x06007BA4 RID: 31652 RVA: 0x0038C8C7 File Offset: 0x0038AAC7
		internal void ProvisionLocal()
		{
			this.ProvisionLocal(SPIisWebServiceSettingsProvisioningOptions.None);
		}

		// Token: 0x06007BA5 RID: 31653 RVA: 0x0038C8D0 File Offset: 0x0038AAD0
		internal void UpdateLocal()
		{
			this.ProvisionLocal(SPIisWebServiceSettingsProvisioningOptions.UpdateOnly);
		}

		// Token: 0x06007BA6 RID: 31654 RVA: 0x0038C8D9 File Offset: 0x0038AAD9
		internal void UnprovisionLocal()
		{
			if (!SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				throw new SecurityException();
			}
			this.UnprovisionSslCertificates();
			this.UnprovisionWebSite();
		}

		// Token: 0x06007BA7 RID: 31655 RVA: 0x0038C8F4 File Offset: 0x0038AAF4
		internal void ProvisionLocalApplicationPools(SPIisWebServiceApplicationPoolProvisioningOptions provisioningOptions)
		{
			foreach (SPIisWebServiceApplicationPool spiisWebServiceApplicationPool in this.ApplicationPools)
			{
				if (null != spiisWebServiceApplicationPool)
				{
					spiisWebServiceApplicationPool.ProvisionLocal(provisioningOptions);
				}
			}
		}

		// Token: 0x06007BA8 RID: 31656 RVA: 0x0038C94C File Offset: 0x0038AB4C
		private void ProvisionLocal(SPIisWebServiceSettingsProvisioningOptions options)
		{
			if (this.m_ManageSslCertificate)
			{
				this.ProvisionLocalSslCertificate();
			}
			this.ProvisionWebSite(options);
			this.ProvisionWebSiteSettings();
		}

		// Token: 0x06007BA9 RID: 31657 RVA: 0x0038C96C File Offset: 0x0038AB6C
		private void ProvisionWebSite(SPIisWebServiceSettingsProvisioningOptions options)
		{
			string webSiteInstallPath = SPIisWebServiceSettings.GetWebSiteInstallPath();
			SPIisApplicationPoolSettings spiisApplicationPoolSettings = new SPIisApplicationPoolSettings();
			spiisApplicationPoolSettings.AutoStart = false;
			spiisApplicationPoolSettings.IdleTimeout = TimeSpan.Zero;
			spiisApplicationPoolSettings.PeriodicRestartTime = TimeSpan.Zero;
			SPIisSiteSettings spiisSiteSettings = new SPIisSiteSettings(this.Bindings.Values);
			spiisSiteSettings.Handlers.Add(new SPIisHandler("svc-Integrated", "*.svc", "*", "System.ServiceModel.Activation.ServiceHttpHandlerFactory, System.ServiceModel.Activation, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", "integratedMode"));
			spiisSiteSettings.Modules.Add(new SPIisModule("ServiceModel", "System.ServiceModel.Activation.ServiceHttpModule, System.ServiceModel.Activation, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", "managedHandler"));
			spiisSiteSettings.Modules.Add(new SPIisModule("AnonymousAuthenticationModule", null, null));
			if (SPIisWebServiceSettingsProvisioningOptions.UpdateOnly == options)
			{
				spiisSiteSettings.UpdateOnly = true;
			}
			SPIisManager.ProvisionApplicationPool(this.IisRootApplicationPoolName, IdentityType.LocalService, spiisApplicationPoolSettings);
			SPIisManager.ProvisionSite(this.IisSiteName, webSiteInstallPath, this.IisRootApplicationPoolName, spiisSiteSettings);
		}

		// Token: 0x06007BAA RID: 31658 RVA: 0x0038CA3D File Offset: 0x0038AC3D
		private void UnprovisionWebSite()
		{
			SPIisManager.UnprovisionSite(this.IisSiteName, true);
		}

		// Token: 0x06007BAB RID: 31659 RVA: 0x0038CA4C File Offset: 0x0038AC4C
		private static CryptoKeySecurity GetSslPrivateKeySecurity()
		{
			CryptoKeySecurity cryptoKeySecurity = new CryptoKeySecurity();
			cryptoKeySecurity.AddAccessRule(new CryptoKeyAccessRule(new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null), CryptoKeyRights.FullControl, AccessControlType.Allow));
			cryptoKeySecurity.AddAccessRule(new CryptoKeyAccessRule(new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null), CryptoKeyRights.FullControl, AccessControlType.Allow));
			cryptoKeySecurity.AddAccessRule(new CryptoKeyAccessRule(new NTAccount(SPConstants.WorkerProcessGroupName), CryptoKeyRights.ReadData | CryptoKeyRights.GenericRead, AccessControlType.Allow));
			cryptoKeySecurity.AddAccessRule(new CryptoKeyAccessRule(new SecurityIdentifier(WellKnownSidType.NetworkServiceSid, null), CryptoKeyRights.ReadData | CryptoKeyRights.GenericRead, AccessControlType.Allow));
			return cryptoKeySecurity;
		}

		// Token: 0x06007BAC RID: 31660 RVA: 0x0038CAC8 File Offset: 0x0038ACC8
		private void ProvisionLocalSslCertificate()
		{
			if (null == this.m_ManagedSslCertificateBlob)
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
					foreach (X509Extension x509Extension in x509Certificate.Extensions)
					{
						if (x509Extension.Oid.Value == "2.5.29.17")
						{
							X509SubjectAlternativeNameExtension x509SubjectAlternativeNameExtension = new X509SubjectAlternativeNameExtension(x509Extension);
							foreach (string text in x509SubjectAlternativeNameExtension.DnsNames)
							{
								if (string.Compare(text, address, StringComparison.OrdinalIgnoreCase) == 0)
								{
									flag2 = true;
									break;
								}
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
				if (x509Certificate != null)
				{
					return;
				}
				ULS.SendTraceTag(1718039656U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Issuing a new managed ssl certificate for '{0}' '{1}' ({2})", new object[]
				{
					base.GetType().Name,
					this.Name,
					base.Id
				});
				X509ExtensionCollection x509ExtensionCollection = new X509ExtensionCollection();
				x509ExtensionCollection.Add(new X509SubjectAlternativeNameExtension(new X509AlternativeName[]
				{
					X509AlternativeName.CreateDnsName("localhost"),
					X509AlternativeName.CreateDnsName(SPServer.LocalOrThrow.Address.ToLowerInvariant())
				}));
				SPCertificateAuthority localOrThrow = SPCertificateAuthority.LocalOrThrow;
				X509Certificate2 x509Certificate2 = localOrThrow.Issue("CN=SharePoint Services, OU=SharePoint, O=Microsoft, C=US", x509ExtensionCollection);
				try
				{
					ULS.SendTraceTag(1718039657U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Successfully issued a new managed ssl certificate for '{0}' '{1}' ({2})", new object[]
					{
						base.GetType().Name,
						this.Name,
						base.Id
					});
					SecureString secureString = SPCertificateAuthority.ExportCertificateToSecureString(x509Certificate2);
					CryptoKeySecurity sslPrivateKeySecurity = SPIisWebServiceSettings.GetSslPrivateKeySecurity();
					SPCertificateAuthority.ProvisionCertificate("SharePoint", StoreLocation.LocalMachine, secureString, sslPrivateKeySecurity);
					return;
				}
				finally
				{
					CertificateManager.ReleaseCertificate(x509Certificate2);
				}
			}
			if (!CertificateManager.CertificateExists("SharePoint", StoreLocation.LocalMachine, this.SslCertificateFindType, this.SslCertificateFindValue))
			{
				ULS.SendTraceTag(1718039658U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Adding the managed ssl certificate to the default local machine certificate store for '{0}' '{1}' ({2})", new object[]
				{
					base.GetType().Name,
					this.Name,
					base.Id
				});
				CryptoKeySecurity sslPrivateKeySecurity2 = SPIisWebServiceSettings.GetSslPrivateKeySecurity();
				SPCertificateAuthority.ProvisionCertificate("SharePoint", StoreLocation.LocalMachine, this.m_ManagedSslCertificateBlob.GetSecureStringValue(), sslPrivateKeySecurity2);
				ULS.SendTraceTag(1718039659U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully added the managed ssl certificate to the default local machine certificate store for '{0}' '{1}' ({2})", new object[]
				{
					base.GetType().Name,
					this.Name,
					base.Id
				});
			}
		}

		// Token: 0x06007BAD RID: 31661 RVA: 0x0038CDC4 File Offset: 0x0038AFC4
		private void UnprovisionSslCertificates()
		{
			ULS.SendTraceTag(1731343409U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Removing default ssl certificates from the default local machine certificate store for '{0}' '{1}' ({2})", new object[]
			{
				base.GetType().Name,
				this.Name,
				base.Id
			});
			if (!string.IsNullOrEmpty(this.SslCertificateFindValue))
			{
				SPCertificateAuthority.UnprovisionCertificates("SharePoint", StoreLocation.LocalMachine, this.SslCertificateFindType, this.SslCertificateFindValue);
			}
			SPCertificateAuthority.UnprovisionCertificates("SharePoint", StoreLocation.LocalMachine, X509FindType.FindBySubjectDistinguishedName, "CN=SharePoint Services, OU=SharePoint, O=Microsoft, C=US");
			ULS.SendTraceTag(1731343410U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully removed default ssl certificates from the default local machine certificate store for '{0}' '{1}' ({2})", new object[]
			{
				base.GetType().Name,
				this.Name,
				base.Id
			});
		}

		// Token: 0x06007BAE RID: 31662 RVA: 0x0038CE8C File Offset: 0x0038B08C
		private bool ProvisionAuthenticationProviders(Configuration webConfig)
		{
			ULS.SendTraceTag(1718039660U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Provisioning authentication providers for '{0}' '{1}' ({2})", new object[]
			{
				base.GetType().Name,
				this.Name,
				base.Id
			});
			bool flag = false;
			SystemWebSectionGroup systemWebSectionGroup = webConfig.SectionGroups["system.web"] as SystemWebSectionGroup;
			if (systemWebSectionGroup == null)
			{
				ULS.SendTraceTag(1718039661U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Adding system.web configuration section.");
				systemWebSectionGroup = new SystemWebSectionGroup();
				webConfig.SectionGroups.Add("system.web", systemWebSectionGroup);
				systemWebSectionGroup.ForceDeclaration(true);
				flag = true;
			}
			if (!systemWebSectionGroup.IsDeclared)
			{
				ULS.SendTraceTag(1718039662U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Ensuring that the system.web configuration section is declared.");
				systemWebSectionGroup.ForceDeclaration(true);
				flag = true;
			}
			ConfigurationSectionGroup configurationSectionGroup = systemWebSectionGroup;
			RoleManagerSection roleManagerSection = systemWebSectionGroup.RoleManager;
			if (roleManagerSection == null)
			{
				ULS.SendTraceTag(1718039663U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Adding roleManager configuration section.");
				roleManagerSection = new RoleManagerSection();
				configurationSectionGroup.Sections.Add("roleManager", roleManagerSection);
				flag = true;
			}
			if (roleManagerSection.Providers != null)
			{
				ULS.SendTraceTag(1718039664U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Adding claims authentication role provider.");
				roleManagerSection.Providers.Clear();
				ProviderSettings providerSettings = new ProviderSettings("c", typeof(SPClaimsAuthRoleProvider).AssemblyQualifiedName);
				roleManagerSection.Providers.Add(providerSettings);
				roleManagerSection.DefaultProvider = "c";
				roleManagerSection.Enabled = true;
				flag = true;
			}
			MembershipSection membershipSection = systemWebSectionGroup.Membership;
			if (membershipSection == null)
			{
				ULS.SendTraceTag(1718039665U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Adding membership configuration section.");
				membershipSection = new MembershipSection();
				configurationSectionGroup.Sections.Add("membership", membershipSection);
				flag = true;
			}
			if (membershipSection.Providers != null)
			{
				ULS.SendTraceTag(1718039666U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Adding claims authentication membership provider.");
				membershipSection.Providers.Clear();
				ProviderSettings providerSettings2 = new ProviderSettings("i", typeof(SPClaimsAuthMembershipProvider).AssemblyQualifiedName);
				membershipSection.Providers.Add(providerSettings2);
				membershipSection.DefaultProvider = "i";
				flag = true;
			}
			ULS.SendTraceTag(1681078073U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Provisioned authentication providers for '{0}' '{1}' ({2})", new object[]
			{
				base.GetType().Name,
				this.Name,
				base.Id
			});
			return flag;
		}

		// Token: 0x06007BAF RID: 31663 RVA: 0x0038D0E4 File Offset: 0x0038B2E4
		private void ProvisionWebSiteSettings()
		{
			ULS.SendTraceTag(1681078067U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Provisioning web site settings for '{0}' '{1}' ({2})", new object[]
			{
				base.GetType().Name,
				this.Name,
				base.Id
			});
			Configuration configuration = this.OpenConfiguration(null);
			if (configuration == null)
			{
				throw new InvalidOperationException("SPResource.GetString(Strings.WebServiceConfigurationNotFound)");
			}
			ULS.SendTraceTag(1681078069U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Opened web.config at '{0}'.", new object[] { configuration.FilePath });
			if (configuration.AppSettings.Settings["aspnet:UseTaskFriendlySynchronizationContext"] == null)
			{
				ULS.SendTraceTag(35991956U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Adding UseTaskFriendlySynchronizationContext configuration setting.");
				configuration.AppSettings.Settings.Add("aspnet:UseTaskFriendlySynchronizationContext", "true");
			}
			SPServiceApplicationConfigurationSectionGroup spserviceApplicationConfigurationSectionGroup = (SPServiceApplicationConfigurationSectionGroup)configuration.SectionGroups["microsoft.sharepoint"];
			if (spserviceApplicationConfigurationSectionGroup == null)
			{
				ULS.SendTraceTag(1681078070U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Adding SharePoint web services configuration section.");
				spserviceApplicationConfigurationSectionGroup = new SPServiceApplicationConfigurationSectionGroup();
				configuration.SectionGroups.Add("microsoft.sharepoint", spserviceApplicationConfigurationSectionGroup);
			}
			if ((SPServiceApplicationConfigurationSection)spserviceApplicationConfigurationSectionGroup.Sections["serviceApplications"] == null)
			{
				ULS.SendTraceTag(1681078071U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Adding SharePoint web services configuration section.");
				SPServiceApplicationConfigurationSection spserviceApplicationConfigurationSection = new SPServiceApplicationConfigurationSection();
				spserviceApplicationConfigurationSectionGroup.Sections.Add("serviceApplications", spserviceApplicationConfigurationSection);
			}
			MicrosoftIdentityModelSection microsoftIdentityModelSection = (MicrosoftIdentityModelSection)configuration.Sections["microsoft.identityModel"];
			if (microsoftIdentityModelSection != null)
			{
				ServiceElement element = microsoftIdentityModelSection.ServiceElements.GetElement(string.Empty);
				if (element != null)
				{
					CustomTypeElement customTypeElement = new CustomTypeElement();
					string text = Assembly.GetExecutingAssembly().FullName.Replace("Microsoft.SharePoint", "Microsoft.SharePoint.IdentityModel");
					Assembly assembly = Assembly.Load(text);
					customTypeElement.TypeName = assembly.GetType("Microsoft.SharePoint.IdentityModel.SPClaimsAuthenticationManager");
					element.ClaimsAuthenticationManager = customTypeElement;
					element.FederatedAuthentication = null;
					element.MaximumClockSkew = null;
				}
			}
			bool flag = this.ProvisionAuthenticationProviders(configuration);
			if (flag)
			{
				ULS.SendTraceTag(1681078072U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Updating SharePoint web services configuration at '{0}'.", new object[] { configuration.FilePath });
				configuration.Save();
			}
			ULS.SendTraceTag(1718039667U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Provisioned web site settings for '{0}' '{1}' ({2})", new object[]
			{
				base.GetType().Name,
				this.Name,
				base.Id
			});
		}

		// Token: 0x06007BB0 RID: 31664 RVA: 0x0038D364 File Offset: 0x0038B564
		internal Configuration OpenConfiguration(string locationSubPath)
		{
			string webSiteInstallPath = SPIisWebServiceSettings.GetWebSiteInstallPath();
			FileInfo fileInfo = new FileInfo(Path.Combine(webSiteInstallPath, "web.config"));
			if (FileAttributes.ReparsePoint == (fileInfo.Attributes & FileAttributes.ReparsePoint))
			{
				string text = SPUtility.GetSymLinkTarget(fileInfo.FullName);
				ULS.SendTraceTag(3508432U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Convert symbolic link {0} to its target {1} ", new object[] { fileInfo.FullName, text });
				if (!string.IsNullOrEmpty(text))
				{
					text = text.Replace("\\\\?\\", string.Empty);
					fileInfo = new FileInfo(text);
				}
			}
			if (fileInfo.IsReadOnly)
			{
				ULS.SendTraceTag(3508433U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Ensure the {0} can be modified ", new object[] { fileInfo.FullName });
				fileInfo.IsReadOnly = false;
			}
			return WebConfigurationManager.OpenMappedWebConfiguration(new WebConfigurationFileMap
			{
				VirtualDirectories = { 
				{
					"/",
					new VirtualDirectoryMapping(webSiteInstallPath, true)
				} }
			}, "/", this.IisSiteName, locationSubPath);
		}

		// Token: 0x06007BB1 RID: 31665 RVA: 0x0038D464 File Offset: 0x0038B664
		private static string GetWebSiteInstallPath()
		{
			string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath("WebServices\\Root");
			if (string.IsNullOrEmpty(currentGenericSetupPath))
			{
				throw new InvalidOperationException("SPResource.GetString(Strings.WebServicesInstallPathNotFoundErrorText)");
			}
			return currentGenericSetupPath;
		}

		// Token: 0x040045A2 RID: 17826
		internal const string DefaultName = "SharePoint Web Services";

		// Token: 0x040045A3 RID: 17827
		private const string RootApplicationPoolName = "SharePoint Web Services Root";

		// Token: 0x040045A4 RID: 17828
		private const string DefaultHttpBindingName = "http";

		// Token: 0x040045A5 RID: 17829
		private const string DefaultHttpsBindingName = "https";

		// Token: 0x040045A6 RID: 17830
		private const string DefaultNetTcpBindingName = "net.tcp";

		// Token: 0x040045A7 RID: 17831
		private const string DefaultNetPipeBindingName = "net.pipe";

		// Token: 0x040045A8 RID: 17832
		private const int DefaultPort = 32843;

		// Token: 0x040045A9 RID: 17833
		private const int DefaultSecurePort = 32844;

		// Token: 0x040045AA RID: 17834
		private const int DefaultNetTcpPort = 32845;

		// Token: 0x040045AB RID: 17835
		internal const string DefaultSslCertificateStoreName = "SharePoint";

		// Token: 0x040045AC RID: 17836
		private const string DefaultSslCertificateSubjectName = "CN=SharePoint Services, OU=SharePoint, O=Microsoft, C=US";

		// Token: 0x040045AD RID: 17837
		[Persisted]
		private int m_HttpPort;

		// Token: 0x040045AE RID: 17838
		[Persisted]
		private int m_HttpsPort;

		// Token: 0x040045AF RID: 17839
		[Persisted]
		private int m_NetTcpPort;

		// Token: 0x040045B0 RID: 17840
		[Persisted]
		private TimeSpan m_CertificateValidatorCacheEntryLifetime;

		// Token: 0x040045B1 RID: 17841
		[Persisted]
		private string m_SslCertificateStoreName;

		// Token: 0x040045B2 RID: 17842
		[Persisted]
		private X509FindType m_SslCertificateFindType;

		// Token: 0x040045B3 RID: 17843
		[Persisted]
		private string m_SslCertificateFindValue;

		// Token: 0x040045B4 RID: 17844
		[Persisted]
		private bool m_ManageSslCertificate;

		// Token: 0x040045B5 RID: 17845
		[Persisted]
		private SPEncryptedString m_ManagedSslCertificateBlob;

		// Token: 0x040045B6 RID: 17846
		private Dictionary<string, SPIisBinding> m_Bindings;

		// Token: 0x040045B7 RID: 17847
		private X509Certificate2 m_CachedSslCertificate;

		// Token: 0x040045B8 RID: 17848
		private object m_CachedSslCertificateLock = new object();
	}
}
