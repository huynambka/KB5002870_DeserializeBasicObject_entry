using System;
using System.Globalization;
using System.Security;
using System.Security.AccessControl;
using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B6F RID: 7023
	internal sealed class SPSecurityTokenServiceCertificate : SPAutoSerializingObject
	{
		// Token: 0x06011785 RID: 71557 RVA: 0x006CA614 File Offset: 0x006C8814
		public SPSecurityTokenServiceCertificate()
		{
		}

		// Token: 0x06011786 RID: 71558 RVA: 0x006CA627 File Offset: 0x006C8827
		public SPSecurityTokenServiceCertificate(string defaultCertificateStoreName, string defaultCertificateSubjectName)
		{
			this.m_DefaultCertificateStoreName = defaultCertificateStoreName;
			this.m_DefaultCertificateSubjectName = defaultCertificateSubjectName;
			this.m_CertificateStoreName = defaultCertificateStoreName;
			this.m_IsInitialized = false;
		}

		// Token: 0x06011787 RID: 71559 RVA: 0x006CA658 File Offset: 0x006C8858
		internal void Provision(SPSecurityTokenServiceApplication serviceApplication)
		{
			if (null == serviceApplication)
			{
				throw new ArgumentNullException("serviceApplication");
			}
			if (null == this.m_ManagedCertificateBlob)
			{
				SPCertificateAuthority localOrThrow = SPCertificateAuthority.LocalOrThrow;
				X509Certificate2 x509Certificate = localOrThrow.Issue(this.DefaultCertificateSubjectName);
				try
				{
					this.ImportCertificate(serviceApplication, x509Certificate);
				}
				finally
				{
					CertificateManager.ReleaseCertificate(x509Certificate);
				}
			}
		}

		// Token: 0x06011788 RID: 71560 RVA: 0x006CA6BC File Offset: 0x006C88BC
		internal void ProvisionLocal()
		{
			using (new SPMonitoredScope("SPSecurityTokenServiceApplication.ProvisionLocal()", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
			{
				if (null == this.m_ManagedCertificateBlob)
				{
					throw new InvalidOperationException();
				}
				if (!CertificateManager.CertificateExists(this.DefaultCertificateStoreName, StoreLocation.LocalMachine, X509FindType.FindByThumbprint, this.m_ManagedCertificateThumbprint))
				{
					CryptoKeySecurity cryptoKeySecurity = new CryptoKeySecurity();
					cryptoKeySecurity.AddAccessRule(new CryptoKeyAccessRule(new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null), CryptoKeyRights.FullControl, AccessControlType.Allow));
					cryptoKeySecurity.AddAccessRule(new CryptoKeyAccessRule(new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null), CryptoKeyRights.FullControl, AccessControlType.Allow));
					int num = 5;
					for (int i = 1; i <= num; i++)
					{
						try
						{
							cryptoKeySecurity.AddAccessRule(new CryptoKeyAccessRule(new NTAccount("IIS APPPOOL\\SecurityTokenServiceApplicationPool"), CryptoKeyRights.ReadData | CryptoKeyRights.GenericRead, AccessControlType.Allow));
							break;
						}
						catch (Exception ex)
						{
							if (i == num)
							{
								throw;
							}
							ULS.SendTraceTag(4289886U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Monitorable, "SPSecurityTokenServiceApplication.ProvisionLocal failed.  This is expected if the IIS admin process isn't done creating {0}.  Retrying.  {1}.", new object[]
							{
								"IIS APPPOOL\\SecurityTokenServiceApplicationPool",
								ex.ToString()
							});
							Thread.Sleep(1000);
						}
					}
					SPCertificateAuthority.ProvisionCertificate(this.DefaultCertificateStoreName, StoreLocation.LocalMachine, this.m_ManagedCertificateBlob.GetSecureStringValue(), cryptoKeySecurity);
				}
			}
		}

		// Token: 0x06011789 RID: 71561 RVA: 0x006CA7F4 File Offset: 0x006C89F4
		private void ClearCertificateProperties()
		{
			if (!this.m_IsInitialized)
			{
				ULS.SendTraceTag(7976193U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPSecurityTokenServiceCertificate: Certificate to revoke isn't initialized.");
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "CertificateIsNotInitialized", new object[0]));
			}
			ULS.SendTraceTag(7976194U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPSecurityTokenServiceCertificate: Clearing up all certificate's persisted properties. Thumbprint: '{0}'. StoreName: '{1}'.", new object[] { this.m_CertificateThumbprint, this.m_CertificateStoreName });
			this.m_ManageCertificate = false;
			this.m_CertificateThumbprint = null;
			this.m_CertificateStoreName = this.m_DefaultCertificateStoreName;
			this.m_ManagedCertificateBlob = null;
			this.m_CachedCertificate = null;
			this.m_ManagedCertificateThumbprint = null;
			this.m_IsInitialized = false;
		}

		// Token: 0x0601178A RID: 71562 RVA: 0x006CA8A0 File Offset: 0x006C8AA0
		internal void UnprovisionCertificates()
		{
			if (!this.m_IsInitialized)
			{
				ULS.SendTraceTag(1381272U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPSecurityTokenServiceCertificate: Certificate to revoke isn't initialized.");
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "CertificateIsNotInitialized", new object[0]));
			}
			ULS.SendTraceTag(7976195U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPSecurityTokenServiceCertificate: Revoking current managed certificate. Thumbprint: '{0}'. StoreName: '{1}'.", new object[] { this.m_CertificateThumbprint, this.m_CertificateStoreName });
			if (!string.IsNullOrEmpty(this.m_ManagedCertificateThumbprint))
			{
				SPCertificateAuthority.UnprovisionCertificates(this.DefaultCertificateStoreName, StoreLocation.LocalMachine, X509FindType.FindByThumbprint, this.m_ManagedCertificateThumbprint);
			}
			SPCertificateAuthority.UnprovisionCertificates(this.DefaultCertificateStoreName, StoreLocation.LocalMachine, X509FindType.FindBySubjectDistinguishedName, this.DefaultCertificateSubjectName);
			this.ClearCertificateProperties();
		}

		// Token: 0x0601178B RID: 71563 RVA: 0x006CA950 File Offset: 0x006C8B50
		internal void RevokeCertificate()
		{
			if (!this.m_IsInitialized)
			{
				ULS.SendTraceTag(7976196U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPSecurityTokenServiceCertificate: Certificate to revoke isn't initialized.");
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "CertificateIsNotInitialized", new object[0]));
			}
			ULS.SendTraceTag(7976197U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPSecurityTokenServiceCertificate: Revoking current certificate. Thumbprint: '{0}'. StoreName: '{1}'. IsManaged: '{2}'.", new object[] { this.m_CertificateThumbprint, this.m_CertificateStoreName, this.m_ManageCertificate });
			if (this.ManageCertificate)
			{
				this.UnprovisionCertificates();
			}
			else
			{
				this.ClearCertificateProperties();
			}
			ULS.SendTraceTag(7976198U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPSecurityTokenServiceCertificate: Finished revoking certificate.");
		}

		// Token: 0x17005574 RID: 21876
		// (get) Token: 0x0601178C RID: 71564 RVA: 0x006CAA00 File Offset: 0x006C8C00
		public string DefaultCertificateStoreName
		{
			get
			{
				return this.m_DefaultCertificateStoreName;
			}
		}

		// Token: 0x17005575 RID: 21877
		// (get) Token: 0x0601178D RID: 71565 RVA: 0x006CAA08 File Offset: 0x006C8C08
		public string DefaultCertificateSubjectName
		{
			get
			{
				return this.m_DefaultCertificateSubjectName;
			}
		}

		// Token: 0x17005576 RID: 21878
		// (get) Token: 0x0601178E RID: 71566 RVA: 0x006CAA10 File Offset: 0x006C8C10
		// (set) Token: 0x0601178F RID: 71567 RVA: 0x006CAA18 File Offset: 0x006C8C18
		public bool ManageCertificate
		{
			get
			{
				return this.m_ManageCertificate;
			}
			set
			{
				this.m_ManageCertificate = value;
			}
		}

		// Token: 0x17005577 RID: 21879
		// (get) Token: 0x06011790 RID: 71568 RVA: 0x006CAA24 File Offset: 0x006C8C24
		public string CertificateStoreName
		{
			get
			{
				string text = this.m_CertificateStoreName;
				if (string.IsNullOrEmpty(text))
				{
					text = this.DefaultCertificateStoreName;
				}
				return text;
			}
		}

		// Token: 0x17005578 RID: 21880
		// (get) Token: 0x06011791 RID: 71569 RVA: 0x006CAA48 File Offset: 0x006C8C48
		public string CertificateThumbprint
		{
			get
			{
				return this.m_CertificateThumbprint;
			}
		}

		// Token: 0x17005579 RID: 21881
		// (get) Token: 0x06011792 RID: 71570 RVA: 0x006CAA50 File Offset: 0x006C8C50
		public X509Certificate2 Certificate
		{
			get
			{
				if (!this.IsInitialized)
				{
					ULS.SendTraceTag(7976199U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPSecurityTokenServiceCertificate.Certificate: The certificate isn't initialized. Returning null.");
					return null;
				}
				if (this.m_CachedCertificate == null)
				{
					lock (this.m_CachedCertificateLock)
					{
						if (this.m_CachedCertificate == null)
						{
							try
							{
								using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
								{
									string certificateThumbprint = this.CertificateThumbprint;
									this.m_CachedCertificate = CertificateManager.GetCertificate(this.CertificateStoreName, StoreLocation.LocalMachine, X509FindType.FindByThumbprint, certificateThumbprint);
								}
							}
							catch
							{
								throw;
							}
						}
					}
				}
				return this.m_CachedCertificate;
			}
		}

		// Token: 0x1700557A RID: 21882
		// (get) Token: 0x06011793 RID: 71571 RVA: 0x006CAB0C File Offset: 0x006C8D0C
		public bool IsInitialized
		{
			get
			{
				return this.m_IsInitialized;
			}
		}

		// Token: 0x06011794 RID: 71572 RVA: 0x006CAB14 File Offset: 0x006C8D14
		public void SetCertificateReference(string storeName, string thumbprint)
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
			this.m_ManageCertificate = false;
			lock (this.m_CachedCertificateLock)
			{
				this.m_CertificateStoreName = storeName;
				this.m_CertificateThumbprint = text;
				this.m_CachedCertificate = null;
			}
			this.m_IsInitialized = true;
		}

		// Token: 0x06011795 RID: 71573 RVA: 0x006CABAC File Offset: 0x006C8DAC
		public void ImportCertificate(SPPersistedObject owner, X509Certificate2 certificate)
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
			this.m_ManagedCertificateBlob = new SPEncryptedString(null, owner);
			this.m_ManagedCertificateBlob.UpdateSecureStringValue(secureString);
			this.m_ManagedCertificateThumbprint = certificate.Thumbprint;
			this.m_ManageCertificate = true;
			lock (this.m_CachedCertificateLock)
			{
				this.m_CertificateStoreName = this.DefaultCertificateStoreName;
				this.m_CertificateThumbprint = certificate.Thumbprint;
				this.m_CachedCertificate = null;
			}
			this.m_IsInitialized = true;
		}

		// Token: 0x06011796 RID: 71574 RVA: 0x006CAC6C File Offset: 0x006C8E6C
		internal bool Matches(X509Certificate2 certificate)
		{
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			return this.IsInitialized && string.Equals(this.CertificateThumbprint, certificate.Thumbprint, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x06011797 RID: 71575 RVA: 0x006CAC98 File Offset: 0x006C8E98
		internal bool Matches(string storeName, string thumbprint)
		{
			if (string.IsNullOrWhiteSpace(storeName))
			{
				throw new ArgumentNullException("storeName");
			}
			if (string.IsNullOrWhiteSpace(thumbprint))
			{
				throw new ArgumentNullException("thumbprint");
			}
			return this.IsInitialized && this.CertificateStoreName.Equals(storeName, StringComparison.OrdinalIgnoreCase) && this.CertificateThumbprint.Equals(thumbprint, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x0400B7C8 RID: 47048
		[Persisted]
		private string m_DefaultCertificateStoreName;

		// Token: 0x0400B7C9 RID: 47049
		[Persisted]
		private string m_DefaultCertificateSubjectName;

		// Token: 0x0400B7CA RID: 47050
		[Persisted]
		private string m_CertificateStoreName;

		// Token: 0x0400B7CB RID: 47051
		[Persisted]
		private string m_CertificateThumbprint;

		// Token: 0x0400B7CC RID: 47052
		[Persisted]
		private bool m_ManageCertificate;

		// Token: 0x0400B7CD RID: 47053
		[Persisted]
		private bool m_IsInitialized;

		// Token: 0x0400B7CE RID: 47054
		[Persisted]
		private SPEncryptedString m_ManagedCertificateBlob;

		// Token: 0x0400B7CF RID: 47055
		[Persisted]
		private string m_ManagedCertificateThumbprint;

		// Token: 0x0400B7D0 RID: 47056
		private object m_CachedCertificateLock = new object();

		// Token: 0x0400B7D1 RID: 47057
		private X509Certificate2 m_CachedCertificate;
	}
}
