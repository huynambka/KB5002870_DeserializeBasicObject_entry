using System;
using System.Security;
using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C5A RID: 3162
	internal static class SPCertificateProvisioningAssistant
	{
		// Token: 0x06008847 RID: 34887 RVA: 0x003C3AA4 File Offset: 0x003C1CA4
		public static void ProvisionCertificate(string storeName, StoreLocation storeLocation, SecureString exportedCertificate, CryptoKeySecurity security)
		{
			if (string.IsNullOrEmpty(storeName))
			{
				throw new ArgumentNullException("storeName");
			}
			if (exportedCertificate == null)
			{
				throw new ArgumentNullException("exportedCertificate");
			}
			ULS.SendTraceTag(1714844722U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Provisioning certificate to store '{0}' at {1}.", new object[]
			{
				storeName,
				storeLocation.ToString()
			});
			X509KeyStorageFlags x509KeyStorageFlags = X509KeyStorageFlags.Exportable | X509KeyStorageFlags.PersistKeySet;
			if (StoreLocation.LocalMachine == storeLocation)
			{
				x509KeyStorageFlags |= X509KeyStorageFlags.MachineKeySet;
			}
			if (StoreLocation.CurrentUser == storeLocation)
			{
				x509KeyStorageFlags |= X509KeyStorageFlags.UserKeySet;
			}
			byte[] array = Convert.FromBase64String(SPSecureString.ToString(exportedCertificate));
			ULS.SendTraceTag(1714844723U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Importing certificate with key storage flags {0}.", new object[] { x509KeyStorageFlags.ToString() });
			X509Certificate2 x509Certificate = new X509Certificate2(array, null, x509KeyStorageFlags);
			try
			{
				ULS.SendTraceTag(1714844724U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Imported certificate '{0}' with thumbprint {1}.", new object[] { x509Certificate.Subject, x509Certificate.Thumbprint });
				using (SPCertificateProvisioningAssistant.ProvisioningLock.Acquire())
				{
					ULS.SendTraceTag(1714844725U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Opening certificate store '{0}' at location {1}.", new object[]
					{
						storeName,
						storeLocation.ToString()
					});
					X509Store x509Store = new X509Store(storeName, storeLocation);
					try
					{
						x509Store.Open(OpenFlags.ReadWrite);
						if (!x509Store.Certificates.Contains(x509Certificate))
						{
							if (security != null && x509Certificate.HasPrivateKey)
							{
								ULS.SendTraceTag(1714844726U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Setting certificate private key security.");
								CertificateManager.SetKeyContainerSecurity(x509Certificate, security);
							}
							ULS.SendTraceTag(1714844727U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Adding certificate '{0}' ({1}) to store '{2}' at location {3}.", new object[]
							{
								x509Certificate.Subject,
								x509Certificate.Thumbprint,
								storeName,
								storeLocation.ToString()
							});
							x509Store.Add(x509Certificate);
						}
						else
						{
							ULS.SendTraceTag(1714844728U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Certificate '{0}' ({1}) already exists in store '{2}' at location {3}.", new object[]
							{
								x509Certificate.Subject,
								x509Certificate.Thumbprint,
								storeName,
								storeLocation.ToString()
							});
						}
					}
					finally
					{
						x509Store.Close();
					}
				}
			}
			finally
			{
				CertificateManager.ReleaseCertificate(x509Certificate);
			}
			ULS.SendTraceTag(1714844729U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Provisioned certificate to store '{0}' at {1}.", new object[]
			{
				storeName,
				storeLocation.ToString()
			});
		}

		// Token: 0x06008848 RID: 34888 RVA: 0x003C3D50 File Offset: 0x003C1F50
		public static void UnprovisionCertificates(string storeName, StoreLocation storeLocation, X509FindType findType, string findValue)
		{
			if (string.IsNullOrEmpty(storeName))
			{
				throw new ArgumentNullException("storeName");
			}
			if (findValue == null)
			{
				throw new ArgumentNullException("findValue");
			}
			ULS.SendTraceTag(1731343218U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unprovisioning certificates from store '{0}' at {1}.", new object[]
			{
				storeName,
				storeLocation.ToString()
			});
			using (SPCertificateProvisioningAssistant.ProvisioningLock.Acquire())
			{
				X509Store x509Store = new X509Store(storeName, storeLocation);
				try
				{
					ULS.SendTraceTag(1731343219U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Opening certificate store '{0}' at location {1}.", new object[]
					{
						storeName,
						storeLocation.ToString()
					});
					x509Store.Open(OpenFlags.ReadWrite);
					X509Certificate2Collection x509Certificate2Collection = x509Store.Certificates.Find(findType, findValue, false);
					if (x509Certificate2Collection != null && 0 < x509Certificate2Collection.Count)
					{
						foreach (X509Certificate2 x509Certificate in x509Certificate2Collection)
						{
							try
							{
								x509Store.Remove(x509Certificate);
								ULS.SendTraceTag(1731343220U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Removed certificate with thumbprint '{0}' from store '{1}' at location {2}.", new object[]
								{
									x509Certificate.Thumbprint,
									storeName,
									storeLocation.ToString()
								});
								ICspAsymmetricAlgorithm cspAsymmetricAlgorithm = x509Certificate.PrivateKey as ICspAsymmetricAlgorithm;
								if (cspAsymmetricAlgorithm != null)
								{
									CertificateManager.DeleteKeyContainer(cspAsymmetricAlgorithm.CspKeyContainerInfo);
									ULS.SendTraceTag(1731343221U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Removed key container for certificate with thumbprint '{0}' from store '{1}' at location {2}.", new object[]
									{
										x509Certificate.Thumbprint,
										storeName,
										storeLocation.ToString()
									});
								}
								else
								{
									ULS.SendTraceTag(1731343222U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The key container for certificate with thumbprint '{0}' was not removed.", new object[] { x509Certificate.Thumbprint });
								}
							}
							finally
							{
								x509Certificate.Reset();
							}
						}
					}
				}
				finally
				{
					x509Store.Close();
				}
				ULS.SendTraceTag(1731343223U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unprovisioned certificate from store '{0}' at {1}.", new object[]
				{
					storeName,
					storeLocation.ToString()
				});
			}
		}

		// Token: 0x04004C6C RID: 19564
		private static readonly SPAdministrationMutex ProvisioningLock = new SPAdministrationMutex("Global\\Microsoft.SharePoint.SPCertificateProvisioningLock");
	}
}
