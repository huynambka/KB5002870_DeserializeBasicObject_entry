using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;
using Microsoft.SharePoint.AdministrationOperation;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000792 RID: 1938
	[Guid("5BB71AD9-3FF4-4C94-AF0B-069B26CBD836")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	internal sealed class SPCertificateAuthority : SPPersistedObject
	{
		// Token: 0x06004B69 RID: 19305 RVA: 0x0024BC68 File Offset: 0x00249E68
		[EditorBrowsable(EditorBrowsableState.Never)]
		public SPCertificateAuthority()
		{
		}

		// Token: 0x06004B6A RID: 19306 RVA: 0x0024BC70 File Offset: 0x00249E70
		private SPCertificateAuthority(string name, SPFarm parent)
			: base(name, parent)
		{
			this.Status = SPObjectStatus.Disabled;
		}

		// Token: 0x06004B6B RID: 19307 RVA: 0x0024BC84 File Offset: 0x00249E84
		internal static SPCertificateAuthority EnsureLocal(SPFarm farm)
		{
			if (null == farm)
			{
				throw new ArgumentNullException("farm");
			}
			SPCertificateAuthority spcertificateAuthority = SPCertificateAuthority.GetLocal(farm);
			if (null == spcertificateAuthority)
			{
				spcertificateAuthority = new SPCertificateAuthority(SPConstants.DefaultLocalObjectName, farm);
				spcertificateAuthority.Update(true);
			}
			return spcertificateAuthority;
		}

		// Token: 0x170014B4 RID: 5300
		// (get) Token: 0x06004B6C RID: 19308 RVA: 0x0024BCC9 File Offset: 0x00249EC9
		public static SPCertificateAuthority Local
		{
			get
			{
				return SPCertificateAuthority.GetLocal(SPFarm.Local);
			}
		}

		// Token: 0x170014B5 RID: 5301
		// (get) Token: 0x06004B6D RID: 19309 RVA: 0x0024BCD8 File Offset: 0x00249ED8
		internal static SPCertificateAuthority LocalOrThrow
		{
			get
			{
				SPCertificateAuthority local = SPCertificateAuthority.Local;
				if (null == local)
				{
					throw new SPException(SPResource.GetString("Cert_CertificateAuthorityNotFound", new object[0]));
				}
				return local;
			}
		}

		// Token: 0x06004B6E RID: 19310 RVA: 0x0024BD0B File Offset: 0x00249F0B
		private static SPCertificateAuthority GetLocal(SPFarm farm)
		{
			if (null == farm)
			{
				return null;
			}
			return (SPCertificateAuthority)farm.GetObject(SPConstants.DefaultLocalObjectName, farm.Id, typeof(SPCertificateAuthority));
		}

		// Token: 0x06004B6F RID: 19311 RVA: 0x0024BD38 File Offset: 0x00249F38
		public override void Provision()
		{
			bool flag = false;
			if (null == this.m_ExportedRootCertificate)
			{
				X500DistinguishedName x500DistinguishedName = new X500DistinguishedName("CN=SharePoint Root Authority, OU=SharePoint, O=Microsoft, C=US");
				DateTime dateTime = DateTime.UtcNow - TimeSpan.FromHours(24.0);
				DateTime dateTime2 = new DateTime(9999, 1, 1, 0, 0, 0, DateTimeKind.Utc);
				using (RSACryptoServiceProvider rsacryptoServiceProvider = new RSACryptoServiceProvider(4096, new CspParameters
				{
					Flags = CspProviderFlags.UseMachineKeyStore,
					ProviderType = 1,
					KeyNumber = 2,
					KeyContainerName = "CLR{" + Guid.NewGuid().ToString().ToUpperInvariant() + "}"
				}))
				{
					X509Certificate2 x509Certificate = Microsoft.SharePoint.Utilities.CertificateManager.IssueSelfSignedCertificate(rsacryptoServiceProvider, x500DistinguishedName, dateTime, dateTime2, null);
					try
					{
						SecureString secureString = SPCertificateAuthority.ExportCertificateToSecureString(x509Certificate);
						this.m_ExportedRootCertificate = new SPEncryptedString(null, this);
						this.m_ExportedRootCertificate.UpdateSecureStringValue(secureString);
					}
					finally
					{
						Microsoft.SharePoint.Utilities.CertificateManager.ReleaseCertificate(x509Certificate);
					}
				}
				flag = true;
			}
			if (this.Status != SPObjectStatus.Online)
			{
				this.Status = SPObjectStatus.Online;
				flag = true;
			}
			if (flag)
			{
				this.Update();
			}
		}

		// Token: 0x06004B70 RID: 19312 RVA: 0x0024BE6C File Offset: 0x0024A06C
		internal X509Certificate2 Issue(string subjectName)
		{
			return this.Issue(subjectName, null);
		}

		// Token: 0x06004B71 RID: 19313 RVA: 0x0024BE78 File Offset: 0x0024A078
		internal X509Certificate2 Issue(string subjectName, X509ExtensionCollection extensions)
		{
			DateTime dateTime = DateTime.UtcNow - TimeSpan.FromHours(24.0);
			DateTime dateTime2 = new DateTime(9999, 1, 1, 0, 0, 0, DateTimeKind.Utc);
			X500DistinguishedName x500DistinguishedName = new X500DistinguishedName(subjectName);
			return this.Issue(x500DistinguishedName, dateTime, dateTime2, extensions);
		}

		// Token: 0x06004B72 RID: 19314 RVA: 0x0024BEC4 File Offset: 0x0024A0C4
		private X509Certificate2 Issue(X500DistinguishedName subjectName, DateTime notBefore, DateTime notAfter, X509ExtensionCollection extensions)
		{
			if (subjectName == null)
			{
				throw new ArgumentNullException("subjectName");
			}
			CspParameters cspParameters = new CspParameters();
			cspParameters.Flags = CspProviderFlags.UseMachineKeyStore;
			cspParameters.ProviderType = 1;
			cspParameters.KeyNumber = 1;
			cspParameters.KeyContainerName = "CLR{" + Guid.NewGuid().ToString().ToUpperInvariant() + "}";
			X509Certificate2 x509Certificate;
			try
			{
				using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
				{
					X509Certificate2 rootCertificate = this.GetRootCertificate(true);
					try
					{
						RSACryptoServiceProvider rsacryptoServiceProvider = new RSACryptoServiceProvider(2048, cspParameters);
						try
						{
							x509Certificate = Microsoft.SharePoint.Utilities.CertificateManager.IssueCertificate(rootCertificate, rsacryptoServiceProvider, subjectName, notBefore, notAfter, extensions);
						}
						catch
						{
							rsacryptoServiceProvider.Clear();
							throw;
						}
					}
					finally
					{
						Microsoft.SharePoint.Utilities.CertificateManager.ReleaseCertificate(rootCertificate);
					}
				}
			}
			catch
			{
				throw;
			}
			return x509Certificate;
		}

		// Token: 0x170014B6 RID: 5302
		// (get) Token: 0x06004B73 RID: 19315 RVA: 0x0024BFAC File Offset: 0x0024A1AC
		public X509Certificate2 RootCertificate
		{
			get
			{
				return this.GetRootCertificate(false);
			}
		}

		// Token: 0x06004B74 RID: 19316 RVA: 0x0024BFB8 File Offset: 0x0024A1B8
		private X509Certificate2 GetRootCertificate(bool includePrivateKey)
		{
			if (null == this.m_ExportedRootCertificate)
			{
				return null;
			}
			X509Certificate2 x509Certificate;
			try
			{
				using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
				{
					byte[] array = Convert.FromBase64String(SPSecureString.ToString(this.m_ExportedRootCertificate.SecureStringValue));
					x509Certificate = new X509Certificate2(array, null, X509KeyStorageFlags.MachineKeySet);
					if (!includePrivateKey)
					{
						byte[] rawData = x509Certificate.RawData;
						Microsoft.SharePoint.Utilities.CertificateManager.ReleaseCertificate(x509Certificate);
						x509Certificate = new X509Certificate2(rawData);
					}
				}
			}
			catch
			{
				throw;
			}
			return x509Certificate;
		}

		// Token: 0x06004B75 RID: 19317 RVA: 0x0024C040 File Offset: 0x0024A240
		public static void ProvisionCertificate(string storeName, StoreLocation storeLocation, SecureString exportedCertificate, CryptoKeySecurity security)
		{
			if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				SPCertificateProvisioningAssistant.ProvisionCertificate(storeName, storeLocation, exportedCertificate, security);
				return;
			}
			string securityDescriptorSddlForm = security.GetSecurityDescriptorSddlForm(AccessControlSections.All);
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			administrationOperation.DoProvisionCertificate(storeName, storeLocation, SPSecureString.ToString(exportedCertificate), securityDescriptorSddlForm);
		}

		// Token: 0x06004B76 RID: 19318 RVA: 0x0024C07C File Offset: 0x0024A27C
		public static void UnprovisionCertificates(string storeName, StoreLocation storeLocation, X509FindType findType, string findValue)
		{
			if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				SPCertificateProvisioningAssistant.UnprovisionCertificates(storeName, storeLocation, findType, findValue);
				return;
			}
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			administrationOperation.DoUnprovisionCertificates(storeName, storeLocation, findType, findValue);
		}

		// Token: 0x06004B77 RID: 19319 RVA: 0x0024C0AC File Offset: 0x0024A2AC
		internal static void ClearSharePointCertificateStore()
		{
			try
			{
				SPCertificateAuthority.UnprovisionCertificates("SharePoint", StoreLocation.LocalMachine, X509FindType.FindBySubjectName, string.Empty);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1731622778U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "A failure occurred while clearing the SharePoint certificate store: {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x170014B7 RID: 5303
		// (get) Token: 0x06004B78 RID: 19320 RVA: 0x0024C108 File Offset: 0x0024A308
		private static bool ProvisionLocally
		{
			get
			{
				return SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin();
			}
		}

		// Token: 0x06004B79 RID: 19321 RVA: 0x0024C110 File Offset: 0x0024A310
		internal static SecureString ExportCertificateToSecureString(X509Certificate2 certificate)
		{
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			byte[] array = certificate.Export(X509ContentType.Pfx);
			return SPSecureString.FromString(Convert.ToBase64String(array));
		}

		// Token: 0x04002EA6 RID: 11942
		private const string RootCertName = "CN=SharePoint Root Authority, OU=SharePoint, O=Microsoft, C=US";

		// Token: 0x04002EA7 RID: 11943
		private const int RootKeyLength = 4096;

		// Token: 0x04002EA8 RID: 11944
		[Persisted]
		private SPEncryptedString m_ExportedRootCertificate;
	}
}
